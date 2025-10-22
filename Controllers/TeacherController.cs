using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class TeacherController : Controller
    {
        public IActionResult Index()
        {
            var Teachers = new List<TeacherDetailsViewModel>();

            Teachers.Add(new TeacherDetailsViewModel
            {
                Name = "Ben Hurrel",
                Email = "BHurrel@example.com",
                HireDate = "2022-02-16"

            });

            Teachers.Add(new TeacherDetailsViewModel
            {
                Name = "Ben Wilson",
                Email = "BWilson@example.com",
                HireDate = "2022-04-12"

            });

            Teachers.Add(new TeacherDetailsViewModel
            {
                Name = "Mark Benson",
                Email = "MBenson@example.com",
                HireDate = "2022-05-11"

            });

            Teachers.Add(new TeacherDetailsViewModel
            {
                Name = "Tim Westwood",
                Email = "TWestwood@example.com",
                HireDate = "2022-06-10"

            });
            Teachers.Add(new TeacherDetailsViewModel
            {
                Name = "Jean West",
                Email = "JWest@example.com",
                HireDate = "2022-07-09"

            });
            Teachers.Add(new TeacherDetailsViewModel
            {
                Name = "North West",
                Email = "NWest@example.com",
                HireDate = "2021-07-10"

            });


            return View(Teachers);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(TeacherDetailsViewModel Teachers)
        {
            return View();
        }
        public IActionResult Details()
        {

            return View();
        }
    }
}
