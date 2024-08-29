import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { motion } from 'framer-motion';
import { ChevronLeft, ChevronRight } from 'lucide-react';
import { useGetBookByIdQuery, useGetAuthorDetailsQuery } from '../features/books/booksApi';
import { createBookPages } from '../lib/bookUtils';
import { PageContent } from '../components/books/PageContent';
import { LikeButton } from '../components/common/LikeButton';
import { WatchlistButton } from '../components/common/WatchlistButton';
import LoadingSpinner from '../components/common/LoadingSpinner';
import { ErrorState } from '../components/books/ErrorState';
import { cn } from '../lib/utils';
import { BookPage } from '@/types/bookTypes';

export default function BookReader() {
    const { id } = useParams<{ id: string }>();
    const [currentPage, setCurrentPage] = useState(0);
    const [isFlipping, setIsFlipping] = useState(false);
    const [pages, setPages] = useState<BookPage[]>([]);

    const {
        data: book,
        isLoading: isLoadingBook,
        error: bookError,
        refetch: refetchBook
    } = useGetBookByIdQuery(id!);

    const {
        data: authorDetails,
        isLoading: isLoadingAuthor
    } = useGetAuthorDetailsQuery(
        book?.authors?.[0]?.key?.replace('/authors/', '') ?? '',
        { skip: !book?.authors?.[0]?.key }
    );

    useEffect(() => {
        const handleKeyDown = (e: KeyboardEvent) => {
            if (e.key === 'ArrowLeft') {
                previousPage();
            } else if (e.key === 'ArrowRight') {
                nextPage();
            }
        };
        window.addEventListener('keydown', handleKeyDown);
        return () => window.removeEventListener('keydown', handleKeyDown);
    }, [currentPage, isFlipping]);

    useEffect(() => {
        if (book) {
            const bookPages = createBookPages(book, authorDetails);
            setPages(bookPages);
        }
    }, [book, authorDetails]);

    const nextPage = () => {
        if (currentPage < pages.length - 1 && !isFlipping) {
            setIsFlipping(true);
            setTimeout(() => {
                setCurrentPage(prev => prev + 1);
                setIsFlipping(false);
            }, 900);
        }
    };

    const previousPage = () => {
        if (currentPage > 0 && !isFlipping) {
            setIsFlipping(true);
            setTimeout(() => {
                setCurrentPage(prev => prev - 1);
                setIsFlipping(false);
            }, 900);
        }
    };

    if (isLoadingBook || isLoadingAuthor) {
        return (
            <div className="min-h-screen bg-library-background dark:bg-library-dark-background flex items-center justify-center">
                <LoadingSpinner size="large" variant="alternative" showText />
            </div>
        );
    }

    if (bookError) {
        return (
            <ErrorState
                message="Failed to load book. Please try again."
                onRetry={refetchBook}
            />
        );
    }

    if (!book || pages.length === 0) {
        return (
            <ErrorState message="Book not found" />
        );
    }

    return (
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background flex flex-col items-center justify-center py-24 px-4 relative">
            <div className="relative">
                <div className="w-[720px] h-[511px] shadow-2xl relative bg-library-paper dark:bg-library-dark-paper rounded-lg overflow-hidden">
                    <div className="absolute top-4 right-4 flex gap-2 z-20">
                        <LikeButton
                            bookId={id!}
                            isLiked={book.userInteraction?.isLiked}
                            size="md"
                            className="relative p-2 bg-library-paper/90 dark:bg-library-dark-paper/90"
                        />
                        <WatchlistButton
                            bookId={id!}
                            isWatchlisted={book.userInteraction?.isWatchlisted}
                            variant="icon"
                            size="md"
                            className="bg-library-paper/90 dark:bg-library-dark-paper/90"
                        />
                    </div>

                    <div className="w-full h-full flex relative" style={{ perspective: '1200px' }}>
                        <motion.div
                            className="absolute w-full h-full"
                            style={{
                                transformOrigin: 'left center',
                                transformStyle: 'preserve-3d',
                                backfaceVisibility: 'hidden'
                            }}
                            animate={{
                                rotateY: isFlipping ? -180 : 0
                            }}
                            transition={{
                                duration: 0.9,
                                ease: [0.645, 0.045, 0.355, 1]
                            }}
                        >
                            <div className="absolute w-full h-full backface-hidden bg-gradient-to-r from-library-wood/10 dark:from-library-dark-wood/10 to-transparent to-[18%]">
                                <PageContent page={pages[currentPage]} />
                            </div>
                        </motion.div>
                    </div>
                </div>

                <div className="absolute left-0 right-0 bottom-[-80px] flex justify-center items-center gap-8">
                    <button
                        onClick={previousPage}
                        disabled={currentPage === 0 || isFlipping}
                        className={cn(
                            "p-4 bg-library-primary dark:bg-library-dark-primary text-white rounded-full",
                            "hover:bg-library-secondary dark:hover:bg-library-dark-secondary",
                            "transition-colors shadow-lg",
                            "disabled:opacity-50 disabled:cursor-not-allowed"
                        )}
                    >
                        <ChevronLeft className="w-6 h-6" />
                    </button>
                    <span className="font-serif text-base text-library-text-primary dark:text-library-dark-text-primary bg-library-paper/90 dark:bg-library-dark-paper/90 px-6 py-3 rounded-full shadow-lg">
                        Page {currentPage + 1} of {pages.length}
                    </span>
                    <button
                        onClick={nextPage}
                        disabled={currentPage === pages.length - 1 || isFlipping}
                        className={cn(
                            "p-4 bg-library-primary dark:bg-library-dark-primary text-white rounded-full",
                            "hover:bg-library-secondary dark:hover:bg-library-dark-secondary",
                            "transition-colors shadow-lg",
                            "disabled:opacity-50 disabled:cursor-not-allowed"
                        )}
                    >
                        <ChevronRight className="w-6 h-6" />
                    </button>
                </div>
            </div>
        </div>
    );
}
