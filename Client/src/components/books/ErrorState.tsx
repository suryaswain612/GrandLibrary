import { AlertCircle } from 'lucide-react';

interface ErrorStateProps {
    message: string;
    onRetry?: () => void;
}

export function ErrorState({ message, onRetry }: ErrorStateProps) {
    return (
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background flex flex-col items-center justify-center p-4">
            <div className="text-red-500 mb-4">
                <AlertCircle className="w-12 h-12" />
            </div>
            <h2 className="text-xl font-serif text-library-text-primary dark:text-library-dark-text-primary mb-4 text-center">
                {message}
            </h2>
            {onRetry && (
                <button
                    onClick={onRetry}
                    className="px-4 py-2 bg-library-primary dark:bg-library-dark-primary text-white rounded-md hover:bg-library-secondary dark:hover:bg-library-dark-secondary transition-colors"
                >
                    Try Again
                </button>
            )}
        </div>
    );
}
