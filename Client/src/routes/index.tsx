import { createBrowserRouter, RouteObject } from 'react-router-dom'
import { lazy, Suspense } from "react";
import { AuthLayout } from "@/components/layout/AuthLayout";
import { MainLayout } from '@/components/layout/MainLayout';
import LoadingSpinner from '@/components/common/LoadingSpinner';

const Home = lazy(() => import('../pages/Home'));
const Login = lazy(() => import("../pages/Login"));
const Register = lazy(() => import("../pages/Register"));
const NotFound = lazy(() => import("../pages/NotFound"));
const BookReader = lazy(() => import('@/pages/BookReader'));
const Browse = lazy(() => import('@/pages/Browse'));

const routes: RouteObject[] = [
  {
    path: '/',
    element: <MainLayout />,
    children: [
      {
        path: '/',
        element: (
          <Suspense fallback={<LoadingSpinner fullScreen />}>
            <Home />
          </Suspense>
        ),
      },
      {
        path: '/browse',
        element: (
          <Suspense fallback={<LoadingSpinner />}>
            <Browse />
          </Suspense>
        ),
      },
      {
        path: '/book/:id',
        element: (
          <Suspense fallback={<LoadingSpinner />}>
            <BookReader />
          </Suspense>
        ),
      },
    ],
  },
  {
    path: "/",
    element: <AuthLayout />,
    children: [
      {
        path: "login",
        element: (
          <Suspense fallback={<LoadingSpinner fullScreen />}>
            <Login />
          </Suspense>
        )
      },
      {
        path: "register",
        element: (
          <Suspense fallback={<LoadingSpinner fullScreen />}>
            <Register />
          </Suspense>
        )
      },
    ],
  },
  {
    path: "*",
    element: (
      <Suspense fallback={<LoadingSpinner fullScreen />}>
        <NotFound />
      </Suspense>
    )
  },
];

export const router = createBrowserRouter(routes);
