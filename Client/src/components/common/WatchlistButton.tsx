import React from 'react';
import { Bookmark } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-hot-toast';
import { useSelector } from 'react-redux';
import { selectIsAuthenticated } from '../../features/auth/authSlice';
import { useAddToWatchlistMutation } from '../../features/books/booksApi';
import { cn } from '../../lib/utils';

interface WatchlistButtonProps {
    bookId: string;
    isWatchlisted?: boolean;
    className?: string;
    variant?: 'icon' | 'full';
    size?: 'sm' | 'md' | 'lg';
}

export function WatchlistButton({
    bookId,
    isWatchlisted = false,
    className,
    variant = 'full',
    size = 'md',
}: WatchlistButtonProps) {
    const navigate = useNavigate();
    const isAuthenticated = useSelector(selectIsAuthenticated);
    const [addToWatchlist, { isLoading }] = useAddToWatchlistMutation();

    const handleWatchlist = async (e: React.MouseEvent) => {
        e.preventDefault();
        e.stopPropagation();

        if (!isAuthenticated) {
            toast.error('Please log in to manage your watchlist');
            navigate('/login', { state: { from: window.location.pathname } });
            return;
        }

        try {
            await addToWatchlist(bookId).unwrap();
            toast.success(
                isWatchlisted ? 'Removed from watchlist' : 'Added to watchlist'
            );
        } catch (error) {
            toast.error('Failed to update watchlist');
            console.error('Watchlist error:', error);
        }
    };

    const sizeClasses = {
        sm: 'w-4 h-4',
        md: 'w-5 h-5',
        lg: 'w-6 h-6',
    };

    if (variant === 'icon') {
        return (
            <button
                onClick={handleWatchlist}
                disabled={isLoading}
                className={cn(
                    'p-2 bg-white/90 rounded-full hover:bg-white transition-colors duration-200',
                    'text-gray-600 hover:bg-library-primary/20 dark:hover:bg-library-dark-primary/20 shadow-md',
                    isWatchlisted && 'text-library-primary dark:text-library-dark-primary',
                    isLoading && 'opacity-50 cursor-not-allowed',
                    className
                )}
                title={isWatchlisted ? 'Remove from watchlist' : 'Add to watchlist'}
            >
                <Bookmark
                    className={cn(sizeClasses[size], isWatchlisted && 'fill-current')}
                />
            </button>
        );
    }

    return (
        <button
            onClick={handleWatchlist}
            disabled={isLoading}
            className={cn(
                'w-full flex items-center justify-center gap-2 px-3 py-1.5 rounded-md',
                'bg-library-primary/10 dark:bg-library-dark-primary/10',
                'text-library-primary dark:text-library-dark-primary',
                'hover:bg-library-primary/20 dark:hover:bg-library-dark-primary/20',
                'transition-colors',
                isLoading && 'opacity-50 cursor-not-allowed',
                className
            )}
        >
            <Bookmark className={sizeClasses[size]} />
            <span className="text-sm">
                {isWatchlisted ? 'Remove from Watchlist' : 'Add to Watchlist'}
            </span>
        </button>
    );
}
