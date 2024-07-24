import { Link } from 'react-router-dom';
import { Book } from 'lucide-react';

export function Navigation() {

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


                    </div>


                </div>
            </div>
        </nav>
    );
}
