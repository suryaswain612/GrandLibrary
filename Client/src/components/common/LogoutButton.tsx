import React from 'react';
import { LogOut } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-hot-toast';
import { useAppDispatch } from '../../store/hooks';
import { logoutUser } from '../../features/auth/authSlice';

interface LogoutButtonProps {
    showText?: boolean;
    className?: string;
}

export const LogoutButton: React.FC<LogoutButtonProps> = ({
    showText = true,
    className = "flex items-center gap-2 px-4 py-2 rounded-lg border border-library-wood/30 dark:border-library-dark-wood/30 text-library-text-primary dark:text-library-dark-text-primary hover:bg-library-wood/10 dark:hover:bg-library-dark-wood/10 transition-colors"
}) => {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();
    const [isLoggingOut, setIsLoggingOut] = React.useState(false);

    const handleLogout = async () => {
        setIsLoggingOut(true);
        try {
            await dispatch(logoutUser());
            toast.success('Successfully logged out!');
            navigate('/login');
        } catch (error) {
            console.error('Logout failed:', error);
            toast.error(`Logout failed: ${error}`);
        } finally {
            setIsLoggingOut(false);
        }
    };

    return (
        <button
            onClick={handleLogout}
            disabled={isLoggingOut}
            className={className}
            title="Logout"
        >
            <LogOut className="w-4 h-4" />
            {showText && (
                <span className="font-serif hidden md:inline">
                    {isLoggingOut ? 'Logging out...' : 'Logout'}
                </span>
            )}
        </button>
    );
};
