using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class TeacherDetailsViewModel
    {
        [Required (ErrorMessage="This Field is Required") ]
        public string Name { get; set; }

        [Required(ErrorMessage = "This Field is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "This Field is Required")]
        [DataType(DataType.Date)]
        public string HireDate { get; set; }
    }
}
