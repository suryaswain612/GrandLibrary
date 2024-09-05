import { motion } from 'framer-motion';
import { Star, Clock } from 'lucide-react';
import { Link } from 'react-router-dom';
import type { Book } from '../../types/bookTypes';
import { Book3D } from './Book3D';
import { LikeButton } from '../common/LikeButton';
import { WatchlistButton } from '../common/WatchlistButton';
import React from 'react';

interface BookCardProps {
    book: Book;
    index: number;
}

function BookCardComponent({ book, index }: BookCardProps) {
    return (
        <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.3, delay: index * 0.1 }}
            className="flex flex-col items-center gap-4"
        >
            <div className="relative">
                <Link to={`/book/${book.id}`}>
                    <Book3D
                        coverUrl={book.coverUrl}
                        onClick={() => (window.location.href = `/book/${book.id}`)}
                    />
                </Link>
                <div className="absolute top-2 right-2">
                    <LikeButton
                        key={`like-${book.id}-${book.userInteraction?.isLiked}`}
                        bookId={book.id}
                        isLiked={book.userInteraction?.isLiked ?? false}
                    />
                </div>
            </div>

            <div className="w-40 text-center space-y-2">
                <h3 className="font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary line-clamp-1">
                    {book.title}
                </h3>
                <p className="text-sm text-library-text-secondary dark:text-library-dark-text-secondary">
                    {book.author}
                </p>

                <div className="flex items-center justify-center gap-4 text-sm text-library-text-muted dark:text-library-dark-text-muted">
                    {book.ratingsAverage && (
                        <div className="flex items-center gap-1">
                            <Star className="w-4 h-4 text-library-gold dark:text-library-dark-gold" />
                            <span>{book.ratingsAverage.toFixed(1)}</span>
                        </div>
                    )}
                    {book.numberOfPages && (
                        <div className="flex items-center gap-1">
                            <Clock className="w-4 h-4" />
                            <span>{book.numberOfPages}p</span>
                        </div>
                    )}
                </div>

                <WatchlistButton
                    key={`watchlist-${book.id}-${book.userInteraction?.isWatchlisted}`}
                    bookId={book.id}
                    isWatchlisted={book.userInteraction?.isWatchlisted ?? false}
                />
            </div>
        </motion.div>
    );
}

export const BookCard = React.memo(BookCardComponent);
