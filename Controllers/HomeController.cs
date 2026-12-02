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

    public IActionResult Member3()
    {
        MemberModel3.SamanthaModel member = new MemberModel3.SamanthaModel();

        member.FullName = "Samantha Nicole D. Angeles";
        member.Age = 19;
        member.Birthday = "September 09, 2007";

        return View(member);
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
<<<<<<< HEAD
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
=======
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    } 


}
>>>>>>> 2172f62595a67bca1441413f93859cd87235c3c2
