import { Outlet } from 'react-router-dom';
import { Navigation } from './Navigation';
import { Footer } from '../common/Footer';

export function AuthLayout() {
    return (
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background">
            <Navigation />
            <div className="flex-1">
                <Outlet />
            </div>
            <Footer />
        </div>
    );
}
