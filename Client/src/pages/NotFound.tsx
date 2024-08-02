import { useNavigate } from 'react-router-dom';
import { FileQuestion } from 'lucide-react';

export default function NotFound() {
    const navigate = useNavigate();

    return (
        <div className="min-h-[calc(100vh-5rem)] flex items-center justify-center px-4 sm:px-6 lg:px-8 bg-library-background dark:bg-library-dark-background relative">
            <div className="absolute inset-0 victorian-border opacity-10 dark:opacity-5" />

            <div className="max-w-md w-full space-y-6 bg-library-paper dark:bg-library-dark-paper p-8 rounded-lg shadow-xl relative text-center">
                <div className="mx-auto w-16 h-16 bg-library-primary/10 dark:bg-library-dark-primary/10 rounded-full flex items-center justify-center">
                    <FileQuestion className="w-8 h-8 text-library-primary dark:text-library-dark-primary" />
                </div>
                <h1 className="mt-4 text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary">
                    Page Not Found
                </h1>
                <p className="text-sm text-library-text-secondary dark:text-library-dark-text-secondary">
                    The page you're looking for doesn't exist or has been moved.
                </p>
                <button
                    onClick={() => navigate('/')}
                    className="w-full flex justify-center items-center gap-2 px-4 py-3 border border-transparent rounded-lg text-white bg-library-primary dark:bg-library-dark-primary hover:bg-library-secondary dark:hover:bg-library-dark-secondary focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-library-primary dark:focus:ring-library-dark-primary transition-colors"
                >
                    Go Home
                </button>
            </div>
        </div>
    );
}
