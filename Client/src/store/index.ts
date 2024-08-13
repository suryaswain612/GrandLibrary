import { configureStore } from '@reduxjs/toolkit';
import { authApi } from '../features/auth/authApi';
import { booksApi } from './../features/books/booksApi';
import authReducer from '../features/auth/authSlice';
import booksReducer from './../features/books/booksSlice';

export const store = configureStore({
  reducer: {
    auth: authReducer,
    books: booksReducer,
    [authApi.reducerPath]: authApi.reducer,
    [booksApi.reducerPath]: booksApi.reducer,
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware().concat(
      authApi.middleware,
      booksApi.middleware,
    ),
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
