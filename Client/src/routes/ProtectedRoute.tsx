import React, { useEffect } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAppSelector, useAppDispatch } from '../app/hooks';
import { selectIsAuthenticated, selectAuthLoading, logout, setAuthLoading } from '../features/auth/authSlice';
import { LoadingSpinner } from '../components/common/LoadingSpinner';
import { jwtDecode } from "jwt-decode";

interface ProtectedRouteProps {
    children: React.ReactNode;
}

interface DecodedToken {
    Id: string;
    Email: string;
    FirstName: string;
    LastName: string;
    Username: string;
    ip: string;
    roles: string;
    exp: number;
    iss: string;
    aud: string;
}

export function ProtectedRoute({ children }: ProtectedRouteProps) {
    const isAuthenticated = useAppSelector(selectIsAuthenticated);
    const isLoading = useAppSelector(selectAuthLoading);
    const auth = useAppSelector(state => state.auth);
    const location = useLocation();
    const dispatch = useAppDispatch();

    useEffect(() => {
        const verifyAuth = () => {
            try {
                if (!auth.token) {
                    dispatch(logout());
                    return;
                }

                const decoded: DecodedToken = jwtDecode(auth.token);
                const currentTime = Date.now() / 1000;

                if (decoded.exp < currentTime) {
                    dispatch(logout());
                    return;
                }

                dispatch(setAuthLoading(false));
            } catch (error) {
                console.error("Auth verification error:", error);
                dispatch(logout());
            } finally {
                dispatch(setAuthLoading(false));
            }
        };

        verifyAuth();

        const timeoutId = setTimeout(() => {
            dispatch(setAuthLoading(false));
        }, 5000);

        return () => clearTimeout(timeoutId);
    }, [dispatch, auth.token]);

    if (isLoading) {
        return <LoadingSpinner />;
    }

    if (!isAuthenticated) {
        return <Navigate to="/login" state={{ from: location }} replace />;
    }

    return <>{children}</>;
}
