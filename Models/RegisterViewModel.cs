using System.ComponentModel.DataAnnotations;

public class RegisterViewModel
{
    [Required]
   
    public string Email { get; set; } = string.Empty;

    [Required]
   
    public string Password { get; set; } = string.Empty;

    [Required]
    
    [Compare("Password", ErrorMessage = "The password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}