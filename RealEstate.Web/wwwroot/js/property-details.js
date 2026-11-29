(function () {
    var main = document.getElementById('gdMainPhoto');
    var index = document.getElementById('gdPhotoIndex');
    var thumbs = document.querySelectorAll('[data-gd-thumb]');
    if (!main || !thumbs.length) return;

    thumbs.forEach(function (thumb) {
        thumb.addEventListener('click', function () {
            main.src = thumb.dataset.src;
            main.alt = thumb.dataset.alt;
            if (index) index.textContent = thumb.dataset.index;
            thumbs.forEach(function (t) {
                t.classList.toggle('is-active', t === thumb);
                t.setAttribute('aria-pressed', t === thumb ? 'true' : 'false');
            });
        });
    });
})();
