import { Link } from 'react-router-dom';
import { Book, User, Moon, Sun, ChevronDown } from 'lucide-react';
import { useAppSelector, useAppDispatch } from '../../store/hooks';
import { selectCurrentUser } from '../../features/auth/authSlice';
import { selectIsDark, toggleTheme } from '../../features/theme/themeSlice';
import { LogoutButton } from '../common/LogoutButton';
import { useState, useRef, useEffect } from 'react';

export function Navigation() {
    const user = useAppSelector(selectCurrentUser);
    const isDark = useAppSelector(selectIsDark);
    const dispatch = useAppDispatch();
    const [isDropdownOpen, setIsDropdownOpen] = useState(false);
    const dropdownRef = useRef<HTMLDivElement>(null);

    const toggleDarkMode = () => {
        dispatch(toggleTheme());
    };

    useEffect(() => {
        const handleClickOutside = (event: MouseEvent) => {
            if (dropdownRef.current && !dropdownRef.current.contains(event.target as Node)) {
                setIsDropdownOpen(false);
            }
        };

        document.addEventListener('mousedown', handleClickOutside);
        return () => document.removeEventListener('mousedown', handleClickOutside);
    }, []);

    return (
        <nav className="fixed top-0 left-0 right-0 z-50 bg-library-paper dark:bg-library-dark-paper border-b border-library-wood/20 dark:border-library-dark-wood/20">
            <div className="max-w-7xl mx-auto">
                <div className="flex justify-between h-20 px-6">
                    <div className="flex items-center gap-8">
                        <Link
                            to="/"
                            className="flex items-center gap-3 text-library-primary dark:text-library-dark-primary hover:text-library-secondary dark:hover:text-library-dark-secondary transition-colors"
                        >
                            <div className="w-10 h-10 rounded-full bg-library-primary/10 dark:bg-library-dark-primary/10 flex items-center justify-center">
                                <Book className="w-6 h-6" />
                            </div>
                            <span className="text-xl font-serif font-bold">Grand Library</span>
                        </Link>

                        <div className="hidden md:flex items-center gap-6">
                            <Link
                                to="/browse"
                                className="font-serif text-library-text-primary dark:text-library-dark-text-primary hover:text-library-primary dark:hover:text-library-dark-primary transition-colors"
                            >
                                Browse Stories
                            </Link>
                        </div>
                    </div>

                    <div className="flex items-center gap-6">
                        <button
                            onClick={toggleDarkMode}
                            className="p-2 text-library-text-primary dark:text-library-dark-text-primary hover:text-library-primary dark:hover:text-library-dark-primary transition-colors"
                            aria-label="Toggle dark mode"
                        >
                            {isDark ? <Sun className="w-5 h-5" /> : <Moon className="w-5 h-5" />}
                        </button>

                        {user ? (
                            <div className="flex items-center gap-4">
                                <div className="relative" ref={dropdownRef}>
                                    <button
                                        onClick={() => setIsDropdownOpen(!isDropdownOpen)}
                                        className="flex items-center gap-2 text-library-text-primary dark:text-library-dark-text-primary hover:text-library-primary dark:hover:text-library-dark-primary transition-colors"
                                    >
                                        <User className="w-5 h-5" />
                                        <span>{user.firstName} {user.lastName}</span>
                                        <ChevronDown className={`w-4 h-4 transition-transform ${isDropdownOpen ? 'transform rotate-180' : ''}`} />
                                    </button>

                                    {isDropdownOpen && (
                                        <div className="absolute right-0 mt-2 w-48 rounded-md shadow-lg bg-library-paper dark:bg-library-dark-paper border border-library-wood/20 dark:border-library-dark-wood/20">
                                            <div className="py-1">
                                                <Link
                                                    to="/profile"
                                                    className="block px-4 py-2 text-sm text-library-text-primary dark:text-library-dark-text-primary hover:bg-library-primary/10 dark:hover:bg-library-dark-primary/10"
                                                    onClick={() => setIsDropdownOpen(false)}
                                                >
                                                    Profile
                                                </Link>
                                                <Link
                                                    to="/watchlist"
                                                    className="block px-4 py-2 text-sm text-library-text-primary dark:text-library-dark-text-primary hover:bg-library-primary/10 dark:hover:bg-library-dark-primary/10"
                                                    onClick={() => setIsDropdownOpen(false)}
                                                >
                                                    Watchlist
                                                </Link>
                                                <Link
                                                    to="/liked-books"
                                                    className="block px-4 py-2 text-sm text-library-text-primary dark:text-library-dark-text-primary hover:bg-library-primary/10 dark:hover:bg-library-dark-primary/10"
                                                    onClick={() => setIsDropdownOpen(false)}
                                                >
                                                    Liked Books
                                                </Link>
                                            </div>
                                        </div>
                                    )}
                                </div>
                                <LogoutButton />
                            </div>
                        ) : (
                            <Link
                                to="/login"
                                className="flex items-center gap-2 px-4 py-2 rounded-lg bg-library-primary dark:bg-library-dark-primary text-white hover:bg-library-secondary dark:hover:bg-library-dark-secondary transition-colors"
                            >
                                <User className="w-4 h-4" />
                                <span className="font-serif">Sign In</span>
                            </Link>
                        )}
                    </div>
                </div>
            </div>
        </nav>
    );
}
