/* eslint-disable no-unused-vars */
import { useEffect, useMemo, useState } from 'react';
import { useGetAllBooksQuery } from '../../features/books/booksApi';
import { BookCard } from './BookCard';
import { Pagination } from '../common/Pagination';
import LoadingSpinner from '../common/LoadingSpinner';
import { Filter } from 'lucide-react';

interface FeaturedBooksProps {
    setIsSidebarOpen: (open: boolean) => void;
    isSidebarOpen: boolean;
    search: string;
    filters: {
        subject?: string;
        minRating?: number;
    };
}

export function FeaturedBooks({ setIsSidebarOpen, isSidebarOpen, search, filters }: FeaturedBooksProps) {
    const [page, setPage] = useState(1);
    const { data: books, isLoading, error } = useGetAllBooksQuery({
        page,
        query: search || ""
    });

    useEffect(() => {
        setPage(1);
    }, [search, filters]);

    const filteredBooks = useMemo(() => {
        if (!books?.data) return null;

        let filtered = books.data;

        if (filters?.subject) {
            filtered = filtered.filter(book =>
                book.subjects.includes(filters.subject!)
            );
        }

        if (filters?.minRating) {
            filtered = filtered.filter(book =>
                (book.ratingsAverage || 0) >= filters.minRating!
            );
        }

        const totalFilteredCount = filtered.length;
        const pageSize = books.pageSize || 20;
        const totalPages = Math.ceil(totalFilteredCount / pageSize);

        filtered = filtered.slice((page - 1) * pageSize, page * pageSize);

        return {
            data: filtered,
            totalCount: totalFilteredCount,
            currentPage: page,
            pageSize: pageSize,
            totalPages: totalPages
        };
    }, [books, filters, page]);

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
                Failed to load books
            </div>
        );
    }

    if (!filteredBooks || filteredBooks.data.length === 0) {
        return (
            <section className="py-12 px-6">
                <div className="max-w-7xl mx-auto text-center">
                    <h2 className="text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary mb-4">
                        No Books Found
                    </h2>
                    <p className="text-library-text-secondary dark:text-library-dark-text-secondary">
                        Try adjusting your filters or search criteria
                    </p>
                </div>
            </section>
        );
    }

    return (
        <section id="featured-books" className="py-12 px-6 bg-library-paper/50 dark:bg-library-dark-paper/50 backdrop-blur-sm border-y border-library-wood/10 dark:border-library-dark-wood/10">
            <div className="max-w-7xl mx-auto">
                <div className="flex justify-between items-center mb-8">
                    <div className="flex items-center gap-4">
                        <h2 className="text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary">
                            {search ? 'Search Results' : 'Featured Books'}
                        </h2>
                        <button
                            onClick={() => setIsSidebarOpen(!isSidebarOpen)}
                            className="lg:hidden p-2 text-library-text-primary dark:text-library-dark-text-primary hover:text-library-primary dark:hover:text-library-dark-primary"
                        >
                            <Filter className="w-6 h-6" />
                        </button>
                    </div>
                    {filteredBooks && (
                        <span className="text-sm text-library-text-secondary dark:text-library-dark-text-secondary">
                            Showing {(page - 1) * filteredBooks.pageSize + 1}-
                            {Math.min(page * filteredBooks.pageSize, filteredBooks.totalCount)} of {filteredBooks.totalCount} books
                        </span>
                    )}
                </div>

                {filteredBooks && filteredBooks.totalPages > 1 && (
                    <Pagination
                        currentPage={filteredBooks.currentPage}
                        totalPages={filteredBooks.totalPages}
                        onPageChange={handlePageChange}
                        className="mb-8"
                    />
                )}

                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-5 gap-x-2 gap-y-6 justify-items-center">
                    {filteredBooks.data
                        .slice((page - 1) * (books?.pageSize || 20), page * (books?.pageSize || 20))
                        .map((book, index) => (
                            <BookCard key={book.id} book={book} index={index} />
                        ))}
                </div>

                {filteredBooks && filteredBooks.totalPages > 1 && (
                    <Pagination
                        currentPage={filteredBooks.currentPage}
                        totalPages={filteredBooks.totalPages}
                        onPageChange={handlePageChange}
                        className="mt-8"
                    />
                )}
            </div>
        </section>
    );
}
