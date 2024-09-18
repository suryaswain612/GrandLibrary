import React from 'react';
import { render, screen } from '@testing-library/react';
import { BookCard } from './BookCard';
import { Book } from '@/types/bookTypes';
import { BrowserRouter } from 'react-router-dom';
import { Provider } from 'react-redux';
import { configureStore } from '@reduxjs/toolkit';
import { booksApi } from '@/features/books/booksApi';
import { authApi } from '@/features/auth/authApi';
import authReducer from '@/features/auth/authSlice';
import { describe, expect, it } from 'vitest';

const mockBook: Book = {
  id: '1',
  title: 'Test Book',
  author: 'Test Author',
  coverUrl: 'test.jpg',
  publishYear: '2024',
  languages: ['English'],
  numberOfPages: 200,
  ratingsCount: 100,
  ratingsAverage: 4.5,
  subjects: ['Fiction'],
  isEbookAvailable: true,
  userInteraction: null,
  firstSentence: null,
  timePeriod: [],
  amazonIds: []
};

const store = configureStore({
  reducer: {
    [booksApi.reducerPath]: booksApi.reducer,
    [authApi.reducerPath]: authApi.reducer,
    auth: authReducer,
  },
  preloadedState: {
    auth: {
      user: null,
      token: null,
      refreshToken: null,
      refreshTokenExpiryTime: null,
      isAuthenticated: false,
      isLoading: false,
    }
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware().concat(booksApi.middleware, authApi.middleware),
});

function renderWithProviders(ui: React.ReactElement) {
  return render(
    <Provider store={store}>
      <BrowserRouter>
        {ui}
      </BrowserRouter>
    </Provider>
  );
}

describe('BookCard', () => {
  it('renders book information correctly', () => {
    renderWithProviders(<BookCard book={mockBook} index={0} />);

    expect(screen.getByText('Test Book')).toBeInTheDocument();
    expect(screen.getByText('Test Author')).toBeInTheDocument();
    expect(screen.getByText('4.5')).toBeInTheDocument();
  });

  it('displays rating when available', () => {
    renderWithProviders(<BookCard book={mockBook} index={0} />);

    const rating = screen.getByText('4.5');
    expect(rating).toBeInTheDocument();
  });

  it('does not display rating when unavailable', () => {
    const bookWithoutRating = { ...mockBook, ratingsAverage: null };
    renderWithProviders(<BookCard book={bookWithoutRating} index={0} />);

    const rating = screen.queryByText('4.5');
    expect(rating).not.toBeInTheDocument();
  });
});
