import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import { jwtDecode } from "jwt-decode";
import type { RootState } from "../../store";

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

interface User {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
    username: string;
    roles: string;
}

interface AuthState {
    user: User | null;
    token: string | null;
    refreshToken: string | null;
    isAuthenticated: boolean;
    isLoading: boolean;
}

const loadState = (): AuthState => {
    try {
        const authState = localStorage.getItem("auth");
        if (authState) {
            return JSON.parse(authState);
        }
    } catch (e) {
        console.error("Error loading auth state:", e);
    }
    return {
        user: null,
        token: null,
        refreshToken: null,
        isAuthenticated: false,
        isLoading: false,
    };
};

const initialState: AuthState = {
    ...loadState(),
    isLoading: true,
};

export const authSlice = createSlice({
    name: "auth",
    initialState,
    reducers: {
        setCredentials: (
            state,
            action: PayloadAction<{ accessToken: string; refreshToken: string; refreshTokenExpiryTime: string }>
        ) => {
            try {
                const decoded: DecodedToken = jwtDecode(action.payload.accessToken);
                state.user = {
                    id: decoded.Id,
                    email: decoded.Email,
                    firstName: decoded.FirstName,
                    lastName: decoded.LastName,
                    username: decoded.Username,
                    roles: decoded.roles,
                };
                state.token = action.payload.accessToken;
                state.refreshToken = action.payload.refreshToken;
                state.isAuthenticated = true;
                localStorage.setItem("auth", JSON.stringify(state));
            } catch (error) {
                console.error("Invalid token format:", error);
            }
        },
        logout: (state) => {
            state.user = null;
            state.token = null;
            state.refreshToken = null;
            state.isAuthenticated = false;
            localStorage.removeItem("auth");
        },
        setAuthLoading: (state, action: PayloadAction<boolean>) => {
            state.isLoading = action.payload;
        },
    },
});

export const { setCredentials, logout, setAuthLoading } = authSlice.actions;

export const selectAuthLoading = (state: RootState) => state.auth.isLoading;
export const selectCurrentUser = (state: RootState) => state.auth.user;
export const selectIsAuthenticated = (state: RootState) =>
    state.auth.isAuthenticated;

export default authSlice.reducer;
