import { Outlet } from 'react-router-dom';
import { Navigation } from './Navigation';

export function AuthLayout() {
    return (
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background">
            <Navigation />
            <div className="flex-1">
                <Outlet />
            </div>
        </div>
    );
}
