import { Routes, Route } from 'react-router-dom';
import { lazy, Suspense } from "react";
import { AuthLayout } from "@/components/layout/AuthLayout";
import { MainLayout } from '@/components/layout/MainLayout';
import LoadingSpinner from '@/components/common/LoadingSpinner';
import { ErrorBoundary } from '@/components/common/ErrorBoundary';

const Home = lazy(() => import('@/pages/Home'));
const Login = lazy(() => import("@/pages/Login"));
const Register = lazy(() => import("@/pages/Register"));
const NotFound = lazy(() => import("@/pages/NotFound"));
const BookReader = lazy(() => import('@/pages/BookReader'));
const Browse = lazy(() => import('@/pages/Browse'));
const UserProfile = lazy(() => import('@/pages/UserProfile'));
const Watchlist = lazy(() => import('@/pages/Watchlist'));
const LikedBooks = lazy(() => import('@/pages/LikedBooks'));

export default function AppRoutes() {
  return (
    <ErrorBoundary>
      <div className="min-h-screen bg-library-background dark:bg-library-dark-background transition-colors">
        <Routes>
          <Route path="/" element={<MainLayout />}>
            <Route
              index
              element={
                <Suspense fallback={<LoadingSpinner fullScreen />}>
                  <Home />
                </Suspense>
              }
            />
            <Route
              path="browse"
              element={
                <Suspense fallback={<LoadingSpinner />}>
                  <Browse />
                </Suspense>
              }
            />
            <Route
              path="book/:id"
              element={
                <Suspense fallback={<LoadingSpinner />}>
                  <BookReader />
                </Suspense>
              }
            />
            <Route
              path="profile"
              element={
                <Suspense fallback={<LoadingSpinner />}>
                  <UserProfile />
                </Suspense>
              }
            />
            <Route
              path="watchlist"
              element={
                <Suspense fallback={<LoadingSpinner />}>
                  <Watchlist />
                </Suspense>
              }
            />
            <Route
              path="liked-books"
              element={
                <Suspense fallback={<LoadingSpinner />}>
                  <LikedBooks />
                </Suspense>
              }
            />
          </Route>

          <Route path="/" element={<AuthLayout />}>
            <Route
              path="login"
              element={
                <Suspense fallback={<LoadingSpinner />}>
                  <Login />
                </Suspense>
              }
            />
            <Route
              path="register"
              element={
                <Suspense fallback={<LoadingSpinner />}>
                  <Register />
                </Suspense>
              }
            />
          </Route>

          <Route
            path="*"
            element={
              <Suspense fallback={<LoadingSpinner />}>
                <NotFound />
              </Suspense>
            }
          />
        </Routes>
      </div>
    </ErrorBoundary>
  );
}
