import { useState, useMemo } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { FeaturedBooks } from '@/components/books/FeaturedBooks';
import { useGetAllBooksQuery, useGetGenresQuery, useGetBooksByGenreQuery } from '@/features/books/booksApi';
import { Sidebar } from '@/components/books/Sidebar';

interface Filters {
    genre?: string;
    minRating?: number;
}

export default function Browse() {
    const [filters, setFilters] = useState<Filters>({});
    const [search, setSearch] = useState('');
    const [isSidebarOpen, setIsSidebarOpen] = useState(true);
    const [page, setPage] = useState(1);

    const { data: genres = [] } = useGetGenresQuery();
    const { data: searchResults } = useGetAllBooksQuery({ 
        page, 
        query: search 
    }, { 
        skip: !!filters.genre 
    });
    const { data: genreResults } = useGetBooksByGenreQuery({ 
        genre: filters.genre!, 
        page 
    }, { 
        skip: !filters.genre 
    });

    const books = filters.genre ? genreResults : searchResults;
    const hasActiveFilters = Boolean(filters.genre || filters.minRating || search);

    const handleFilterChange = (newFilters: Filters) => {
        if (newFilters.genre !== filters.genre) {
            setPage(1);
        }
        setFilters(newFilters);
    };

    const clearFilters = () => {
        setFilters({});
        setSearch('');
        setPage(1);
    };

    return (
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background">
            <div className="flex">
                <AnimatePresence>
                    {isSidebarOpen && (
                        <motion.aside
                            initial={{ width: 0, opacity: 0 }}
                            animate={{ width: 320, opacity: 1 }}
                            exit={{ width: 0, opacity: 0 }}
                            transition={{ duration: 0.3 }}
                            className="sticky top-20 h-[calc(100vh-5rem)] bg-library-paper dark:bg-library-dark-paper border-r border-library-wood/20 dark:border-library-dark-wood/20 overflow-hidden"
                        >
                            <Sidebar
                                search={search}
                                onSearchChange={setSearch}
                                filters={filters}
                                genres={genres.map(g => g.name)}
                                onFilterChange={handleFilterChange}
                                onClearFilters={clearFilters}
                                hasActiveFilters={hasActiveFilters}
                            />
                        </motion.aside>
                    )}
                </AnimatePresence>

                <FeaturedBooks
                    setIsSidebarOpen={setIsSidebarOpen}
                    isSidebarOpen={isSidebarOpen}
                    search={search}
                    filters={filters}
                    books={books}
                    page={page}
                    onPageChange={setPage}
                />
            </div>
        </div>
    );
}
