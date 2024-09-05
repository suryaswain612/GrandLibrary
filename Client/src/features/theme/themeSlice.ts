import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import type { RootState } from '../../store';
import { initializeTheme } from '../../lib/theme';

interface ThemeState {
    isDark: boolean;
}

const getInitialState = (): ThemeState => {
    if (typeof window === 'undefined') return { isDark: false };
    
    return {
        isDark: initializeTheme()
    };
};

const themeSlice = createSlice({
    name: 'theme',
    initialState: getInitialState(),
    reducers: {
        setTheme: (state, action: PayloadAction<boolean>) => {
            state.isDark = action.payload;
            if (typeof window !== 'undefined') {
                localStorage.setItem('theme', action.payload ? 'dark' : 'light');
                const root = window.document.documentElement;
                if (action.payload) {
                    root.classList.add('dark');
                } else {
                    root.classList.remove('dark');
                }
            }
        },
        toggleTheme: (state) => {
            state.isDark = !state.isDark;
            if (typeof window !== 'undefined') {
                localStorage.setItem('theme', state.isDark ? 'dark' : 'light');
                const root = window.document.documentElement;
                if (state.isDark) {
                    root.classList.add('dark');
                } else {
                    root.classList.remove('dark');
                }
            }
        }
    }
});

export const { setTheme, toggleTheme } = themeSlice.actions;

export const selectIsDark = (state: RootState) => state.theme.isDark;

export default themeSlice.reducer;
