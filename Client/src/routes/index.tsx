import { createBrowserRouter, RouteObject } from 'react-router-dom'
import { lazy } from "react";
import { AuthLayout } from "../components/layout/AuthLayout";

const Home = lazy(() => import('../pages/Home'));
const Login = lazy(() => import("../pages/Login"));

const routes: RouteObject[] = [
  {
    path: "/",
    element: <Home />,
  },
  {
    path: "/",
    element: <AuthLayout />,
    children: [
      { path: "login", element: <Login /> },
    ],
  },
]

export const router = createBrowserRouter(routes)
