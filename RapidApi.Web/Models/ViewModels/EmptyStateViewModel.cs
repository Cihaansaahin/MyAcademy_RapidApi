namespace RapidApi.Web.Models.ViewModels;


public record EmptyStateViewModel(
    string Icon,                 // Bootstrap Icons adı: "bi-search", "bi-wifi-off"
    string Title,
    string Message,
    bool IsError = false,        // true → kırmızı ikon, role="alert"
    string? ButtonText = null,
    string? ButtonUrl = null);