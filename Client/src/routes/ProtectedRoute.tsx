import React, { useEffect } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAppSelector, useAppDispatch } from '../store/hooks';
import {
    selectIsAuthenticated,
    selectAuthLoading,
    setAuthLoading,
    logoutUser
} from '../features/auth/authSlice';
import { LoadingSpinner } from '../components/common/LoadingSpinner';
import { verifyToken } from '../lib/authUtils';

interface ProtectedRouteProps {
    children: React.ReactNode;
}

export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children }) => {
    const isAuthenticated = useAppSelector(selectIsAuthenticated);
    const isLoading = useAppSelector(selectAuthLoading);
    const auth = useAppSelector(state => state.auth);
    const location = useLocation();
    const dispatch = useAppDispatch();

    useEffect(() => {
        // eslint-disable-next-line no-undef
        let timeoutId: NodeJS.Timeout;

        const verifyAuth = async () => {
            try {
                if (!auth.token || !verifyToken(auth.token)) {
                    await dispatch(logoutUser());
                    return;
                }
                dispatch(setAuthLoading(false));
            } catch (error) {
                console.error('Auth verification error:', error);
                await dispatch(logoutUser());
            } finally {
                dispatch(setAuthLoading(false));
            }
        };

        verifyAuth();

        timeoutId = setTimeout(() => {
            dispatch(setAuthLoading(false));
        }, 5000);

        return () => {
            if (timeoutId) {
                clearTimeout(timeoutId);
            }
        };
    }, [dispatch, auth.token]);

    if (isLoading) {
        return <LoadingSpinner />;
    }

    if (!isAuthenticated) {
        return <Navigate to="/login" state={{ from: location }} replace />;
    }

    return <>{children}</>;
};
