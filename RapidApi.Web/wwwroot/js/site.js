// Lagoona - tüm sayfalarda ortak arayüz davranışları (veri çekme yok)

// ---------- Yükleniyor göstergesi (Aşama 6) ----------
// Sayfalar sunucuda hazırlanıyor; API cevabı gelene kadar eski sayfa ekranda kalır.
// Bu sürede _Layout'taki #pageLoader katmanı gösterilir. Yeni sayfa gelince kendiliğinden kaybolur.
const pageLoader = document.getElementById('pageLoader');
const pageLoaderText = document.getElementById('pageLoaderText');

function showLoader(text) {
    if (!pageLoader) return;
    pageLoaderText.textContent = text;
    pageLoader.hidden = false;
}

function hideLoader() {
    if (pageLoader) pageLoader.hidden = true;

    // "Aranıyor…" durumundaki butonları eski haline getir
    document.querySelectorAll('.is-loading').forEach(function (btn) {
        btn.innerHTML = btn.dataset.originalHtml;
        btn.classList.remove('is-loading');
    });
}

// Hangi adres için hangi yazı? Otel sayfası değilse null (gösterge açılmaz)
function loaderTextFor(url) {
    const path = url.pathname.toLowerCase();
    if (path.startsWith('/hotel/hoteldetail')) return 'Otel bilgileri yükleniyor…';
    if (path.startsWith('/hotel/hotellist') && url.search) return 'Oteller aranıyor…';
    return null;
}

// 1) Arama formları (ana sayfa + liste sayfasındaki "Aramayı Güncelle")
//    Tarayıcının kendi doğrulaması (required) geçmezse bu olay hiç tetiklenmez.
document.addEventListener('submit', function (e) {
    const form = e.target;
    const text = loaderTextFor(new URL(form.action, location.href));
    if (!text) return;

    const btn = e.submitter || form.querySelector('[type="submit"]');
    if (btn) {
        btn.dataset.originalHtml = btn.innerHTML;
        btn.classList.add('is-loading');   // tekrar tıklanamaz: çift istek gitmez
        btn.innerHTML = '<span class="spinner-border" aria-hidden="true"></span> Aranıyor…';
    }

    showLoader(text);
});

// 2) Linkler: Detayları Gör, sayfa numaraları, popüler şehir kartları, Tekrar dene
document.addEventListener('click', function (e) {
    const link = e.target.closest('a[href]');
    if (!link) return;

    // Yeni sekmede açma (Ctrl/orta tık) veya target="_blank": bu sayfa beklemiyor
    if (e.defaultPrevented || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
    if (link.target === '_blank') return;

    const url = new URL(link.href, location.href);
    if (url.origin !== location.origin) return;

    // Aynı sayfada #bölüm linki (galeri → #hotelPhotos, Haritada Göster → #location)
    if (url.pathname === location.pathname && url.search === location.search && url.hash) return;

    const text = loaderTextFor(url);
    if (text) showLoader(text);
});

// 3) Tarayıcının Geri butonu: sayfa önbellekten açılırsa gösterge açık kalmasın
window.addEventListener('pageshow', function (e) {
    if (e.persisted) hideLoader();
});

// ---------- Favori kalbi: sadece görsel, bir yere kaydedilmez ----------
document.addEventListener('click', function (e) {
    const btn = e.target.closest('.fav-btn');
    if (!btn) return;

    const active = btn.classList.toggle('is-active');
    btn.querySelector('i').className = active ? 'bi bi-heart-fill' : 'bi bi-heart';
    btn.setAttribute('aria-label', active ? 'Favorilerden çıkar' : 'Favorilere ekle');
});

// ---------- data-navigate kutuları (liste sayfasındaki "Sırala") ----------
// Seçilen seçeneğin değeri bir adres, oraya gidilir
document.querySelectorAll('select[data-navigate]').forEach(function (select) {
    select.addEventListener('change', function () {
        showLoader(loaderTextFor(new URL(select.value, location.href)) ?? 'Yükleniyor…');
        window.location.href = select.value;
    });
});
