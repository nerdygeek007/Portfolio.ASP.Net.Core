using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            Profile profile = new Profile()
            {
                Name = "DEPSTAR",
                Role = "ASP.NET MVC Developer",

                About = "I am passionate about developing modern web applications using ASP.NET MVC and C#.",

                Email = "yourmail@gmail.com",

                Phone = "+91 9999999999",

                Skills = "HTML, CSS, Bootstrap, C#, ASP.NET MVC",

                GitHub = "https://github.com/nerdygeek007/"
            };

            return View(profile);
        }
    }
}