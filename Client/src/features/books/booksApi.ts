import { createApi } from '@reduxjs/toolkit/query/react';
import { PaginatedResult, Book, BookDetails, AuthorDetails, UserBookInteraction } from '../../types/bookTypes';
import { baseQueryWithReauth } from "../auth/baseQueryWithReauth"

export const booksApi = createApi({
    reducerPath: 'booksApi',
    baseQuery: baseQueryWithReauth,
    tagTypes: ['Books', 'BookDetails', 'Watchlist', 'LikedBooks'],
    endpoints: (builder) => ({
        getAllBooks: builder.query<PaginatedResult<Book>, { page?: number, query?: string }>({
            query: ({ page = 1, query = '' }) => ({
                url: 'books/search',
                params: { page, query }
            }),
            providesTags: ['Books']
        }),

        getBookById: builder.query<BookDetails, string>({
            query: (id) => `books/${id}`,
            providesTags: (_result, _error, id) => [{ type: 'BookDetails', id }]
        }),

        getAuthorDetails: builder.query<AuthorDetails, string>({
            query: (authorKey) => `books/author/${authorKey}`,
        }),

        getWatchlist: builder.query<PaginatedResult<Book>, number>({
            query: (page = 1) => ({
                url: 'books/watchlist',
                params: { page }
            }),
            providesTags: ['Watchlist']
        }),

        getLikedBooks: builder.query<PaginatedResult<Book>, number>({
            query: (page = 1) => ({
                url: 'books/liked',
                params: { page }
            }),
            providesTags: ['LikedBooks']
        }),

        likeBook: builder.mutation<UserBookInteraction, string>({
            query: (bookId) => ({
                url: `books/${bookId}/like`,
                method: 'POST'
            }),
            invalidatesTags: (_result, _error, bookId) => [
                { type: 'BookDetails', id: bookId },
                'LikedBooks',
                'Books'
            ]
        }),

        addToWatchlist: builder.mutation<UserBookInteraction, string>({
            query: (bookId) => ({
                url: `books/${bookId}/watchlist`,
                method: 'POST'
            }),
            invalidatesTags: (_result, _error, bookId) => [
                { type: 'BookDetails', id: bookId },
                'Watchlist',
                'Books'
            ]
        }),

        rateBook: builder.mutation<UserBookInteraction, { bookId: string; rating: number }>({
            query: ({ bookId, rating }) => ({
                url: `books/${bookId}/rate`,
                method: 'POST',
                body: { rating }
            }),
            invalidatesTags: (_result, _error, { bookId }) => [
                { type: 'BookDetails', id: bookId },
                'Books'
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
    useLikeBookMutation,
    useAddToWatchlistMutation,
    useRateBookMutation
} = booksApi;
