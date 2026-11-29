// Theme management (Dark / Light mode persisted in localStorage)
(function () {
    const STORAGE_KEY = 'theme';
    const root = document.documentElement;

    function isDark() {
        return root.classList.contains('dark');
    }

    function applyTheme(theme) {
        if (theme === 'dark') {
            root.classList.add('dark');
        } else {
            root.classList.remove('dark');
        }
        localStorage.setItem(STORAGE_KEY, theme);
        updateThemeUI();
    }

    function updateThemeUI() {
        const dark = isDark();
        document.querySelectorAll('[data-theme-label]').forEach(el => {
            el.textContent = dark ? 'Light Mode' : 'Dark Mode';
        });
        document.querySelectorAll('[data-theme-icon="sun"]').forEach(el => {
            el.classList.toggle('hidden', !dark);
        });
        document.querySelectorAll('[data-theme-icon="moon"]').forEach(el => {
            el.classList.toggle('hidden', dark);
        });
    }

    document.addEventListener('DOMContentLoaded', () => {
        updateThemeUI();
        document.querySelectorAll('[data-theme-toggle]').forEach(btn => {
            btn.addEventListener('click', () => {
                applyTheme(isDark() ? 'light' : 'dark');
            });
        });
    });
})();
