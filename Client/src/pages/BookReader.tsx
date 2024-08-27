import { useParams } from 'react-router-dom';
import { useGetBookByIdQuery } from '../features/books/booksApi';
import { LikeButton } from '../components/common/LikeButton';
import { WatchlistButton } from '../components/common/WatchlistButton';
import LoadingSpinner from '../components/common/LoadingSpinner';
import { ErrorState } from '../components/books/ErrorState';

export default function BookReader() {
    const { id } = useParams<{ id: string }>();

    const {
        data: book,
        isLoading: isLoadingBook,
        error: bookError,
        refetch: refetchBook
    } = useGetBookByIdQuery(id!);

    if (isLoadingBook) {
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

    if (!book) {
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
                </div>
            </div>
        </div>
    );
}
