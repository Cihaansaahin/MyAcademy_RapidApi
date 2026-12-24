// Lagoona - Ana sayfa arayüz davranışları (veri çekme yok)
// 1) Yetişkin / çocuk / oda sayaçları
// 2) Çocuk sayısı kadar yaş kutusu (name="ChildrenAges")
// 3) Giriş tarihi değişince çıkış tarihi en az 1 gün sonrası olsun
(function () {
    const MAX_AGE = 17;
    const DEFAULT_AGE = 2; // tasarımdaki varsayılan "2 yaş"

    const agesWrapper = document.getElementById('childAgesWrapper');
    const agesList = document.getElementById('childAges');

    // Tek bir yaş kutusu: <select name="ChildrenAges"> 0-17
    function createAgeSelect(index, selectedAge) {
        const select = document.createElement('select');
        select.name = 'ChildrenAges';
        select.className = 'form-select age-select';
        select.setAttribute('aria-label', (index + 1) + '. çocuğun yaşı');

        for (let age = 0; age <= MAX_AGE; age++) {
            select.add(new Option(age + ' yaş', age, false, age === selectedAge));
        }
        return select;
    }

    // Kutu sayısını çocuk sayısına eşitle (seçilmiş yaşlar korunur)
    function syncChildAges(count) {
        const selects = agesList.querySelectorAll('select');

        for (let i = selects.length; i < count; i++) {
            agesList.appendChild(createAgeSelect(i, DEFAULT_AGE));
        }
        for (let i = selects.length - 1; i >= count; i--) {
            selects[i].remove();
        }

        agesWrapper.classList.toggle('d-none', count === 0);
    }

    // Sayaç butonları
    document.querySelectorAll('.counter').forEach(function (counter) {
        const input = counter.querySelector('.counter-value');
        const min = parseInt(counter.dataset.min, 10);
        const max = parseInt(counter.dataset.max, 10);

        counter.addEventListener('click', function (e) {
            const btn = e.target.closest('.counter-btn');
            if (!btn) return;

            let value = parseInt(input.value, 10) || 0;
            value = btn.dataset.action === 'plus' ? Math.min(value + 1, max) : Math.max(value - 1, min);
            input.value = value;

            if (counter.id === 'childCounter') {
                syncChildAges(value);
            }
        });
    });

    // Tarihler: çıkış en az giriş + 1 gün
    const checkIn = document.getElementById('CheckIn');
    const checkOut = document.getElementById('CheckOut');

    if (checkIn && checkOut) {
        checkIn.addEventListener('change', function () {
            if (!checkIn.value) return;

            const next = new Date(checkIn.value);       // "2027-01-15" → UTC gece yarısı
            next.setUTCDate(next.getUTCDate() + 1);
            const minCheckOut = next.toISOString().slice(0, 10);

            checkOut.min = minCheckOut;
            if (!checkOut.value || checkOut.value < minCheckOut) {
                checkOut.value = minCheckOut;
            }
        });
    }
})();
