(() => {
    'use strict';

    const storageKey = 'voyage-theme';
    const root = document.documentElement;
    const systemDark = window.matchMedia('(prefers-color-scheme: dark)');

    function readStored() {
        try {
            const value = localStorage.getItem(storageKey);
            return value === 'dark' || value === 'light' ? value : null;
        } catch {
            return null;
        }
    }

    function store(theme) {
        try {
            localStorage.setItem(storageKey, theme);
        } catch {
        }
    }

    function currentTheme() {
        return readStored() ?? (systemDark.matches ? 'dark' : 'light');
    }

    function updateToggle(theme) {
        const toggle = document.getElementById('theme-toggle');

        if (!toggle) {
            return;
        }

        const isDark = theme === 'dark';
        const label = isDark ? 'Switch to light mode' : 'Switch to dark mode';

        toggle.setAttribute('aria-label', label);
        toggle.setAttribute('aria-pressed', String(isDark));
        toggle.title = label;

        const icon = toggle.querySelector('i');

        icon.classList.toggle('bi-sun', isDark);
        icon.classList.toggle('bi-moon-stars', !isDark);
    }

    function apply(theme) {
        root.setAttribute('data-bs-theme', theme);
        updateToggle(theme);
    }

    apply(currentTheme());

    systemDark.addEventListener('change', () => {
        if (!readStored()) {
            apply(currentTheme());
        }
    });

    document.addEventListener('DOMContentLoaded', () => {
        updateToggle(currentTheme());

        const toggle = document.getElementById('theme-toggle');

        if (!toggle) {
            return;
        }

        toggle.addEventListener('click', () => {
            const next = root.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';

            store(next);
            apply(next);
        });
    });
})();
