import { useState } from 'react';
import { useGetAllBooksQuery } from '../../features/books/booksApi';
import { BookCard } from './BookCard';
import { Pagination } from '../common/Pagination';
import LoadingSpinner from '../common/LoadingSpinner';

export function FeaturedBooks() {
    const [page, setPage] = useState(1);
    const { data: books, isLoading, error } = useGetAllBooksQuery({ page, query: "" });

    const handlePageChange = (newPage: number) => {
        setPage(newPage);
        document.getElementById('featured-books')?.scrollIntoView({ behavior: 'smooth' });
    };

    if (isLoading) {
        return (
            <div className="flex justify-center items-center h-64">
                <LoadingSpinner size="large" />
            </div>
        );
    }

    if (error) {
        return (
            <div className="text-center text-red-600">
                Failed to load featured books
            </div>
        );
    }

    return (
        <section id="featured-books" className="py-12 px-6 bg-library-paper/50 dark:bg-library-dark-paper/50 backdrop-blur-sm border-y border-library-wood/10 dark:border-library-dark-wood/10">
            <div className="max-w-7xl mx-auto">
                <div className="flex justify-between items-center mb-8">
                    <h2 className="text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary">
                        Featured Books
                    </h2>
                    {books && (
                        <span className="text-sm text-library-text-secondary dark:text-library-dark-text-secondary">
                            Showing {(page - 1) * books.pageSize + 1}-
                            {Math.min(page * books.pageSize, books.totalCount)} of {books.totalCount} books
                        </span>
                    )}
                </div>

                {books && books.totalPages > 1 && (
                    <Pagination
                        currentPage={books.currentPage}
                        totalPages={books.totalPages}
                        onPageChange={handlePageChange}
                        className="mb-8"
                    />
                )}

                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-5 gap-x-2 gap-y-6 justify-items-center">
                    {books?.data.map((book, index) => (
                        <BookCard key={book.id} book={book} index={index} />
                    ))}
                </div>

                {books && books.totalPages > 1 && (
                    <Pagination
                        currentPage={books.currentPage}
                        totalPages={books.totalPages}
                        onPageChange={handlePageChange}
                        className="mt-8"
                    />
                )}
            </div>
        </section>
    );
}
