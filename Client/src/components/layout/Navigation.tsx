import { Link, useNavigate } from 'react-router-dom';
import { Book, LogOut, User, Moon, Sun } from 'lucide-react';
import { useAppDispatch, useAppSelector } from '../../app/hooks';
import { logout, selectCurrentUser } from '../../features/auth/authSlice';
import { useState } from 'react';

export function Navigation() {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const user = useAppSelector(selectCurrentUser);
    const [isDark, setIsDark] = useState(false);

    const handleLogout = () => {
        dispatch(logout());
        navigate('/login');
    };

    const toggleDarkMode = () => {
        setIsDark(!isDark);
        document.documentElement.classList.toggle('dark');
    };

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
                            title={isDark ? 'Switch to light mode' : 'Switch to dark mode'}
                        >
                            {isDark ? <Sun className="w-5 h-5" /> : <Moon className="w-5 h-5" />}
                        </button>

                        {user ? (
                            <div className="flex items-center gap-6">
                                <Link
                                    to="/profile"
                                    className="flex items-center gap-2 text-library-text-primary dark:text-library-dark-text-primary hover:text-library-primary dark:hover:text-library-dark-primary transition-colors"
                                >
                                    <div className="w-8 h-8 rounded-full bg-library-primary/10 dark:bg-library-dark-primary/10 flex items-center justify-center">
                                        <User className="w-4 h-4" />
                                    </div>
                                    <span className="font-serif hidden md:inline">{user.firstName} {user.lastName}</span>
                                </Link>
                                <button
                                    onClick={handleLogout}
                                    className="flex items-center gap-2 px-4 py-2 rounded-lg border border-library-wood/30 dark:border-library-dark-wood/30 text-library-text-primary dark:text-library-dark-text-primary hover:bg-library-wood/10 dark:hover:bg-library-dark-wood/10 transition-colors"
                                >
                                    <LogOut className="w-4 h-4" />
                                    <span className="font-serif hidden md:inline">Logout</span>
                                </button>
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
