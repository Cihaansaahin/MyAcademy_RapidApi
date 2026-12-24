// Lagoona - tüm sayfalarda ortak arayüz davranışları (veri çekme yok)

// 1) Favori kalbi: sadece görsel, bir yere kaydedilmez
document.addEventListener('click', function (e) {
    const btn = e.target.closest('.fav-btn');
    if (!btn) return;

    const active = btn.classList.toggle('is-active');
    btn.querySelector('i').className = active ? 'bi bi-heart-fill' : 'bi bi-heart';
    btn.setAttribute('aria-label', active ? 'Favorilerden çıkar' : 'Favorilere ekle');
});

// 2) data-navigate işaretli açılır kutular: seçilen seçeneğin değeri bir adres, oraya git
//    (liste sayfasındaki "Sırala" kutusu)
document.querySelectorAll('select[data-navigate]').forEach(function (select) {
    select.addEventListener('change', function () {
        window.location.href = select.value;
    });
});
