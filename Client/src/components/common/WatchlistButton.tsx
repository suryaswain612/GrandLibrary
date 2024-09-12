import React, { useCallback, useState, memo } from 'react';
import { Bookmark } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-hot-toast';
import { useSelector } from 'react-redux';
import { selectIsAuthenticated } from '../../features/auth/authSlice';
import { useUpdateBookWatchlistMutation } from '../../features/books/booksApi';
import { cn } from '../../lib/utils';

interface WatchlistButtonProps {
    bookId: string;
    isWatchlisted?: boolean;
    className?: string;
    variant?: 'icon' | 'full';
    size?: 'sm' | 'md' | 'lg';
    onRemove?: () => void;
}

function WatchlistButtonComponent({
    bookId,
    isWatchlisted = false,
    className,
    variant = 'full',
    size = 'md',
    onRemove
}: WatchlistButtonProps) {
    const navigate = useNavigate();
    const isAuthenticated = useSelector(selectIsAuthenticated);
    const [optimisticWatchlisted, setOptimisticWatchlisted] = useState(isWatchlisted);
    const [updateBookWatchlist, { isLoading }] = useUpdateBookWatchlistMutation();

    const handleWatchlist = useCallback(async (e: React.MouseEvent) => {
        e.preventDefault();
        e.stopPropagation();

        if (!isAuthenticated) {
            toast.error('Please log in to manage your watchlist');
            navigate('/login', { state: { from: window.location.pathname } });
            return;
        }

        if (isLoading) return;

        const isRemoving = optimisticWatchlisted;
        setOptimisticWatchlisted(!optimisticWatchlisted);

        if (isRemoving && onRemove) {
            onRemove();
        }

        try {
            await updateBookWatchlist({
                bookId,
                watchlist: !optimisticWatchlisted
            }).unwrap();

            toast.success(
                optimisticWatchlisted ? 'Book removed from watchlist' : 'Book added to watchlist'
            );
        } catch (error) {
            setOptimisticWatchlisted(optimisticWatchlisted);
            toast.error('Failed to update watchlist status');
            console.error('Watchlist error:', error);
        }
    }, [bookId, isAuthenticated, isLoading, navigate, updateBookWatchlist, optimisticWatchlisted, onRemove]);

    React.useEffect(() => {
        setOptimisticWatchlisted(isWatchlisted);
    }, [isWatchlisted]);

    const sizeClasses = {
        sm: 'w-4 h-4',
        md: 'w-5 h-5',
        lg: 'w-6 h-6'
    };

    if (variant === 'icon') {
        return (
            <button
                onClick={handleWatchlist}
                className={cn(
                    "p-2 rounded-full transition-all duration-200",
                    "text-gray-600 dark:text-gray-400",
                    optimisticWatchlisted && "text-library-primary dark:text-library-dark-primary",
                    className
                )}
                aria-label={optimisticWatchlisted ? 'Remove from watchlist' : 'Add to watchlist'}
            >
                <Bookmark
                    className={cn(
                        sizeClasses[size],
                        "transition-transform duration-200",
                        optimisticWatchlisted && "fill-current"
                    )}
                />
            </button>
        );
    }

    return (
        <button
            onClick={handleWatchlist}
            className={cn(
                'group relative inline-flex items-center justify-center p-2 rounded-full',
                'hover:bg-library-primary/10 dark:hover:bg-library-dark-primary/10',
                'transition-colors duration-200 ease-in-out',
                'disabled:opacity-50 disabled:cursor-not-allowed',
                className
            )}
            title={optimisticWatchlisted ? 'Remove from watchlist' : 'Add to watchlist'}
        >
            <Bookmark
                className={cn(
                    sizeClasses[size],
                    'transition-colors duration-200 ease-in-out',
                    optimisticWatchlisted
                        ? 'fill-library-primary stroke-library-primary dark:fill-library-dark-primary dark:stroke-library-dark-primary'
                        : 'stroke-library-text-primary dark:stroke-library-dark-text-primary group-hover:stroke-library-primary dark:group-hover:stroke-library-dark-primary'
                )}
            />
            {variant === 'full' && (
                <span
                    className={cn(
                        'ml-2 text-sm font-medium',
                        optimisticWatchlisted
                            ? 'text-library-primary dark:text-library-dark-primary'
                            : 'text-library-text-primary dark:text-library-dark-text-primary group-hover:text-library-primary dark:group-hover:text-library-dark-primary'
                    )}
                >
                    {optimisticWatchlisted ? 'Watchlisted' : 'Add to Watchlist'}
                </span>
            )}
        </button>
    );
}

export const WatchlistButton = memo(WatchlistButtonComponent);
