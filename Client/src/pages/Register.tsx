import { Link } from 'react-router-dom';
import { z } from 'zod';
import { Book } from 'lucide-react';

const registerSchema = z.object({
    firstName: z.string().min(2, 'First Name must be at least 2 characters'),
    lastName: z.string().min(2, 'Last Name must be at least 2 characters'),
    email: z.string().email('Invalid email address'),
    password: z.string().min(6, 'Password must be at least 6 characters'),
    confirmPassword: z.string(),
}).refine((data) => data.password === data.confirmPassword, {
    message: "Passwords don't match",
    path: ["confirmPassword"],
});

type RegisterFormData = z.infer<typeof registerSchema>;

export default function Register() {

    return (
        <div className="min-h-[calc(100vh-5rem)] flex items-center justify-center px-4 sm:px-6 lg:px-8 bg-library-background dark:bg-library-dark-background relative">
            {/* Victorian decorative pattern overlay */}
            <div className="absolute inset-0 victorian-border opacity-10 dark:opacity-5" />

            <div className="max-w-md w-full space-y-8 bg-library-paper dark:bg-library-dark-paper p-8 rounded-lg shadow-xl relative">
                <div className="text-center">
                    <div className="mx-auto w-16 h-16 bg-library-primary/10 dark:bg-library-dark-primary/10 rounded-full flex items-center justify-center">
                        <Book className="w-8 h-8 text-library-primary dark:text-library-dark-primary" />
                    </div>
                    <h2 className="mt-6 text-3xl font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary">
                        Join the Library
                    </h2>
                    <p className="mt-2 text-sm text-library-text-secondary dark:text-library-dark-text-secondary">
                        Already have an account?{' '}
                        <Link
                            to="/login"
                            className="font-medium text-library-primary dark:text-library-dark-primary hover:text-library-secondary dark:hover:text-library-dark-secondary"
                        >
                            Sign in here
                        </Link>
                    </p>
                </div>

                {/* Decorative bottom border */}
                <div className="absolute bottom-0 left-0 right-0 h-1 bg-gradient-to-r from-library-wood/0 via-library-wood/30 dark:via-library-dark-wood/30 to-library-wood/0" />
            </div>
        </div>
    );
}
