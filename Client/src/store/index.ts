import { configureStore, isRejectedWithValue, Middleware, combineReducers } from '@reduxjs/toolkit';
import { persistStore, persistReducer, FLUSH, REHYDRATE, PAUSE, PERSIST, PURGE, REGISTER } from 'redux-persist';
import storage from 'redux-persist/lib/storage';
import { authApi } from '../features/auth/authApi';
import { booksApi } from '../features/books/booksApi';
import { usersApi } from '../features/users/usersApi';
import authReducer from '../features/auth/authSlice';
import booksReducer from '../features/books/booksSlice';
import themeReducer from '../features/theme/themeSlice';
import toast from 'react-hot-toast';

const authPersistConfig = {
  key: 'auth',
  storage,
  whitelist: ['user', 'token', 'refreshToken', 'refreshTokenExpiryTime']
};

const themePersistConfig = {
  key: 'theme',
  storage,
  whitelist: ['isDark']
};

const rtkQueryErrorLogger: Middleware = () => (next) => (action) => {
  if (isRejectedWithValue(action)) {
    const payload = action.payload as { status?: number; data?: { message?: string } };
    if (payload.status !== 401) {
      console.error('API Error:', payload);
      toast.error(payload.data?.message || 'An error occurred');
    }
  }
  return next(action);
};

const rootReducer = combineReducers({
  auth: persistReducer(authPersistConfig, authReducer),
  theme: persistReducer(themePersistConfig, themeReducer),
  books: booksReducer,
  [authApi.reducerPath]: authApi.reducer,
  [booksApi.reducerPath]: booksApi.reducer,
  [usersApi.reducerPath]: usersApi.reducer,
});

export type RootState = ReturnType<typeof rootReducer>;

export const store = configureStore({
  reducer: rootReducer,
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware({
      serializableCheck: {
        ignoredActions: [FLUSH, REHYDRATE, PAUSE, PERSIST, PURGE, REGISTER],
      },
    }).concat(
      authApi.middleware,
      booksApi.middleware,
      usersApi.middleware,
      rtkQueryErrorLogger
    ),
  devTools: process.env.NODE_ENV !== 'production',
});

export const persistor = persistStore(store);

export type AppDispatch = typeof store.dispatch;
