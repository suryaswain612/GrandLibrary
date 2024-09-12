import React, { memo, useState } from 'react';
import { Heart } from 'lucide-react';
import { useUpdateBookLikeMutation } from '../../features/books/booksApi';
import { toast } from 'react-hot-toast';
import { useSelector } from 'react-redux';
import { selectIsAuthenticated } from '../../features/auth/authSlice';
import { cn } from '../../lib/utils';

interface LikeButtonProps {
    bookId: string;
    isLiked?: boolean;
    className?: string;
    size?: 'sm' | 'md' | 'lg';
    onUnlike?: () => void;
}

export const LikeButton = memo(function LikeButton({
    bookId,
    isLiked = false,
    className,
    size = 'md',
    onUnlike
}: LikeButtonProps) {
    const isAuthenticated = useSelector(selectIsAuthenticated);
    const [optimisticLiked, setOptimisticLiked] = useState(isLiked);
    const [updateBookLike, { isLoading }] = useUpdateBookLikeMutation();

    const handleLike = React.useCallback(async (e: React.MouseEvent) => {
        e.preventDefault();
        e.stopPropagation();

        if (!isAuthenticated) {
            toast.error('Please log in to like books');
            return;
        }

        if (isLoading) return;

        const isUnliking = optimisticLiked;
        setOptimisticLiked(!optimisticLiked);

        if (isUnliking && onUnlike) {
            onUnlike();
        }

        try {
            await updateBookLike({
                bookId,
                like: !optimisticLiked
            }).unwrap();

            toast.success(
                optimisticLiked ? 'Book removed from likes' : 'Book added to likes'
            );
        } catch (error) {
            setOptimisticLiked(optimisticLiked);
            toast.error('Failed to update book like status');
            console.error('Like error:', error);
        }
    }, [bookId, isAuthenticated, isLoading, updateBookLike, optimisticLiked, onUnlike]);

    React.useEffect(() => {
        setOptimisticLiked(isLiked);
    }, [isLiked]);

    const sizeClasses = {
        sm: 'w-4 h-4',
        md: 'w-5 h-5',
        lg: 'w-6 h-6',
    };

    return (
        <button
            onClick={handleLike}
            disabled={isLoading}
            className={cn(
                "absolute top-2 right-2 p-2 rounded-full transition-all duration-200 shadow-md",
                "bg-white/90 dark:bg-library-dark-paper/90 hover:bg-white dark:hover:bg-library-dark-paper",
                "text-gray-600 dark:text-gray-400",
                optimisticLiked && "text-red-500 dark:text-red-400 hover:text-red-600 dark:hover:text-red-500",
                className
            )}
            aria-label={optimisticLiked ? 'Remove from likes' : 'Add to likes'}
        >
            <Heart
                className={cn(
                    sizeClasses[size],
                    "transition-transform duration-200",
                    optimisticLiked && "fill-current scale-110"
                )}
            />
        </button>
    );
});
