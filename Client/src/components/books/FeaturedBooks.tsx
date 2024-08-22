import { useGetAllBooksQuery } from '../../features/books/booksApi';
import { BookCard } from './BookCard';
import LoadingSpinner from '../common/LoadingSpinner';

export function FeaturedBooks() {
    const { data: books, isLoading, error } = useGetAllBooksQuery({ page: 1, query: "" });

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
                Failed to load featured stories
            </div>
        );
    }

    return (
        <section className="py-12 px-6 bg-library-paper/50 dark:bg-library-dark-paper/50 backdrop-blur-sm border-y border-library-wood/10 dark:border-library-dark-wood/10">
            <div className="max-w-7xl mx-auto">
                <h2 className="text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary mb-8">
                    Featured Books
                </h2>
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8 justify-items-center">
                    {books?.data.map((book, index) => (
                        <BookCard key={book.id} book={book} index={index} />
                    ))}
                </div>
            </div>
        </section>
    );
}
