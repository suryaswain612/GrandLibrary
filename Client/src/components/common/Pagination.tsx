/* eslint-disable no-unused-vars */
import React, { useState, useEffect } from 'react';
import { ChevronLeft, ChevronRight } from 'lucide-react';
import { cn } from '../../lib/utils';

interface PaginationProps {
    currentPage: number;
    totalPages: number;
    onPageChange: (page: number) => void;
    className?: string;
}

export function Pagination({ currentPage, totalPages, onPageChange, className }: PaginationProps) {
    const [inputPage, setInputPage] = useState(currentPage.toString());

    useEffect(() => {
        setInputPage(currentPage.toString());
    }, [currentPage]);

    const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const value = e.target.value;
        if (value === '' || /^\d+$/.test(value)) {
            setInputPage(value);
        }
    };

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        const newPage = parseInt(inputPage, 10);
        if (newPage && newPage > 0 && newPage <= totalPages) {
            onPageChange(newPage);
        } else {
            setInputPage(currentPage.toString());
        }
    };

    const handleBlur = () => {
        if (!inputPage) {
            setInputPage(currentPage.toString());
        }
    };

    return (
        <div className={cn("flex items-center justify-center gap-4", className)}>
            <button
                onClick={() => onPageChange(currentPage - 1)}
                disabled={currentPage === 1}
                className="flex items-center gap-1 px-4 py-2 rounded-md bg-library-primary/10 dark:bg-library-dark-primary/10 text-library-primary dark:text-library-dark-primary hover:bg-library-primary/20 dark:hover:bg-library-dark-primary/20 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
            >
                <ChevronLeft className="w-4 h-4" />
                Previous
            </button>

            <form onSubmit={handleSubmit} className="flex items-center gap-2">
                <input
                    type="text"
                    value={inputPage}
                    onChange={handleInputChange}
                    onBlur={handleBlur}
                    className="w-16 text-center px-3 py-2 rounded-md bg-white dark:bg-library-dark-paper border border-library-wood/20 dark:border-library-dark-wood/20 focus:outline-none focus:ring-2 focus:ring-library-primary/50 dark:focus:ring-library-dark-primary/50"
                    aria-label="Page number"
                />
                <span className="text-library-text-secondary dark:text-library-dark-text-secondary">
                    of {totalPages}
                </span>
            </form>

            <button
                onClick={() => onPageChange(currentPage + 1)}
                disabled={currentPage === totalPages}
                className="flex items-center gap-1 px-4 py-2 rounded-md bg-library-primary/10 dark:bg-library-dark-primary/10 text-library-primary dark:text-library-dark-primary hover:bg-library-primary/20 dark:hover:bg-library-dark-primary/20 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
            >
                Next
                <ChevronRight className="w-4 h-4" />
            </button>
        </div>
    );
}
