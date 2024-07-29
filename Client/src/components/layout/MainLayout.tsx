import { Outlet } from 'react-router-dom';
import { Navigation } from './Navigation';

export function MainLayout() {
    return (
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background">
            <Navigation />
            <div className="pt-20">
                <Outlet />
            </div>
        </div>
    );
}
