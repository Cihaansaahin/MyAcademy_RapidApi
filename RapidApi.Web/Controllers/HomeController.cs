using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RapidApi.Web.Models;
using RapidApi.Web.Models.ViewModels;

namespace RapidApi.Web.Controllers;

public class HomeController : Controller
{

    public IActionResult Index() => View(new SearchViewModel());


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}