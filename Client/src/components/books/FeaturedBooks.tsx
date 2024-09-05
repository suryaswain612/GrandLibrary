import { useEffect, useMemo, useState } from 'react';
import { useGetAllBooksQuery } from '../../features/books/booksApi';
import { BookCard } from './BookCard';
import { Pagination } from '../common/Pagination';
import LoadingSpinner from '../common/LoadingSpinner';
import { Filter } from 'lucide-react';
import { useDebounce } from '@/hooks/useDebounce';

interface FeaturedBooksProps {
    // eslint-disable-next-line no-unused-vars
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
    const debouncedSearch = useDebounce(search, 300);

    const { data: books, isLoading, error } = useGetAllBooksQuery({
        page,
        query: debouncedSearch,
        filters: {
            subject: filters.subject || undefined,
            minRating: filters.minRating || undefined
        }
    });

    useEffect(() => {
        setPage(1);
    }, [debouncedSearch, filters]);

    const filteredBooks = useMemo(() => {
        if (!books?.data) return null;

        return {
            data: books.data,
            totalCount: books.totalCount,
            currentPage: page,
            pageSize: books.pageSize || 20,
            totalPages: books.totalPages
        };
    }, [books, page]);

    const handlePageChange = (newPage: number) => {
        setPage(newPage);
        document.getElementById('featured-books')?.scrollIntoView({ behavior: 'smooth' });
    };

    if (isLoading) {
        return (
            <div className="flex-1 flex items-center justify-center">
                <LoadingSpinner />
            </div>
        );
    }

    if (error) {
        return (
            <div className="flex-1 flex items-center justify-center text-library-text-primary dark:text-library-dark-text-primary">
                <p>Error loading books. Please try again later.</p>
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
