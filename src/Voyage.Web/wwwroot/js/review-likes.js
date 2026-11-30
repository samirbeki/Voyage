(() => {
    'use strict';

    const statusRegion = document.getElementById('client-status');

    function showError(message) {
        if (!statusRegion || !message) {
            return;
        }

        const alert = document.createElement('div');
        alert.className = 'alert alert-danger';
        alert.setAttribute('role', 'alert');
        alert.textContent = message;

        statusRegion.replaceChildren(alert);

        setTimeout(() => {
            statusRegion.replaceChildren();
        }, 4000);
    }

    function updateButton(button, isLiked, count) {
        const label = isLiked ? 'Remove your like' : 'Like this review';

        button.classList.toggle('is-liked', isLiked);
        button.setAttribute('aria-pressed', String(isLiked));
        button.setAttribute('aria-label', `${label} (${count})`);
        button.title = label;

        const icon = button.querySelector('i');

        icon.classList.toggle('bi-heart-fill', isLiked);
        icon.classList.toggle('bi-heart', !isLiked);

        button.querySelector('.review-like-count').textContent = count;
    }

    document.addEventListener('submit', async event => {
        const form = event.target.closest('.review-like-form');

        if (!form) {
            return;
        }

        event.preventDefault();

        const button = form.querySelector('.review-like-btn');

        if (button.disabled) {
            return;
        }

        button.disabled = true;
        button.setAttribute('aria-busy', 'true');

        try {
            const response = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });

            if (response.redirected) {
                window.location.href = response.url;
                return;
            }

            if (response.status === 429) {
                showError('Too many requests. Please wait a moment and try again.');
                return;
            }

            if (!response.ok && response.status !== 409) {
                form.submit();
                return;
            }

            const data = await response.json();

            updateButton(button, data.isLiked, data.count);

            if (!data.success) {
                showError(data.message);
            }
        } catch {
            form.submit();
        } finally {
            button.disabled = false;
            button.removeAttribute('aria-busy');
        }
    });
})();
