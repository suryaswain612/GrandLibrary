import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { toast } from 'react-hot-toast';
import { Loader2, UserPlus, Book } from 'lucide-react';
import { useRegisterMutation } from '../features/auth/authApi';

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

interface ApiErrorResponse {
    data?: {
        errors?: string[];
    };
    status?: number;
}

export default function Register() {
    const navigate = useNavigate();
    const [register] = useRegisterMutation();
    const [isLoading, setIsLoading] = useState(false);

    const {
        register: registerField,
        handleSubmit,
        formState: { errors },
    } = useForm<RegisterFormData>({
        resolver: zodResolver(registerSchema),
    });

    const onSubmit = async (data: RegisterFormData) => {
        try {
            setIsLoading(true);
            const result = await register({
                firstName: data.firstName,
                lastName: data.lastName,
                email: data.email,
                password: data.password,
                confirmPassword: data.confirmPassword,
            }).unwrap();

            navigate('/', { replace: true });
            toast.success(`Registration successful! ${result}`);
        } catch (error) {
            const apiError = error as ApiErrorResponse;
            const errorMessage = apiError.data?.errors?.[0];
            toast.error(`Failed to register. Please try again. ${errorMessage}`);
        } finally {
            setIsLoading(false);
        }
    };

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

                <form className="mt-8 space-y-6" onSubmit={handleSubmit(onSubmit)}>
                    <div className="rounded-md space-y-4">
                        <div>
                            <label htmlFor="firstName" className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                                First Name
                            </label>
                            <input
                                id="firstName"
                                type="text"
                                {...registerField('firstName')}
                                className="mt-1 block w-full px-4 py-3 bg-white dark:bg-library-dark-background border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent transition-colors"
                                disabled={isLoading}
                            />
                            {errors.firstName && (
                                <p className="mt-1 text-sm text-red-600 dark:text-red-400">{errors.firstName.message}</p>
                            )}
                        </div>
                        <div>
                            <label htmlFor="lastName" className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                                Last Name
                            </label>
                            <input
                                id="lastName"
                                type="text"
                                {...registerField('lastName')}
                                className="mt-1 block w-full px-4 py-3 bg-white dark:bg-library-dark-background border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent transition-colors"
                                disabled={isLoading}
                            />
                            {errors.lastName && (
                                <p className="mt-1 text-sm text-red-600 dark:text-red-400">{errors.lastName.message}</p>
                            )}
                        </div>
                        <div>
                            <label htmlFor="email" className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                                Email address
                            </label>
                            <input
                                id="email"
                                type="email"
                                {...registerField('email')}
                                className="mt-1 block w-full px-4 py-3 bg-white dark:bg-library-dark-background border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent transition-colors"
                                disabled={isLoading}
                            />
                            {errors.email && (
                                <p className="mt-1 text-sm text-red-600 dark:text-red-400">{errors.email.message}</p>
                            )}
                        </div>
                        <div>
                            <label htmlFor="password" className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                                Password
                            </label>
                            <input
                                id="password"
                                type="password"
                                {...registerField('password')}
                                className="mt-1 block w-full px-4 py-3 bg-white dark:bg-library-dark-background border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent transition-colors"
                                disabled={isLoading}
                            />
                            {errors.password && (
                                <p className="mt-1 text-sm text-red-600 dark:text-red-400">{errors.password.message}</p>
                            )}
                        </div>
                        <div>
                            <label htmlFor="confirmPassword" className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                                Confirm Password
                            </label>
                            <input
                                id="confirmPassword"
                                type="password"
                                {...registerField('confirmPassword')}
                                className="mt-1 block w-full px-4 py-3 bg-white dark:bg-library-dark-background border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent transition-colors"
                                disabled={isLoading}
                            />
                            {errors.confirmPassword && (
                                <p className="mt-1 text-sm text-red-600 dark:text-red-400">{errors.confirmPassword.message}</p>
                            )}
                        </div>
                    </div>

                    <button
                        type="submit"
                        disabled={isLoading}
                        className="w-full flex justify-center items-center gap-2 px-4 py-3 border border-transparent rounded-lg text-white bg-library-primary dark:bg-library-dark-primary hover:bg-library-secondary dark:hover:bg-library-dark-secondary focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-library-primary dark:focus:ring-library-dark-primary disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
                    >
                        {isLoading ? (
                            <Loader2 className="h-5 w-5 animate-spin" />
                        ) : (
                            <>
                                <UserPlus className="h-5 w-5" />
                                Create Account
                            </>
                        )}
                    </button>
                </form>

                {/* Decorative bottom border */}
                <div className="absolute bottom-0 left-0 right-0 h-1 bg-gradient-to-r from-library-wood/0 via-library-wood/30 dark:via-library-dark-wood/30 to-library-wood/0" />
            </div>
        </div>
    );
}
