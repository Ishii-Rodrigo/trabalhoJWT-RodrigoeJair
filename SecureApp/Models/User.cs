using SecureApp.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SecureApp.Models;

public class User : ISoftDelete
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O login é obrigatório")]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória")]
    [RegularExpression(@"^(?=.*\d).{8,}$",
    ErrorMessage = "A senha deve possuir pelo menos 8 caracteres e 1 número.")]
    public string PasswordHash { get; set; } = string.Empty;

    // Controle de Brute Force
    public int FailedLoginAttempts { get; set; }
    public DateTime? LockoutEnd { get; set; }

    // Soft Delete
    public bool IsDeleted { get; set; }
}