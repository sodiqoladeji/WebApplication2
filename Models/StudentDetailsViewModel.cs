using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class StudentDetailsViewModel
    {
        [Required(ErrorMessage = "The Name field is Required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]

        public string Email { get; set; }

        [Required(ErrorMessage = "The Enrollment field is Required")]
        [DataType(DataType.Date)]
        
        public string EnrollmentDate { get; set; }
    }
}
