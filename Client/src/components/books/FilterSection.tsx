import { X } from 'lucide-react';

interface FilterSectionProps {
    filters: {
        subject?: string;
        minRating?: number;
    };
    subjects: string[];
    // eslint-disable-next-line no-unused-vars
    onFilterChange: (filters: unknown) => void;
    onClearFilters: () => void;
    hasActiveFilters: boolean;
}

const RATING_OPTIONS = [
    { value: 4, label: '4+ Stars' },
    { value: 3, label: '3+ Stars' },
    { value: 2, label: '2+ Stars' },
    { value: 1, label: '1+ Stars' }
];

export function FilterSection({ filters, subjects, onFilterChange, onClearFilters, hasActiveFilters }: FilterSectionProps) {
    return (
        <div className="space-y-4">
            <div className="flex items-center justify-between">
                <h3 className="text-lg font-serif font-medium text-library-text-primary dark:text-library-dark-text-primary">
                    Filters
                </h3>
                {hasActiveFilters && (
                    <button
                        onClick={onClearFilters}
                        className="flex items-center gap-1 text-sm text-library-text-muted dark:text-library-dark-text-muted hover:text-library-primary dark:hover:text-library-dark-primary"
                    >
                        <X className="w-4 h-4" />
                        Clear all
                    </button>
                )}
            </div>

            {/* Subject Filter */}
            <div className="space-y-2">
                <label className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                    Subject
                </label>
                <select
                    value={filters.subject || ''}
                    onChange={(e) => onFilterChange({ ...filters, subject: e.target.value || undefined })}
                    className="w-full p-2 bg-white/80 dark:bg-library-dark-background/80 border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent"
                >
                    <option value="">All Subjects</option>
                    {subjects.map((subject) => (
                        <option key={subject} value={subject}>
                            {subject}
                        </option>
                    ))}
                </select>
            </div>

            {/* Rating Filter */}
            <div className="space-y-2">
                <label className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                    Minimum Rating
                </label>
                <select
                    value={filters.minRating || ''}
                    onChange={(e) => onFilterChange({ ...filters, minRating: Number(e.target.value) || undefined })}
                    className="w-full p-2 bg-white/80 dark:bg-library-dark-background/80 border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent"
                >
                    <option value="">Any Rating</option>
                    {RATING_OPTIONS.map(({ value, label }) => (
                        <option key={value} value={value}>
                            {label}
                        </option>
                    ))}
                </select>
            </div>
        </div>
    );
}
