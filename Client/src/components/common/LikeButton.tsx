import React from 'react';
import { Heart } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-hot-toast';
import { useSelector } from 'react-redux';
import { selectIsAuthenticated } from '../../features/auth/authSlice';
import { useLikeBookMutation } from '../../features/books/booksApi';
import { cn } from '../../lib/utils';

interface LikeButtonProps {
    bookId: string;
    isLiked?: boolean;
    className?: string;
    size?: 'sm' | 'md' | 'lg';
}

export function LikeButton({
    bookId,
    isLiked = false,
    className,
    size = 'md',
}: LikeButtonProps) {
    const navigate = useNavigate();
    const isAuthenticated = useSelector(selectIsAuthenticated);
    const [likeBook, { isLoading }] = useLikeBookMutation();

    const handleLike = async (e: React.MouseEvent) => {
        e.preventDefault();
        e.stopPropagation();

        if (!isAuthenticated) {
            toast.error('Please log in to like books');
            navigate('/login', { state: { from: window.location.pathname } });
            return;
        }

        try {
            await likeBook(bookId).unwrap();
            toast.success(
                isLiked ? 'Book removed from likes' : 'Book added to likes'
            );
        } catch (error) {
            toast.error('Failed to update book like status');
            console.error('Like error:', error);
        }
    };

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
                'absolute top-2 right-2 p-2 bg-white/90 rounded-full hover:bg-white transition-colors duration-200 text-gray-600 hover:text-red-500 shadow-md',
                isLiked && 'text-red-500',
                isLoading && 'opacity-50 cursor-not-allowed',
                className
            )}
            title={isLiked ? 'Remove from likes' : 'Add to likes'}
        >
            <Heart className={cn(sizeClasses[size], isLiked && 'fill-current')} />
        </button>
    );
}
