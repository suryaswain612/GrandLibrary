import { useState } from 'react';
import { useNavigate, useLocation, Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { toast } from 'react-hot-toast';
import { Loader2, LogIn, Book } from 'lucide-react';
import { useLoginMutation } from '../features/auth/authApi';
import { useAppDispatch } from '../app/hooks';
import { setCredentials } from '../features/auth/authSlice';

const loginSchema = z.object({
    email: z.string().email('Invalid email address'),
    password: z.string().min(6, 'Password must be at least 6 characters'),
});

type LoginFormData = z.infer<typeof loginSchema>;

export default function Login() {
    const navigate = useNavigate();
    const location = useLocation();
    const dispatch = useAppDispatch();
    const [login] = useLoginMutation();
    const [isLoading, setIsLoading] = useState(false);

    const {
        register,
        handleSubmit,
        formState: { errors },
    } = useForm<LoginFormData>({
        resolver: zodResolver(loginSchema),
    });

    const onSubmit = async (data: LoginFormData) => {
        try {
            setIsLoading(true);
            const result = await login(data).unwrap();
            dispatch(setCredentials(result));

            const from = location.state?.from?.pathname || '/';
            navigate(from, { replace: true });

            toast.success('Successfully logged in!');
        } catch (error) {
            toast.error('Failed to login. Please check your credentials.');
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
                        Welcome Back
                    </h2>
                    <p className="mt-2 text-sm text-library-text-secondary dark:text-library-dark-text-secondary">
                        Don't have an account?{' '}
                        <Link
                            to="/register"
                            className="font-medium text-library-primary dark:text-library-dark-primary hover:text-library-secondary dark:hover:text-library-dark-secondary"
                        >
                            Create one here
                        </Link>
                    </p>
                </div>

                <form className="mt-8 space-y-6" onSubmit={handleSubmit(onSubmit)}>
                    <div className="rounded-md space-y-4">
                        <div>
                            <label htmlFor="email" className="block text-sm font-medium text-library-text-primary dark:text-library-dark-text-primary">
                                Email address
                            </label>
                            <input
                                id="email"
                                type="email"
                                {...register('email')}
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
                                {...register('password')}
                                className="mt-1 block w-full px-4 py-3 bg-white dark:bg-library-dark-background border border-library-wood/30 dark:border-library-dark-wood/30 rounded-lg focus:ring-2 focus:ring-library-primary dark:focus:ring-library-dark-primary focus:border-transparent transition-colors"
                                disabled={isLoading}
                            />
                            {errors.password && (
                                <p className="mt-1 text-sm text-red-600 dark:text-red-400">{errors.password.message}</p>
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
                                <LogIn className="h-5 w-5" />
                                Sign in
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
