/* eslint-disable no-unused-vars */
import { useMemo } from 'react';
import { BookCard } from './BookCard';
import { Pagination } from '../common/Pagination';
import LoadingSpinner from '../common/LoadingSpinner';
import { Filter } from 'lucide-react';
import { PaginatedResult, Book } from '@/types/bookTypes';

interface FeaturedBooksProps {
    setIsSidebarOpen: (open: boolean) => void;
    isSidebarOpen: boolean;
    search: string;
    filters: {
        genre?: string;
        minRating?: number;
    };
    books?: PaginatedResult<Book>;
    page: number;
    onPageChange: (page: number) => void;
}

export function FeaturedBooks({
    setIsSidebarOpen,
    isSidebarOpen,
    search,
    filters,
    books,
    page,
    onPageChange
}: FeaturedBooksProps) {
    const filteredBooks = useMemo(() => {
        if (!books?.data) return null;

        let filtered = books.data;

        // Apply client-side rating filter if specified
        if (filters.minRating) {
            filtered = filtered.filter(book => (book.ratingsAverage || 0) >= filters.minRating!);
        }

        return {
            data: filtered,
            totalCount: books.totalCount,
            currentPage: page,
            pageSize: books.pageSize || 20,
            totalPages: books.totalPages
        };
    }, [books, filters.minRating, page]);

    const handlePageChange = (newPage: number) => {
        onPageChange(newPage);
        document.getElementById('featured-books')?.scrollIntoView({ behavior: 'smooth' });
    };

    if (!books) {
        return (
            <div className="flex-1 flex items-center justify-center">
                <LoadingSpinner />
            </div>
        );
    }

    if (!filteredBooks || filteredBooks.data.length === 0) {
        return (
            <div className="flex-1 p-6">
                <div className="flex items-center justify-between mb-6">
                    <h2 className="text-2xl font-serif font-medium text-library-text-primary dark:text-library-dark-text-primary">
                        Featured Books
                    </h2>
                    <button
                        onClick={() => setIsSidebarOpen(!isSidebarOpen)}
                        className="p-2 text-library-text-primary dark:text-library-dark-text-primary hover:text-library-primary dark:hover:text-library-dark-primary transition-colors"
                        aria-label={isSidebarOpen ? 'Hide filters' : 'Show filters'}
                    >
                        <Filter className="w-5 h-5" />
                    </button>
                </div>
                <div className="flex items-center justify-center h-[calc(100vh-16rem)] text-library-text-primary dark:text-library-dark-text-primary">
                    <p>No books found. Try adjusting your filters.</p>
                </div>
            </div>
        );
    }

    return (
        <div className="flex-1 p-6" id="featured-books">
            <div className="flex items-center justify-between mb-6">
                <h2 className="text-2xl font-serif font-medium text-library-text-primary dark:text-library-dark-text-primary">
                    {search ? 'Search Results' : filters.genre ? `${filters.genre} Books` : 'Featured Books'}
                </h2>
                <button
                    onClick={() => setIsSidebarOpen(!isSidebarOpen)}
                    className="p-2 text-library-text-primary dark:text-library-dark-text-primary hover:text-library-primary dark:hover:text-library-dark-primary transition-colors"
                    aria-label={isSidebarOpen ? 'Hide filters' : 'Show filters'}
                >
                    <Filter className="w-5 h-5" />
                </button>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 2xl:grid-cols-5 gap-6">
                {filteredBooks.data.map((book, index) => (
                    <BookCard key={book.id} book={book} index={index} />
                ))}
            </div>

            {filteredBooks.totalPages > 1 && (
                <div className="mt-8 flex justify-center">
                    <Pagination
                        currentPage={filteredBooks.currentPage}
                        totalPages={filteredBooks.totalPages}
                        onPageChange={handlePageChange}
                    />
                </div>
            )}
        </div>
    );
}
