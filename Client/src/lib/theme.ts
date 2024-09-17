export function initializeTheme() {
    const saved = localStorage.getItem('theme');
    // if I want to default to dark, I can do it here
    // const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
    // const isDark = saved ? saved === 'dark' : prefersDark;
    const isDark = saved === 'dark';

    if (isDark) {
        document.documentElement.classList.add('dark');
    } else {
        document.documentElement.classList.remove('dark');
    }

    return isDark;
}
