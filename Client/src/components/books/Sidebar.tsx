/* eslint-disable no-unused-vars */
import { SearchInput } from './SearchInput';
import { FilterSection } from './FilterSection';

interface Filters {
    genre?: string;
    minRating?: number;
}

interface SidebarProps {
    search: string;
    onSearchChange: (value: string) => void;
    filters: Filters;
    genres: string[];
    onFilterChange: (filters: Filters) => void;
    onClearFilters: () => void;
    hasActiveFilters: boolean;
}

export function Sidebar({
    search,
    onSearchChange,
    filters,
    genres,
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
                    genres={genres}
                    onFilterChange={onFilterChange}
                    onClearFilters={onClearFilters}
                    hasActiveFilters={hasActiveFilters}
                />
            </div>
        </div>
    );
}
