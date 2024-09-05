import { useState, useMemo } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { FeaturedBooks } from '@/components/books/FeaturedBooks';
import { useGetAllBooksQuery } from '@/features/books/booksApi';
import { Sidebar } from '@/components/books/Sidebar';

interface Filters {
    subject?: string;
    minRating?: number;
}

export default function Browse() {
    const [filters, setFilters] = useState<Partial<Filters>>({});
    const [search, setSearch] = useState('');
    const [isSidebarOpen, setIsSidebarOpen] = useState(true);

    const { data: initialData } = useGetAllBooksQuery({ page: 1, query: "" });

    const subjects = useMemo(() => {
        if (!initialData?.data) return [];
        return Array.from(new Set(initialData.data.flatMap(book => book.subjects))).sort();
    }, [initialData]);

    const hasActiveFilters = Boolean(filters.subject || filters.minRating || search);

    const handleFilterChange = (newFilters: Partial<Filters>) => {
        setFilters(newFilters);
    };

    const clearFilters = () => {
        setFilters({});
        setSearch('');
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
                                subjects={subjects}
                                onFilterChange={handleFilterChange}
                                onClearFilters={clearFilters}
                                hasActiveFilters={hasActiveFilters}
                            />
                        </motion.aside>
                    )}
                </AnimatePresence>

                <main className="flex-1">
                    <FeaturedBooks
                        setIsSidebarOpen={setIsSidebarOpen}
                        isSidebarOpen={isSidebarOpen}
                        search={search}
                        filters={filters}
                    />
                </main>
            </div>
        </div>
    );
}
