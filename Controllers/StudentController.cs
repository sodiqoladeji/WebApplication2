using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            var student = new List<StudentDetailsViewModel>();
            student.Add(new StudentDetailsViewModel() 
            {
                Name = "Alice Smith",
                Email = "ASmith@example.com",
                EnrollmentDate = "2021-08-15"
            });

            student.Add(new StudentDetailsViewModel()
            {
                Name = "Jean Smith",
                Email = "JSmith@example.com",
                EnrollmentDate = "2021-09-15"

            });
            student.Add(new StudentDetailsViewModel()
            {
                Name = "John Cena",
                Email = "JCena@example.com",
                EnrollmentDate = "2021-09-17"

            });
            student.Add(new StudentDetailsViewModel()
            {
                Name = "Jean Smith",
                Email = "JSmith@example.com",
                EnrollmentDate = "2021-09-15"

            });
            student.Add(new StudentDetailsViewModel()
            {
                Name = "Tim West",
                Email = "TWest@example.com",
                EnrollmentDate = "2021-10-15"

            });
            student.Add(new StudentDetailsViewModel()
            {
                Name = "Jay Price",
                Email = "JPrice@example.com",
                EnrollmentDate = "2021-05-17"

            });
            student.Add(new StudentDetailsViewModel()
            {
                Name = "Amber Pressdee",
                Email = "AP@example.com",
                EnrollmentDate = "2021-11-01"

            });


            return View(student);
        }
            
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(StudentDetailsViewModel student)
        {
            return View(student);
        }

        public IActionResult Details()
        {
            var model = new StudentDetailsViewModel();
            {
                model.Name = "John Doe";
                model.Email = "Johndoe@example.com";
                model.EnrollmentDate = "2022-09-01";
            }
            
            return View(model);
        }
    }
}
