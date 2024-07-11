import { Outlet } from 'react-router-dom';

export function AuthLayout() {
    return (
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background">
            <div className="flex-1">
                <Outlet />
            </div>
        </div>
    );
}
