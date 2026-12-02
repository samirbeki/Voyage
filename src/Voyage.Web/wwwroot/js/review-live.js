(() => {
    'use strict';

    const section = document.querySelector('[data-live-destination]');

    if (!section || !window.signalR) {
        return;
    }

    const destinationId = Number(section.dataset.liveDestination);

    const connection = new window.signalR.HubConnectionBuilder()
        .withUrl('/hubs/destinations')
        .withAutomaticReconnect()
        .build();

    function findReview(container, reviewId) {
        return container.querySelector(`.review-item[data-review-id="${reviewId}"]`);
    }

    function updateLikes(reviewId, count) {
        const review = findReview(section, reviewId);

        if (!review) {
            return;
        }

        review.querySelectorAll('.review-like-count').forEach(counter => {
            counter.textContent = count;
        });
    }

    async function refreshComments(reviewId) {
        const review = findReview(section, reviewId);

        if (!review) {
            return;
        }

        try {
            const response = await fetch(window.location.pathname, { cache: 'no-store' });

            if (!response.ok) {
                return;
            }

            const page = new DOMParser().parseFromString(await response.text(), 'text/html');
            const fresh = findReview(page, reviewId);

            if (!fresh) {
                return;
            }

            const selector = '.review-reply-list, .review-reply-empty';
            const current = review.querySelector(`.review-replies ${selector}`);
            const updated = fresh.querySelector(`.review-replies ${selector}`);

            if (current && updated) {
                current.replaceWith(updated);
            }

            const count = review.querySelector('.review-replies-count');
            const freshCount = fresh.querySelector('.review-replies-count');

            if (count && freshCount) {
                count.textContent = freshCount.textContent;
            }
        } catch {
        }
    }

    function join() {
        return connection.invoke('JoinDestination', destinationId);
    }

    connection.on('LikesChanged', updateLikes);
    connection.on('CommentsChanged', refreshComments);
    connection.onreconnected(join);

    connection.start()
        .then(join)
        .catch(() => {
        });
})();
