/* eslint-disable @typescript-eslint/no-explicit-any */
import React from 'react';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { WatchlistButton } from './WatchlistButton';
import { Provider } from 'react-redux';
import { configureStore } from '@reduxjs/toolkit';
import { useUpdateBookWatchlistMutation } from '../../features/books/booksApi';
import authReducer, { selectIsAuthenticated } from '../../features/auth/authSlice';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { toast } from 'react-hot-toast';
import { AuthState } from '../../types/authTypes';

vi.mock('../../features/books/booksApi', () => ({
    useUpdateBookWatchlistMutation: vi.fn(() => [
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

describe('WatchlistButton', () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it('displays watchlist icon', () => {
        renderWithProviders(<WatchlistButton bookId="1" />);
        expect(screen.getByRole('button')).toBeInTheDocument();
    });

    it('shows empty bookmark when not watchlisted', () => {
        renderWithProviders(<WatchlistButton bookId="1" isWatchlisted={false} />);
        expect(screen.getByRole('button')).not.toHaveClass('text-library-primary');
    });

    it('shows error toast when clicking while not authenticated', async () => {
        vi.mocked(selectIsAuthenticated).mockReturnValue(false);

        renderWithProviders(<WatchlistButton bookId="1" />);
        fireEvent.click(screen.getByRole('button'));

        await waitFor(() => {
            expect(toast.error).toHaveBeenCalledWith('Please log in to manage your watchlist');
        });
    });

    it('calls updateBookWatchlist when clicking while authenticated', async () => {
        const mockUpdateBookWatchlist = vi.fn(() =>
            Promise.resolve({ data: {} }) // Simulating API success response
        );

        vi.mocked(selectIsAuthenticated).mockReturnValue(true);
        vi.mocked(useUpdateBookWatchlistMutation).mockReturnValue([
            vi.fn(() => ({
                unwrap: mockUpdateBookWatchlist
            })),
            { isLoading: false }
        ] as any);

        renderWithProviders(<WatchlistButton bookId="1" />, { isAuthenticated: true });

        fireEvent.click(screen.getByRole('button'));

        await waitFor(() => {
            expect(mockUpdateBookWatchlist).toHaveBeenCalled();
        });
    });

    it('calls onRemove when removing from watchlist', async () => {
        const onRemove = vi.fn();
        vi.mocked(selectIsAuthenticated).mockReturnValue(true);
        vi.mocked(useUpdateBookWatchlistMutation).mockReturnValue([
            vi.fn().mockResolvedValue({ data: {} }),
            { isLoading: false }
        ] as any);

        renderWithProviders(<WatchlistButton bookId="1" isWatchlisted={true} onRemove={onRemove} />, { isAuthenticated: true });

        fireEvent.click(screen.getByRole('button'));

        await waitFor(() => {
            expect(onRemove).toHaveBeenCalled();
        });
    });

    it('shows error toast when API update fails', async () => {
        const mockUpdateBookWatchlist = vi.fn(() =>
            Promise.reject(new Error('Update failed')) // Simulate API failure
        );

        vi.mocked(selectIsAuthenticated).mockReturnValue(true);
        vi.mocked(useUpdateBookWatchlistMutation).mockReturnValue([
            vi.fn(() => ({
                unwrap: mockUpdateBookWatchlist
            })),
            { isLoading: false }
        ] as any);

        renderWithProviders(<WatchlistButton bookId="1" />, { isAuthenticated: true });

        fireEvent.click(screen.getByRole('button'));

        await waitFor(() => {
            expect(toast.error).toHaveBeenCalledWith('Failed to update watchlist status');
        });
    });

    it('prevents multiple clicks while loading', async () => {
        const mockUpdateBookWatchlist = vi.fn().mockResolvedValue({ data: {} });
        vi.mocked(selectIsAuthenticated).mockReturnValue(true);
        vi.mocked(useUpdateBookWatchlistMutation).mockReturnValue([
            mockUpdateBookWatchlist,
            { isLoading: true }
        ] as any);

        renderWithProviders(<WatchlistButton bookId="1" />, { isAuthenticated: true });

        const button = screen.getByRole('button');
        fireEvent.click(button);
        fireEvent.click(button);

        expect(mockUpdateBookWatchlist).not.toHaveBeenCalled();
    });
});
