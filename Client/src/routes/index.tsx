import { createBrowserRouter, RouteObject } from 'react-router-dom'
import Home from '../pages/Home.tsx'

const routes: RouteObject[] = [
  {
    path: "/",
    element: <Home />,
  },
]

export const router = createBrowserRouter(routes)
