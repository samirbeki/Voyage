(() => {
    'use strict';

    const match = /^#comments-(\d+)$/.exec(window.location.hash);

    if (!match || !window.bootstrap) {
        return;
    }

    const section = document.getElementById(`comments-${match[1]}`);

    if (!section) {
        return;
    }

    window.bootstrap.Collapse.getOrCreateInstance(section, { toggle: false }).show();

    const review = section.closest('.review-item');

    if (review) {
        review.scrollIntoView({ block: 'start' });
    }
})();
