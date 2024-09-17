import { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { selectIsDark, setTheme } from '../features/theme/themeSlice';

export function useDarkMode() {
  const dispatch = useDispatch();
  const isDark = useSelector(selectIsDark);

  useEffect(() => {
    const root = window.document.documentElement;
    if (isDark) {
      root.classList.add('dark');
    } else {
      root.classList.remove('dark');
    }

    const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
    const handleChange = (e: MediaQueryListEvent) => {
      dispatch(setTheme(e.matches));
    };

    mediaQuery.addEventListener('change', handleChange);
    return () => mediaQuery.removeEventListener('change', handleChange);
  }, [dispatch, isDark]);

  const setIsDark = (value: boolean) => {
    dispatch(setTheme(value));
  };

  return [isDark, setIsDark] as const;
}
