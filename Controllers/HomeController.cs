using APPDEV.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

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

    [HttpGet("Home/KyleAshley")]
    public IActionResult Member2()
    {
        KyleModel member = new KyleModel();

        member.FullName = "Kyle Ashley B. Madera";
        member.Age = 19;
        member.Birthday = "April 6, 2007";

        return View("Member 2", member);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}