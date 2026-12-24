using Microsoft.Extensions.Options;
using RapidApi.Web.Options;
using RapidApi.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 1) appsettings.json + User Secrets → RapidApiOptions
//    Key yoksa uygulama açılırken anlaşılır bir hata verir.
builder.Services
    .AddOptions<RapidApiOptions>()
    .Bind(builder.Configuration.GetSection(RapidApiOptions.SectionName))
    .Validate(o => !string.IsNullOrWhiteSpace(o.ApiKey),
        "RapidApi:ApiKey bulunamadı. Projeye sağ tık → Manage User Secrets ile ekleyin.")
    .Validate(o => Uri.IsWellFormedUriString(o.BaseUrl, UriKind.Absolute),
        "RapidApi:BaseUrl geçerli bir adres değil (appsettings.json).")
    .ValidateOnStart();

// 2) + 3) IBookingService istenince BookingApiService ver;
//         ona adresi ve RapidAPI başlıkları hazır bir HttpClient ile
builder.Services.AddHttpClient<IBookingService, BookingApiService>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<RapidApiOptions>>().Value;

    client.BaseAddress = new Uri(options.BaseUrl);
    client.DefaultRequestHeaders.Add("x-rapidapi-key", options.ApiKey);
    client.DefaultRequestHeaders.Add("x-rapidapi-host", options.Host);
    client.Timeout = TimeSpan.FromSeconds(20);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();