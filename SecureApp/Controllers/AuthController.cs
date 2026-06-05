using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SecureApp.Data;
using SecureApp.Models;
using System.Security.Claims;
using BCrypt.Net;

namespace SecureApp.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = _context.Users
            .SingleOrDefault(u => u.Username == username);

        if (user == null)
        {
            ModelState.AddModelError("", "Usuário ou senha inválidos.");
            return View();
        }

        // Verifica se a conta está bloqueada
        if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
        {
            ModelState.AddModelError("",
                $"Conta bloqueada até {user.LockoutEnd.Value.ToLocalTime()}");
            return View();
        }

        // Validação da senha utilizando o BCrypt para comparar o texto limpo com o Hash
        if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            // Login bem-sucedido
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            _context.SaveChanges();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "User");
        }

        // Senha incorreta
        user.FailedLoginAttempts++;

        if (user.FailedLoginAttempts >= 5)
        {
            user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);

            ModelState.AddModelError("",
                "Conta bloqueada por 15 minutos devido a múltiplas tentativas.");
        }
        else
        {
            ModelState.AddModelError("",
                $"Usuário ou senha inválidos. Tentativa {user.FailedLoginAttempts}/5.");
        }

        _context.SaveChanges();

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    // Tela simples de registro para criar o primeiro usuário
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(User user)
    {
        if (ModelState.IsValid)
        {
            // Gera o hash seguro da senha antes de persistir no banco de dados
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
        return View(user);
    }
}   