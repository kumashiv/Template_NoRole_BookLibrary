using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Data.ViewModels
{
    public class LoginVM
    {
        [Required, EmailAddress]
        public string EmailAddress { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
