using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Data.ViewModels
{
    public class RegisterVM
    {        
        public string FirstName { get; set; }
 
        public string LastName { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required, EmailAddress]
        public string EmailAddress { get; set; }

        [Required] 
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }
}
