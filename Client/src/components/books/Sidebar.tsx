/* eslint-disable no-unused-vars */
import { SearchInput } from './SearchInput';
import { FilterSection } from './FilterSection';

interface Filters {
    subject?: string;
    minRating?: number;
}

interface SidebarProps {
    search: string;
    onSearchChange: (value: string) => void;
    filters: Filters;
    subjects: string[];
    onFilterChange: (filters: Filters) => void;
    onClearFilters: () => void;
    hasActiveFilters: boolean;
}

export function Sidebar({
    search,
    onSearchChange,
    filters,
    subjects,
    onFilterChange,
    onClearFilters,
    hasActiveFilters
}: SidebarProps) {
    return (
        <div className="w-80 h-full overflow-y-auto">
            <div className="p-6 space-y-6">
                <SearchInput value={search} onChange={onSearchChange} />
                <FilterSection
                    filters={filters}
                    subjects={subjects}
                    onFilterChange={onFilterChange}
                    onClearFilters={onClearFilters}
                    hasActiveFilters={hasActiveFilters}
                />
            </div>
        </div>
    );
}
