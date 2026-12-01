using System.ComponentModel.DataAnnotations;
using ServiceContracts.DTO.Enums;

namespace ServiceContracts.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Name can't be blank")]
        public string? PersonName { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Email can't be blank")]
        public string? Email { get; set; }

        [RegularExpression("^[0-9]*$", ErrorMessage = "Phone number should contain numbers only")]
        [Required(ErrorMessage = "Phone can't be blank")]
        [DataType(DataType.PhoneNumber)]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Password can't be blank")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Confirm Password can't be blank")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and confirm password do no match")]
        public string? ConfirmPassword { get; set; }

        public UserTypeOptions UserType { get; set; } = UserTypeOptions.User;
    }
}