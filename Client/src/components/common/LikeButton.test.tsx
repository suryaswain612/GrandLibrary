/* eslint-disable @typescript-eslint/no-explicit-any */
import React from 'react';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { LikeButton } from './LikeButton';
import { Provider } from 'react-redux';
import { configureStore } from '@reduxjs/toolkit';
import { useUpdateBookLikeMutation } from '../../features/books/booksApi';
import authReducer, { selectIsAuthenticated } from '../../features/auth/authSlice';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { toast } from 'react-hot-toast';
import { AuthState } from '../../types/authTypes';

vi.mock('../../features/books/booksApi', () => ({
  useUpdateBookLikeMutation: vi.fn(() => [
    vi.fn().mockResolvedValue({ data: {} }),
    { isLoading: false }
  ])
}));

vi.mock('react-hot-toast', () => ({
  toast: {
    success: vi.fn(),
    error: vi.fn()
  }
}));

vi.mock('../../features/auth/authSlice', async () => {
  const actual = await vi.importActual('../../features/auth/authSlice');
  return {
    ...actual,
    selectIsAuthenticated: vi.fn(),
    default: actual.default
  };
});

function createTestStore(isAuthenticated: boolean = false) {
  const initialState: { auth: AuthState } = {
    auth: {
      user: isAuthenticated
        ? {
          id: '1',
          email: 'test@test.com',
          firstName: 'Test',
          lastName: 'User',
          username: 'testuser',
          roles: ['user']
        }
        : null,
      token: isAuthenticated ? 'fake-token' : null,
      refreshToken: null,
      refreshTokenExpiryTime: null,
      isAuthenticated,
      isLoading: false
    }
  };

  return configureStore({
    reducer: { auth: authReducer },
    preloadedState: initialState
  });
}

function renderWithProviders(ui: React.ReactElement, { isAuthenticated = false } = {}) {
  const store = createTestStore(isAuthenticated);
  return render(
    <Provider store={store}>
      <BrowserRouter>{ui}</BrowserRouter>
    </Provider>
  );
}

describe('LikeButton', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('displays heart icon', () => {
    renderWithProviders(<LikeButton bookId="1" />);
    expect(screen.getByRole('button')).toBeInTheDocument();
  });

  it('shows filled heart when liked', () => {
    renderWithProviders(<LikeButton bookId="1" isLiked={true} />);
    expect(screen.getByRole('button')).toHaveClass('text-red-500');
  });

  it('shows empty heart when not liked', () => {
    renderWithProviders(<LikeButton bookId="1" isLiked={false} />);
    expect(screen.getByRole('button')).not.toHaveClass('text-red-500');
  });

  it('shows error toast when clicking while not authenticated', async () => {
    vi.mocked(selectIsAuthenticated).mockReturnValue(false);

    renderWithProviders(<LikeButton bookId="1" />);
    fireEvent.click(screen.getByRole('button'));

    await waitFor(() => {
      expect(toast.error).toHaveBeenCalledWith('Please log in to like books');
    });
  });

  it('calls updateBookLike when clicking while authenticated', async () => {
    const mockUpdateBookLike = vi.fn().mockResolvedValue({ data: {} });

    vi.mocked(selectIsAuthenticated).mockReturnValue(true);
    vi.mocked(useUpdateBookLikeMutation).mockReturnValue([
      mockUpdateBookLike,
      { isLoading: false }
    ] as any);

    renderWithProviders(<LikeButton bookId="1" />, { isAuthenticated: true });

    fireEvent.click(screen.getByRole('button'));

    await waitFor(() => {
      expect(mockUpdateBookLike).toHaveBeenCalledWith({ bookId: '1', like: true });
    });
  });


  it('calls onUnlike when unliking a book', async () => {
    const onUnlike = vi.fn();
    vi.mocked(selectIsAuthenticated).mockReturnValue(true);
    vi.mocked(useUpdateBookLikeMutation).mockReturnValue([
      vi.fn().mockResolvedValue({ data: {} }),
      { isLoading: false }
    ] as any);

    renderWithProviders(<LikeButton bookId="1" isLiked={true} onUnlike={onUnlike} />, { isAuthenticated: true });

    fireEvent.click(screen.getByRole('button'));

    await waitFor(() => {
      expect(onUnlike).toHaveBeenCalled();
    });
  });

  it('shows error toast when clicking while not authenticated', async () => {
    vi.mocked(selectIsAuthenticated).mockReturnValue(false);
    vi.mocked(useUpdateBookLikeMutation).mockReturnValue([
      vi.fn(),
      { isLoading: false }
    ] as any);

    renderWithProviders(<LikeButton bookId="1" />);

    fireEvent.click(screen.getByRole('button'));

    expect(toast.error).toHaveBeenCalledWith('Please log in to like books');
  });

  it('prevents multiple clicks while loading', async () => {
    const mockUpdateBookLike = vi.fn().mockResolvedValue({ data: {} });
    vi.mocked(selectIsAuthenticated).mockReturnValue(false);
    vi.mocked(useUpdateBookLikeMutation).mockReturnValue([
      vi.fn(),
      { isLoading: false }
    ] as any);

    renderWithProviders(<LikeButton bookId="1" />, { isAuthenticated: true });

    const button = screen.getByRole('button');
    fireEvent.click(button);
    fireEvent.click(button);

    expect(mockUpdateBookLike).not.toHaveBeenCalled();
  });
});
