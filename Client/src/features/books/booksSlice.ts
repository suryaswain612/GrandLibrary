import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import type { RootState } from '../../store';
import { BooksState, PaginatedResult, Book, BookDetails, AuthorDetails } from '../../types/bookTypes';

const initialState: BooksState = {
    currentBooks: null,
    selectedBook: null,
    selectedAuthor: null,
    watchlist: null,
    likedBooks: null,
    searchParams: {
        query: '',
        page: 1
    },
    isLoading: false,
    error: null
};

export const booksSlice = createSlice({
    name: 'books',
    initialState,
    reducers: {
        setCurrentBooks: (state, action: PayloadAction<PaginatedResult<Book> | null>) => {
            state.currentBooks = action.payload;
        },
        setSelectedBook: (state, action: PayloadAction<BookDetails | null>) => {
            state.selectedBook = action.payload;
        },
        setSelectedAuthor: (state, action: PayloadAction<AuthorDetails | null>) => {
            state.selectedAuthor = action.payload;
        },
        setWatchlist: (state, action: PayloadAction<PaginatedResult<Book> | null>) => {
            state.watchlist = action.payload;
        },
        setLikedBooks: (state, action: PayloadAction<PaginatedResult<Book> | null>) => {
            state.likedBooks = action.payload;
        },
        updateSearchParams: (state, action: PayloadAction<Partial<typeof initialState.searchParams>>) => {
            state.searchParams = { ...state.searchParams, ...action.payload };
        },
        setLoading: (state, action: PayloadAction<boolean>) => {
            state.isLoading = action.payload;
        },
        setError: (state, action: PayloadAction<string | null>) => {
            state.error = action.payload;
        },
        clearBooksState: (state) => {
            Object.assign(state, initialState);
        }
    }
});

export const {
    setCurrentBooks,
    setSelectedBook,
    setSelectedAuthor,
    setWatchlist,
    setLikedBooks,
    updateSearchParams,
    setLoading,
    setError,
    clearBooksState
} = booksSlice.actions;

export const selectCurrentBooks = (state: RootState) => state.books.currentBooks;
export const selectSelectedBook = (state: RootState) => state.books.selectedBook;
export const selectSelectedAuthor = (state: RootState) => state.books.selectedAuthor;
export const selectWatchlist = (state: RootState) => state.books.watchlist;
export const selectLikedBooks = (state: RootState) => state.books.likedBooks;
export const selectSearchParams = (state: RootState) => state.books.searchParams;
export const selectBooksLoading = (state: RootState) => state.books.isLoading;
export const selectBooksError = (state: RootState) => state.books.error;

export default booksSlice.reducer;
