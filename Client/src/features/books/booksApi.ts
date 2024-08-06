import { createApi } from '@reduxjs/toolkit/query/react';
import { PaginatedResult, Book, BookDetails, AuthorDetails, UserBookInteraction } from '../../types/bookTypes';
import { baseQueryWithReauth } from "../auth/autQueries"

export const booksApi = createApi({
    reducerPath: 'booksApi',
    baseQuery: baseQueryWithReauth,
    tagTypes: ['Books', 'BookDetails', 'Watchlist', 'LikedBooks'],
    endpoints: (builder) => ({
        getAllBooks: builder.query<PaginatedResult<Book>, { page?: number, query?: string }>({
            query: ({ page = 1, query = '' }) => ({
                url: 'search',
                params: { page, query }
            }),
            providesTags: ['Books']
        }),
    })
});

export const {
    useGetAllBooksQuery,
} = booksApi;
