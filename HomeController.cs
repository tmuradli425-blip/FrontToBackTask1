using Front_To_Back_Intro_Task1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Front_To_Back_Intro_Task1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new List<Product>
    {
        new Product { Id = 1, Name = "Bacardi", Price = 49, Image = "prod-1.jpg" },
        new Product { Id = 2, Name = "Vodka", Price = 39, Image = "prod-2.jpg" },
        new Product { Name = "Jim Beam", Price = 69, Image = "prod-3.jpg" },
        new Product { Name = "Red Wine", Price = 85, Image = "prod-4.jpg" }
    };
            return View(products);
        }
    }
}
