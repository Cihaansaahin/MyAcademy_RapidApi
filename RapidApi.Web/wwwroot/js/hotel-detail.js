// Lagoona - otel detay sayfası: fotoğraf şeridinin ok butonları (veri çekme yok)
// Favori kalbi site.js'te (tüm sayfalarda ortak)

(function () {
    const track = document.getElementById('photoTrack');
    if (!track) return;   // otelin fotoğrafı yoksa şerit hiç çizilmez

    document.querySelectorAll('.slider-btn').forEach(function (btn) {
        btn.addEventListener('click', function () {
            // Bir fotoğraf genişliği + aradaki boşluk kadar kaydır
            const item = track.querySelector('.photo-item');
            const gap = parseFloat(getComputedStyle(track).columnGap) || 0;
            const step = item ? item.offsetWidth + gap : track.clientWidth;

            track.scrollBy({ left: step * parseInt(btn.dataset.dir, 10), behavior: 'smooth' });
        });
    });
})();
