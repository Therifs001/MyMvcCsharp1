using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication.Models;
using WebAppMVC.Models;

namespace WebApplication.Controllers;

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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    public IActionResult ProductDetail()
    {
        var product = new Product
        {
            Id = 1,
            Name = "Laptop Gaming",
            Price = 15000000.00m
        };
        return View(product);
    }

}
