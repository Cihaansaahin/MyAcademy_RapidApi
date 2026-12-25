<p align="center">
  <img src="docs/images/banner.png" alt="Lagoona - Booking.com API ile otel arama" width="100%">
</p>

# Lagoona – Otel Arama Uygulaması

Statik olarak verilen otel arama temasını, RapidAPI üzerindeki **Booking.com API**'si ile çalışan, dinamik bir otel arama motoruna dönüştüren **ASP.NET Core MVC (.NET 10)** projesi.

M&Y Yazılım Akademi .NET bootcamp'i kapsamındaki **"Vaka Çalışması: Booking API Entegrasyonu"** için geliştirildi.

## Ekran Görüntüleri

### Ana sayfa

Arama formu (şehir, tarihler, yetişkin/çocuk/oda sayısı, para birimi), perspektifli fotoğraf yığını ve popüler şehir kısayolları.

![Ana sayfa](docs/images/home.png)

| Popüler destinasyonlar | Neden Lagoona? |
|---|---|
| ![Popüler destinasyonlar](docs/images/home-destinations.jpg) | ![Neden Lagoona](docs/images/home-features.jpg) |

### Otel listesi

Milano araması: ① konum ve ② otel listesi endpoint'lerinden gelen 7.000'i aşkın sonuç, sayfa başına 20 otel. Kartta fotoğraf, isim, yıldız, puan, değerlendirme sayısı, fiyat ve vergi notu var.

![Otel listesi](docs/images/hotel-list.png)

| Fareyle üzerine gelince öne eğilen kart, indirimli fiyat |
|---|
| ![Kart etkileşimi](docs/images/list-hover.jpg) |

### Örnek otel detayı: UNA Hotels Galles Milano

Listeden **UNA Hotels Galles Milano** (4 yıldız, 8,4 · 5.718 değerlendirme) seçildiğinde açılan sayfa. ③ detay ve ④ açıklama endpoint'leri aynı anda çağrılır. Galeri, adres, özellikler, açıklama ve fiyat özeti API'den gelir.

![Otel detayı](docs/images/hotel-detail.png)

| Otel hakkında (④ açıklama) | Popüler özellikler (③ detay) |
|---|---|
| ![Otel hakkında](docs/images/detail-about.jpg) | ![Popüler özellikler](docs/images/detail-facilities.jpg) |
| **Konum** (adres ve merkeze uzaklık ③'ten, Google Haritalar linki) | **Uygun odalar** (tasarım gereği statik) |
| ![Konum](docs/images/detail-location.jpg) | ![Uygun odalar](docs/images/detail-rooms.jpg) |
| **Misafir değerlendirmeleri** (genel puan gerçek, çubuklar statik) | **Fotoğraf şeridi** (otelin tüm fotoğrafları) |
| ![Değerlendirmeler](docs/images/detail-reviews.jpg) | ![Fotoğraf şeridi](docs/images/detail-photos.jpg) |

Sağdaki **Konaklama Özeti** kartı sayfa kayarken sabit kalır: giriş-çıkış tarihi, gece, misafir sayısı ve ③'ten gelen fiyat dökümü (konaklama + vergi = toplam).

### Mobil görünüm

![Mobil görünüm](docs/images/mobile.png)

### Hata ve yükleniyor durumları

| Şehir bulunamadı | Yükleniyor göstergesi |
|---|---|
| ![Şehir bulunamadı](docs/images/error-city.jpg) | ![Yükleniyor](docs/images/loading.png) |

## Özellikler

- **Özgün arayüz:** hazır tema yerine kendi tasarımım olan *Editoryal 3D*: krem zemin, Fraunces + Inter yazı tipleri, buzlu cam header, perspektifli fotoğraf kartları, yüzen fiyat ve puan kartları, coverflow galeri. Telefon, tablet ve masaüstüne uyumlu; hareket azaltma ayarına saygılı
- **Arama formu:** şehir, giriş ve çıkış tarihi, yetişkin ve çocuk sayısı (çocuk yaşlarıyla), oda sayısı, para birimi (EUR, USD, TRY, GBP)
- **Otel listesi:** fotoğraf, isim, yıldız, puan, değerlendirme sayısı, fiyat, vergi notu ve indirim; sıralama (önerilen, fiyat, puan, yıldız, merkeze yakınlık) ve sayfalama (sayfa başına 20 otel)
- **Otel detayı:** adres, galeri, geniş açıklama, önemli bilgiler, popüler özellikler, şehir merkezine uzaklık, Google Haritalar linki ve konaklama fiyat özeti (konaklama + vergi = toplam)
- **Hata yönetimi:** şehir bulunamadı, sonuç yok, ağ hatası / zaman aşımı, aylık istek limiti doldu, otel bulunamadı, form doğrulama hataları
- **Yükleniyor göstergesi:** arama, sayfa değiştirme, sıralama ve detay geçişlerinde; çift tıklamayla ikinci istek gitmez
- **Güvenlik:** RapidAPI anahtarı koda ve `appsettings.json`'a yazılmaz, **User Secrets**'ta tutulur. Uygulama anahtar yoksa açılışta açıklayıcı bir hatayla durur.

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Uygulama | ASP.NET Core MVC, .NET 10, C# |
| Arayüz | Razor View, partial view, Bootstrap 5.3 (grid ve navbar), Bootstrap Icons, CSS 3D transform, vanilla JavaScript, Google Fonts (Fraunces, Inter) |
| API istemcisi | Typed `HttpClient` (`IHttpClientFactory`), `System.Text.Json` |
| Yapılandırma | Options pattern (`ValidateOnStart`), User Secrets |
| Veri kaynağı | [Booking.com API – booking-com18](https://rapidapi.com/ntd119/api/booking-com18) (RapidAPI) |

## Mimari

```mermaid
flowchart LR
    U["Tarayıcı"] -->|"GET /Hotel/HotelList<br/>GET /Hotel/HotelDetail/{id}"| C["HotelController"]
    C -->|"IBookingService"| S["BookingApiService<br/>(typed HttpClient)"]
    S -->|"x-rapidapi-key<br/>x-rapidapi-host"| R[("RapidAPI<br/>booking-com18")]
    R -->|"JSON"| S
    S -->|"DTO<br/>(Models/Booking)"| C
    C -->|"ViewModel<br/>(Models/ViewModels)"| V["Razor View<br/>+ partial'lar"]
    V -->|"HTML"| U
```

- **Controller** sadece `IBookingService` arayüzünü tanır; HTTP ayrıntıları serviste kalır.
- **DTO**'lar API'nin JSON yapısını karşılar. **ViewModel**'ler ekrana hazır metni üretir (fiyat biçimi, "Henüz puan yok", fotoğraf boyutu, HTML'den temizlenmiş açıklama vb.).
- API hataları servis içinde tek bir `BookingApiException` tipine çevrilir; controller kullanıcıya uygun mesajı seçer.

### Akış

```mermaid
sequenceDiagram
    actor K as Kullanıcı
    participant H as HotelController
    participant A as RapidAPI

    K->>H: Arama formu (şehir, tarihler, kişi, para birimi)
    H->>A: ① stays/auto-complete?query=Milano
    A-->>H: locationId
    H->>A: ② stays/search?locationId=...&checkinDate=...
    A-->>H: otel listesi + sayfa bilgisi
    H-->>K: Otel kartları

    K->>H: Detayları Gör (hotelId)
    par aynı anda
        H->>A: ③ stays/detail?hotelId=...
    and
        H->>A: ④ stays/get-description?hotelId=...
    end
    A-->>H: adres, özellikler, fotoğraflar, fiyat + açıklama
    H-->>K: Otel detay sayfası
```

## Kullanılan Endpoint'ler

| # | Endpoint | Ne için | Gönderilen parametreler |
|---|---|---|---|
| ① | `GET stays/auto-complete` | Şehir adından konum ID'si | `query` |
| ② | `GET stays/search` | Otel listesi | `locationId`, `checkinDate`, `checkoutDate`, `adults`, `children` (yaşlar), `rooms`, `currencyCode`, `sortBy`, `page`, `languageCode=tr` |
| ③ | `GET stays/detail` | Otel detayı: adres, özellikler, oda fotoğrafları, fiyat | `hotelId` + konaklama parametreleri |
| ④ | `GET stays/get-description` | Otelin geniş açıklaması ve önemli bilgileri | `hotelId`, `languageCode` |

**Case'e göre iki not:**

- Case, 1. adımda dönen ID için "genellikle `dest_id`" diyor. Kullanılan booking-com18 API'si arama için `dest_id` yerine auto-complete yanıtındaki `id` alanını (`locationId`) istiyor.
- Case 3 endpoint öngörüyor. booking-com18'de `stays/detail` yanıtındaki açıklama alanı (`hotel_text`) boş geldiği için, case'in istediği "geniş açıklama" 4. endpoint olan `stays/get-description` ile alınıyor. ③ ve ④ `Task.WhenAll` ile **aynı anda** çağrılır, kullanıcı iki isteği arka arkaya beklemez.

**İstek tasarrufu:** Sayfa değiştirirken ve sıralarken `locationId` adreste taşınır, ① tekrar çağrılmaz. Detay sayfasındaki puan ve yıldız (③'te yok) listeden adresle taşınır.

## Hata Durumları

| Durum | Kullanıcının gördüğü |
|---|---|
| Şehir bulunamadı | Ana sayfadaki formda: *"X için bir konum bulamadık…"* |
| Sonuç yok | *"Uygun konaklama bulunamadı"* kutusu ve **Yeni arama yap** |
| Ağ hatası, API hatası, 20 sn zaman aşımı | *"Sonuçlar getirilemedi"* kutusu ve **Tekrar dene** |
| Aylık istek limiti (HTTP 429) | *"Aylık arama limitine ulaşıldı…"* |
| Otel bulunamadı | Detayda *"Bu otelin bilgilerini bulamadık"* ve **Listeye dön** |
| Hatalı form (geçmiş tarih, çıkış ≤ giriş, 30 geceden uzun, eksik çocuk yaşı) | İlgili alanın altında Türkçe mesaj |
| Beklenmeyen hata | Türkçe hata sayfası |

## Proje Yapısı

```
RapidApi.Web/
├─ Controllers/
│  ├─ HomeController.cs          ana sayfa (arama formu)
│  └─ HotelController.cs         HotelList (① ②), HotelDetail (③ ④)
├─ Models/
│  ├─ Booking/                   API JSON karşılıkları (DTO)
│  └─ ViewModels/                view'lara giden, ekrana hazır modeller
├─ Options/RapidApiOptions.cs    RapidApi ayarları (BaseUrl, Host, ApiKey)
├─ Services/
│  ├─ IBookingService.cs         sözleşme
│  ├─ BookingApiService.cs       RapidAPI istekleri (typed HttpClient)
│  └─ BookingApiException.cs     API hatalarının tek tipi
├─ Views/
│  ├─ Home/Index.cshtml
│  ├─ Hotel/HotelList.cshtml, HotelDetail.cshtml
│  └─ Shared/_Layout, _HotelCard, _EmptyState, Error
└─ wwwroot/
   ├─ css/  site, home, hotel-list, hotel-detail
   └─ js/   site (yükleniyor göstergesi), home (sayaçlar), hotel-detail (fotoğraf şeridi)
```

## Kurulum ve Çalıştırma

### Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (veya `dotnet` CLI)
- Ücretsiz bir [RapidAPI](https://rapidapi.com) hesabı

### 1. Projeyi indir

```bash
git clone https://github.com/Cihaansaahin/MyAcademy_RapidApi.git
cd MyAcademy_RapidApi
```

### 2. RapidAPI anahtarını al

1. [booking-com18](https://rapidapi.com/ntd119/api/booking-com18) sayfasında **Subscribe to Test** → **Basic** (ücretsiz, ayda 530 istek) planına abone ol.
2. Endpoint sayfasındaki **Code Snippets** bölümünde `x-rapidapi-key` değerini kopyala.

### 3. Anahtarı User Secrets'a ekle

> Anahtar **asla** `appsettings.json`'a yazılmaz. User Secrets bilgisayarındaki kullanıcı klasöründe durur, Git'e girmez.

**Visual Studio:** `RapidApi.Web` projesine sağ tık → **Manage User Secrets** → açılan `secrets.json` dosyasına:

```json
{
  "RapidApi": {
    "ApiKey": "BURAYA_RAPIDAPI_ANAHTARINIZ"
  }
}
```

**veya CLI** (`RapidApi.Web` klasöründe):

```bash
dotnet user-secrets set "RapidApi:ApiKey" "BURAYA_RAPIDAPI_ANAHTARINIZ"
```

`BaseUrl` ve `Host` zaten `appsettings.json`'da; başka ayar gerekmez.

### 4. Çalıştır

**Visual Studio:** `Ctrl+F5`

**CLI:**

```bash
cd RapidApi.Web
dotnet run
```

Tarayıcıda `https://localhost:7075` açılır. Bir şehir (ör. *Milano*) yazıp **Otelleri Ara**'ya basın.

> Anahtar eklenmemişse uygulama açılışta *"RapidApi:ApiKey bulunamadı. Projeye sağ tık → Manage User Secrets ile ekleyin."* hatasıyla durur.

## Notlar

- **Statik bölümler:** Detay sayfasındaki *Uygun Odalar* kartları, *Misafir Değerlendirmeleri*'ndeki puan çubukları ve yorumlar, açıklama etiketleri ve konumdaki yakın yerler listesi tasarım gereği statiktir; kullanılan endpoint'lerde bu veriler yoktur. Değerlendirme bölümündeki genel puan ve değerlendirme sayısı gerçektir.
- **Dil:** İstekler `languageCode=tr` ile gönderilir. Otel Türkçe açıklama girmediyse API açıklamayı İngilizce döndürür ve olduğu gibi gösterilir.
- **İstek limiti:** Basic planda ayda 530 istek vardır. Bir arama 2 istek (① + ②), sayfa değiştirme veya sıralama 1 istek, bir detay sayfası 2 istek (③ + ④) harcar.
