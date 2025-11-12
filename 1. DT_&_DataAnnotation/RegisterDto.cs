using System.ComponentModel.DataAnnotations;

public class RegisterDto
{
    [Required(ErrorMessage = "Email є обов'язковим.")]
    [EmailAddress(ErrorMessage = "Email має бути валідним.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Пароль є обов'язковим.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль повинен містити від 8 до 100 символів.")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Підтвердження паролю є обов'язковим.")]
    [Compare("Password", ErrorMessage = "Паролі не співпадають.")]
    public string ConfirmPassword { get; set; }

    [StringLength(50, ErrorMessage = "DisplayName може містити до 50 символів.")]
    public string DisplayName { get; set; }

    [Range(16, 120, ErrorMessage = "Вік має бути у межах 16–120 років.")]
    public int? Age { get; set; }
}
