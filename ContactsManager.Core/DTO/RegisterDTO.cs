using System.ComponentModel.DataAnnotations;
using ContactsManager.Core.Helpers;

namespace ContactsManager.Core.DTO.PersonDTO;

public class RegisterDTO
{
    [Required(ErrorMessage = "Name is required")]
    public string PersonName { get; set; }
    
    [Required(ErrorMessage = "Email Address is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; }
    
    [Required(ErrorMessage = "Phone Number is required")]
    [ValidPhoneNumber(ErrorMessage = "Phone Number is invalid")]
    public string Phone { get; set; }
    
    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    
    [Required(ErrorMessage = "Password confirmation is required")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords must match")]
    public string ConfirmPassword { get; set; }
}