import { Outlet } from 'react-router-dom';
import { Navigation } from './Navigation';
import { Footer } from '../common/Footer';

export function MainLayout() {
    return (
        <div className="min-h-screen flex flex-col bg-library-background dark:bg-library-dark-background">
            <Navigation />
            <main className="flex-grow pt-20">
                <Outlet />
            </main>
            <Footer />
        </div>
    );
}
