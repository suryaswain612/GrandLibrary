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


    };

    const sizeClasses = {
        sm: 'w-4 h-4',
        md: 'w-5 h-5',
        lg: 'w-6 h-6',
    };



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
