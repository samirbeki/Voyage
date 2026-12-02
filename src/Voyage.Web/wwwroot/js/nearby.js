(() => {
    'use strict';

    const form = document.querySelector('[data-nearby-form]');

    if (!form) {
        return;
    }

    const button = form.querySelector('[data-nearby-button]');
    const sorting = form.querySelector('[name="sorting"]');
    const latitude = form.querySelector('[name="latitude"]');
    const longitude = form.querySelector('[name="longitude"]');
    const status = document.querySelector('[data-nearby-status]');

    function showStatus(message) {
        if (!status) {
            return;
        }

        status.textContent = message;
        status.hidden = !message;
    }

    function hasLocation() {
        return latitude.value !== '' && longitude.value !== '';
    }

    function locate() {
        if (!('geolocation' in navigator)) {
            showStatus('Your browser does not support location.');
            return;
        }

        button.disabled = true;
        showStatus('Finding your location...');

        navigator.geolocation.getCurrentPosition(
            position => {
                latitude.value = position.coords.latitude.toFixed(2);
                longitude.value = position.coords.longitude.toFixed(2);
                sorting.value = 'Nearest';
                form.submit();
            },
            error => {
                button.disabled = false;
                showStatus(error.code === error.PERMISSION_DENIED
                    ? 'Location access was denied. Allow it in your browser to sort by distance.'
                    : 'Your location could not be found. Please try again.');
            },
            { enableHighAccuracy: false, timeout: 10000, maximumAge: 600000 });
    }

    button.addEventListener('click', locate);

    form.addEventListener('submit', event => {
        if (sorting.value === 'Nearest' && !hasLocation()) {
            event.preventDefault();
            locate();
            return;
        }

        if (sorting.value !== 'Nearest') {
            latitude.value = '';
            longitude.value = '';
        }
    });
})();
