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
                Name = "Mansi Valand",
                Role = "Python Developer",

                About = "I am passionate about developing modern web applications using Python.",

                Email = "yourmail@gmail.com",

                Phone = "+91 9999999999",

                Skills = "HTML, CSS, Bootstrap, Python, Java, PHP",
                Experience = "I have a worked as python developer and also worked as a vising faculty in GP Kheda"
            };

            return View(profile);
        }
    }
}