(() => {
    'use strict';
    // A document on our origin ends the external redirect chain before Strict cookies are used.
    const continuation = document.querySelector('[data-account-continue]');
    if (continuation) {
        const destination = new URL(continuation.href, location.href);
        if (destination.origin === location.origin) location.replace(destination.href);
    }
    // Linking was explicitly requested before Google. Finish with the current session's CSRF token.
    const link = document.querySelector('form[data-google-link="ready"]');
    if (link) link.requestSubmit(link.querySelector('[data-google-complete]'));
})();
