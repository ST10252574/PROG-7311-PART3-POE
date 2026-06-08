// GLMS Site JS
document.addEventListener('DOMContentLoaded', function () {
    const links = document.querySelectorAll('.fb-nav-link');
    links.forEach(link => {
        if (link.href === window.location.href ||
            window.location.pathname.startsWith(new URL(link.href).pathname.replace(/\/$/, ''))) {
            link.style.background = '#334155';
            link.style.color = 'white';
        }
    });
});
