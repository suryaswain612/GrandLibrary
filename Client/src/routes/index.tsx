import { createBrowserRouter, RouteObject } from 'react-router-dom'
import { lazy, Suspense } from "react";
import { AuthLayout } from "../components/layout/AuthLayout";

const Home = lazy(() => import('../pages/Home'));
const Login = lazy(() => import("../pages/Login"));
const Register = lazy(() => import("../pages/Register"));
const NotFound = lazy(() => import("../pages/NotFound"));

const routes: RouteObject[] = [
  {
    path: "/",
    element: <Home />,
  },
  {
    path: "/",
    element: <AuthLayout />,
    children: [
      { path: "login", element: <Suspense fallback={"loading ..."}><Login /></Suspense> },
      { path: "register", element: <Suspense fallback={"loading ..."}><Register /></Suspense> },
    ],
  },
  {
    path: "*",
    element: <Suspense fallback={"loading ..."}><NotFound /></Suspense>
  },
]

export const router = createBrowserRouter(routes)
