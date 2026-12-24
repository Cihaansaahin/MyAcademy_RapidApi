using System.Net;

namespace RapidApi.Web.Services;

// Booking API'ye ulaşılamadığında ya da API hata döndürdüğünde servisin fırlattığı hata.
// Controller bunu yakalayıp kullanıcıya anlaşılır bir mesaj gösterir.
public class BookingApiException(
    string message,
    HttpStatusCode? statusCode = null,
    Exception? innerException = null)
    : Exception(message, innerException)
{
    // API'nin döndürdüğü HTTP durum kodu (ağ hatasında null)
    public HttpStatusCode? StatusCode { get; } = statusCode;

    // 429 Too Many Requests: aylık istek limiti (530) doldu
    public bool IsRateLimited => StatusCode == HttpStatusCode.TooManyRequests;
}