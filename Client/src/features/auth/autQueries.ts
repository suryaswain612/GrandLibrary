import { fetchBaseQuery, BaseQueryFn, FetchArgs, FetchBaseQueryError } from '@reduxjs/toolkit/query/react';
import type { RootState } from '../../store';
import { AuthResponse } from '../../types/authTypes';
import { setCredentials, clearAuth } from '../../features/auth/authSlice';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export const baseQuery = fetchBaseQuery({
    baseUrl: `${API_BASE_URL}/api`,
    prepareHeaders: (headers, { getState }) => {
        const token = (getState() as RootState).auth.token;
        if (token) {
            headers.set('authorization', `Bearer ${token}`);
        }
        return headers;
    },
});

export const baseQueryWithReauth: BaseQueryFn<
    string | FetchArgs,
    unknown,
    FetchBaseQueryError
> = async (args, api, extraOptions) => {
    let result = await baseQuery(args, api, extraOptions);

    if (result.error && result.error.status === 401) {
        const state = api.getState() as RootState;
        const refreshToken = state.auth.refreshToken;
        const userEmail = state.auth.user?.email;

        if (refreshToken && userEmail) {
            const refreshResult = await baseQuery(
                {
                    url: 'identity/refresh',
                    method: 'POST',
                    body: {
                        email: userEmail,
                        refreshToken: refreshToken,
                    },
                },
                api,
                extraOptions
            );

            if (refreshResult.data) {
                api.dispatch(setCredentials(refreshResult.data as AuthResponse));
                result = await baseQuery(args, api, extraOptions);
            } else {
                api.dispatch(clearAuth());
            }
        } else {
            api.dispatch(clearAuth());
        }
    }

    return result;
};
