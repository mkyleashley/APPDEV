using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using APPDEV.Models;

namespace APPDEV.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Member1()
    {
        var model = new MemberModel1.RyzaModel
        {
            FullName = "Ryza Claire J. Coniendo",
            Age = 19,
            Birthday = "October 28, 2006"
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
