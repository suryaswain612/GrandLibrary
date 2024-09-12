import { createApi } from '@reduxjs/toolkit/query/react';
import { retry } from '@reduxjs/toolkit/query/react';
import { PaginatedResult, Book, BookDetails, AuthorDetails, UserBookInteraction } from '../../types/bookTypes';
import { baseQueryWithReauth } from "../auth/baseQueryWithReauth";

interface GetBooksParams {
    page?: number;
    query?: string;
    filters?: {
        subject?: string;
    };
}

interface Genre {
    name: string;
}

export const booksApi = createApi({
    reducerPath: 'booksApi',
    baseQuery: retry(baseQueryWithReauth, {
        maxRetries: 3,
        backoff: async (attempt) => {
            const delay = Math.min(1000 * Math.pow(2, attempt), 30000);
            await new Promise(resolve => setTimeout(resolve, delay));
        },
    }),
    tagTypes: ['Books', 'BookDetails', 'BooksByGenre', 'BooksByAuthor', 'Watchlist', 'LikedBooks'],
    endpoints: (builder) => ({
        getAllBooks: builder.query<PaginatedResult<Book>, GetBooksParams>({
            query: ({ page = 1, query = '', filters = {} }) => {
                const params = new URLSearchParams();
                params.append('page', page.toString());
                if (query) params.append('query', query);
                if (filters.subject) params.append('subject', filters.subject);

                return {
                    url: 'books/search',
                    params
                };
            },
            keepUnusedDataFor: 300,
            providesTags: (result) =>
                result
                    ? [
                        ...result.data.map(({ id }) => ({ type: 'Books' as const, id })),
                        { type: 'Books', id: 'LIST' }
                    ]
                    : [{ type: 'Books', id: 'LIST' }]
        }),

        getGenres: builder.query<Genre[], void>({
            query: () => 'books/genres',
            keepUnusedDataFor: 3600,
        }),

        getBooksByGenre: builder.query<PaginatedResult<Book>, { genre: string; page: number }>({
            query: ({ genre, page = 1 }) => ({
                url: `books/by-genre/${encodeURIComponent(genre)}`,
                params: { page }
            }),
            keepUnusedDataFor: 300,
            providesTags: (_result, _error, { genre }) => [{ type: 'BooksByGenre', id: genre }]
        }),

        getBookById: builder.query<BookDetails, string>({
            query: (id) => `books/${id}`,
            keepUnusedDataFor: 300,
            providesTags: (_result, _error, id) => [{ type: 'BookDetails', id }]
        }),

        getAuthorDetails: builder.query<AuthorDetails, string>({
            query: (authorKey) => `books/author/${authorKey}`,
            keepUnusedDataFor: 600
        }),

        getWatchlist: builder.query<PaginatedResult<Book>, number>({
            query: (page = 1) => ({
                url: 'books/watchlist',
                params: { page }
            }),
            keepUnusedDataFor: 300,
            providesTags: (result) =>
                result
                    ? [
                        ...result.data.map(({ id }) => ({ type: 'Watchlist' as const, id })),
                        { type: 'Watchlist', id: 'LIST' }
                    ]
                    : [{ type: 'Watchlist', id: 'LIST' }]
        }),

        getLikedBooks: builder.query<PaginatedResult<Book>, number>({
            query: (page = 1) => ({
                url: 'books/liked',
                params: { page }
            }),
            keepUnusedDataFor: 300,
            providesTags: (result) =>
                result
                    ? [
                        ...result.data.map(({ id }) => ({ type: 'LikedBooks' as const, id })),
                        { type: 'LikedBooks', id: 'LIST' }
                    ]
                    : [{ type: 'LikedBooks', id: 'LIST' }]
        }),

        updateBookLike: builder.mutation<UserBookInteraction, { bookId: string; like: boolean }>({
            query: ({ bookId, like }) => ({
                url: `books/${bookId}/like`,
                method: 'POST',
                body: { like }
            }),
            async onQueryStarted({ bookId, like }, { dispatch, queryFulfilled, getState }) {
                const likedPatchResult = dispatch(
                    booksApi.util.updateQueryData('getLikedBooks', 1, (draft) => {
                        if (!like && draft) {
                            draft.data = draft.data.filter(book => book.id !== bookId);
                        }
                    })
                );

                try {
                    await queryFulfilled;
                } catch {
                    likedPatchResult.undo();
                }
            },
            invalidatesTags: (result, error, { bookId }) => [
                { type: 'LikedBooks', id: bookId },
                { type: 'LikedBooks', id: 'LIST' },
                { type: 'Watchlist', id: bookId },
                { type: 'Watchlist', id: 'LIST' },
                { type: 'BookDetails', id: bookId },
                { type: 'Books', id: bookId },
                { type: 'Books', id: 'LIST' }
            ]
        }),

        updateBookWatchlist: builder.mutation<UserBookInteraction, { bookId: string; watchlist: boolean }>({
            query: ({ bookId, watchlist }) => ({
                url: `books/${bookId}/watchlist`,
                method: 'POST',
                body: { watchlist }
            }),
            async onQueryStarted({ bookId, watchlist }, { dispatch, queryFulfilled }) {
                const watchlistPatchResult = dispatch(
                    booksApi.util.updateQueryData('getWatchlist', 1, (draft) => {
                        if (!watchlist && draft) {
                            draft.data = draft.data.filter(book => book.id !== bookId);
                        }
                    })
                );

                try {
                    await queryFulfilled;
                } catch {
                    watchlistPatchResult.undo();
                }
            },
            invalidatesTags: (result, error, { bookId }) => [
                { type: 'Watchlist', id: bookId },
                { type: 'Watchlist', id: 'LIST' },
                { type: 'LikedBooks', id: bookId },
                { type: 'LikedBooks', id: 'LIST' },
                { type: 'BookDetails', id: bookId },
                { type: 'Books', id: bookId },
                { type: 'Books', id: 'LIST' }
            ]
        })
    })
});

export const {
    useGetAllBooksQuery,
    useGetBookByIdQuery,
    useGetAuthorDetailsQuery,
    useGetWatchlistQuery,
    useGetLikedBooksQuery,
    useUpdateBookLikeMutation,
    useUpdateBookWatchlistMutation,
    useGetGenresQuery,
    useGetBooksByGenreQuery
} = booksApi;
