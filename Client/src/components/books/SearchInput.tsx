import { Search } from 'lucide-react';

interface SearchInputProps {
    value: string;
    // eslint-disable-next-line no-unused-vars
    onChange: (value: string) => void;
}

export function SearchInput({ value, onChange }: SearchInputProps) {
    return (
        <div className="relative">
            <input
                type="text"
                placeholder="Search books..."
                value={value}
                onChange={(e) => onChange(e.target.value)}
                className="w-full pl-10 pr-4 py-2 bg-white/80 dark:bg-library-dark-background/80 border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent transition-colors"
            />
            <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-library-text-muted dark:text-library-dark-text-muted w-5 h-5" />
        </div>
    );
}
