import React from 'react';
import { render, screen } from '@testing-library/react';
import { BookSection } from './BookSection';
import { Provider } from 'react-redux';
import { configureStore } from '@reduxjs/toolkit';
import { useGetAllBooksQuery } from '@/features/books/booksApi';
import authReducer from '@/features/auth/authSlice';
import { BrowserRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import { Book, PaginatedResult } from '@/types/bookTypes';

vi.mock('@/features/books/booksApi', () => ({
  useGetAllBooksQuery: vi.fn(),
  useUpdateBookLikeMutation: () => [vi.fn(), { isLoading: false }],
  useUpdateBookWatchlistMutation: () => [vi.fn(), { isLoading: false }]
}));

vi.mock('react-hot-toast', () => ({
  toast: {
    success: vi.fn(),
    error: vi.fn()
  }
}));

const mockBooks: PaginatedResult<Book> = {
  success: true,
  data: [
    {
      id: '1',
      title: 'Test Book 1',
      author: 'Author 1',
      coverUrl: 'test1.jpg',
      publishYear: '2024',
      languages: ['English'],
      numberOfPages: 200,
      ratingsCount: 100,
      ratingsAverage: 4.5,
      subjects: ['Fiction'],
      isEbookAvailable: true,
      userInteraction: {
        isLiked: false,
        isWatchlisted: false,
        userId: null,
        bookId: null,
        rating: null
      },
      firstSentence: null,
      timePeriod: [],
      amazonIds: []
    },
    {
      id: '2',
      title: 'Test Book 2',
      author: 'Author 2',
      coverUrl: 'test2.jpg',
      publishYear: '2023',
      languages: ['English'],
      numberOfPages: 300,
      ratingsCount: 200,
      ratingsAverage: 4.0,
      subjects: ['Non-fiction'],
      isEbookAvailable: true,
      userInteraction: {
        isLiked: false,
        isWatchlisted: false,
        userId: null,
        bookId: null,
        rating: null
      },
      firstSentence: null,
      timePeriod: [],
      amazonIds: []
    }
  ],
  currentPage: 1,
  totalPages: 1,
  totalCount: 2,
  pageSize: 10,
  errors: []
};

function createTestStore(initialState = {}) {
  return configureStore({
    reducer: {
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
      },
      ...initialState
    },
    middleware: (getDefaultMiddleware) => getDefaultMiddleware()
  });
}

function renderWithProviders(ui: React.ReactElement) {
  const store = createTestStore();
  return render(
    <Provider store={store}>
      <BrowserRouter>
        {ui}
      </BrowserRouter>
    </Provider>
  );
}

describe('BookSection', () => {
  it('displays loading spinner when loading', () => {
    vi.mocked(useGetAllBooksQuery).mockReturnValue({
      data: undefined,
      isLoading: true,
      error: undefined,
      refetch: vi.fn(),
      isFetching: false,
      isSuccess: false,
      isError: false,
      currentData: undefined
    });

    renderWithProviders(<BookSection title="Test Section" query="" />);
    expect(screen.getByTestId('loading-spinner')).toBeInTheDocument();
  });

  it('displays error message when there is an error', () => {
    vi.mocked(useGetAllBooksQuery).mockReturnValue({
      data: undefined,
      isLoading: false,
      error: new Error('Failed to load books'),
      refetch: vi.fn(),
      isFetching: false,
      isSuccess: false,
      isError: true,
      currentData: undefined
    });

    renderWithProviders(<BookSection title="Test Section" query="" />);
    expect(screen.getByText('Failed to load books')).toBeInTheDocument();
  });

  it('displays books when data is loaded', () => {
    vi.mocked(useGetAllBooksQuery).mockReturnValue({
      data: mockBooks,
      isLoading: false,
      error: undefined,
      refetch: vi.fn(),
      isFetching: false,
      isSuccess: true,
      isError: false,
      currentData: mockBooks
    });

    renderWithProviders(<BookSection title="Test Section" query="" />);

    expect(screen.getByText('Test Section')).toBeInTheDocument();
    expect(screen.getByText('Test Book 1')).toBeInTheDocument();
    expect(screen.getByText('Test Book 2')).toBeInTheDocument();
    expect(screen.getByText('Author 1')).toBeInTheDocument();
    expect(screen.getByText('Author 2')).toBeInTheDocument();
  });

  it('displays section title correctly', () => {
    vi.mocked(useGetAllBooksQuery).mockReturnValue({
      data: mockBooks,
      isLoading: false,
      error: undefined,
      refetch: vi.fn(),
      isFetching: false,
      isSuccess: true,
      isError: false,
      currentData: mockBooks
    });

    renderWithProviders(<BookSection title="Custom Section Title" query="" />);
    expect(screen.getByText('Custom Section Title')).toBeInTheDocument();
  });

  it('limits displayed books to 10', () => {
    const manyBooks: PaginatedResult<Book> = {
      success: true,
      data: Array.from({ length: 15 }, (_, i) => ({
        ...mockBooks.data[0],
        id: String(i + 1),
        title: `Test Book ${i + 1}`,
        userInteraction: {
          isLiked: false,
          isWatchlisted: false,
          userId: null,
          bookId: String(i + 1),
          rating: null
        }
      })),
      currentPage: 1,
      totalPages: 2,
      totalCount: 15,
      pageSize: 10,
      errors: []
    };

    vi.mocked(useGetAllBooksQuery).mockReturnValue({
      data: manyBooks,
      isLoading: false,
      error: undefined,
      refetch: vi.fn(),
      isFetching: false,
      isSuccess: true,
      isError: false,
      currentData: manyBooks
    });

    renderWithProviders(<BookSection title="Test Section" query="" />);

    expect(screen.getAllByText(/Test Book \d+/).length).toBe(10);
    expect(screen.queryByText('Test Book 11')).not.toBeInTheDocument();
  });
});
