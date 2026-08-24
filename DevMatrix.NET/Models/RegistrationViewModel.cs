using System.ComponentModel.DataAnnotations;

namespace DevMatrix.NET.Models
{
    public class RegistrationViewModel
    {
        [Required (ErrorMessage = "First name is required")] 
        public string FirstName { get; set; }
        [Required (ErrorMessage = "Last name is required")]
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Course { get; set; }

    }
}
