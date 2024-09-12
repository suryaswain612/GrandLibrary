import { useState } from 'react';
import { useGetLikedBooksQuery } from '@/features/books/booksApi';
import { BookCard } from '@/components/books/BookCard';
import { Pagination } from '@/components/common/Pagination';
import LoadingSpinner from '@/components/common/LoadingSpinner';

export default function LikedBooks() {
    const [page, setPage] = useState(1);
    const { data: books, isLoading } = useGetLikedBooksQuery(page);

    const handlePageChange = (newPage: number) => {
        setPage(newPage);
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    if (isLoading) {
        return (
            <div className="flex justify-center items-center min-h-screen">
                <LoadingSpinner />
            </div>
        );
    }

    if (!books || books.data.length === 0) {
        return (
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
                <h1 className="text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary mb-8">
                    Liked Books
                </h1>
                <div className="text-center py-12">
                    <p className="text-library-text-secondary dark:text-library-dark-text-secondary">
                        You haven't liked any books yet. Start exploring and like the books you enjoy!
                    </p>
                </div>
            </div>
        );
    }

    return (
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
            <h1 className="text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary mb-8">
                Liked Books
            </h1>

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 2xl:grid-cols-5 gap-6">
                {books.data.map((book, index) => (
                    <BookCard 
                        key={book.id} 
                        book={book} 
                        index={index}
                    />
                ))}
            </div>

            {books.totalPages > 1 && (
                <div className="mt-8 flex justify-center">
                    <Pagination
                        currentPage={books.currentPage}
                        totalPages={books.totalPages}
                        onPageChange={handlePageChange}
                    />
                </div>
            )}
        </div>
    );
}
