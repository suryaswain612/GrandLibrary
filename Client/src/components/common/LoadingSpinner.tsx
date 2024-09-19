/* eslint-disable no-undef */
import { Book, BookOpen } from 'lucide-react';

interface LoadingSpinnerProps {
    variant?: 'default' | 'alternative';
    size?: 'small' | 'medium' | 'large';
    showText?: boolean;
    fullScreen?: boolean;
}

const sizeClasses = {
    small: {
        wrapper: 'w-16 h-16',
        book: 'w-8 h-8',
        text: 'text-xs'
    },
    medium: {
        wrapper: 'w-24 h-24',
        book: 'w-12 h-12',
        text: 'text-sm'
    },
    large: {
        wrapper: 'w-32 h-32',
        book: 'w-16 h-16',
        text: 'text-base'
    }
} as const;

export default function LoadingSpinner({
    variant = 'default',
    size = 'medium',
    showText = true,
    fullScreen = false
}: LoadingSpinnerProps = {}): JSX.Element {
    const SpinnerContent = (
        <div className="flex flex-col items-center justify-center" data-testid="loading-spinner">
            {variant === 'default' ? (
                <div className={`relative ${sizeClasses[size].wrapper}`}>
                    <div className="absolute inset-0 rounded-full border-4 border-library-primary/20 dark:border-library-dark-primary/20" />
                    <div className="absolute inset-0 rounded-full border-4 border-library-primary dark:border-library-dark-primary border-t-transparent animate-spin" />
                    <div className="absolute inset-0 flex items-center justify-center animate-spin" style={{ animationDirection: 'reverse', animationDuration: '3s' }}>
                        <Book
                            className={`${sizeClasses[size].book} text-library-primary dark:text-library-dark-primary`}
                        />
                    </div>
                </div>
            ) : (
                <div className={`relative ${sizeClasses[size].wrapper}`}>
                    <div className="absolute inset-0 rounded-lg border-2 border-library-primary/30 dark:border-library-dark-primary/30" />
                    <div className="absolute inset-2 rounded-full border-2 border-library-primary dark:border-library-dark-primary animate-spin"
                        style={{ animationDuration: '3s' }} />
                    <div className="absolute inset-0 flex items-center justify-center">
                        <BookOpen
                            className={`${sizeClasses[size].book} text-library-primary dark:text-library-dark-primary`}
                        />
                    </div>
                </div>
            )}

            {showText && (
                <div className="mt-4 space-y-1 text-center">
                    <p className={`${sizeClasses[size].text} text-library-text-secondary dark:text-library-dark-text-secondary`}>
                        Please wait
                    </p>
                </div>
            )}
        </div>
    );

    if (fullScreen) {
        return (
            <div className="fixed inset-0 z-50 min-h-screen flex items-center justify-center bg-library-background/80 dark:bg-library-dark-background/80 backdrop-blur-sm">
                {SpinnerContent}
            </div>
        );
    }

    return SpinnerContent;
}
