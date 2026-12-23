using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UsersService.Models;

namespace UsersService.Controllers;

/// <summary>
/// Содержит данные для регистрации пользователя.
/// </summary>
/// <param name="Name">Имя пользователя.</param>
/// <param name="Email">Адрес электронной почты.</param>
/// <param name="Password">Пароль пользователя.</param>
public record RegisterRequest(string Name, string Email, string Password);

/// <summary>
/// Содержит данные для входа пользователя.
/// </summary>
/// <param name="Email">Адрес электронной почты.</param>
/// <param name="Password">Пароль пользователя.</param>
public record LoginRequest(string Email, string Password);

/// <summary>
/// Содержит данные для изменения профиля пользователя.
/// </summary>
/// <param name="Name">Новое имя пользователя.</param>
/// <param name="Email">Новый адрес электронной почты.</param>
public record UpdateProfileRequest(string Name, string Email);

/// <summary>
/// Обрабатывает запросы, связанные с пользователями.
/// </summary>
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private static readonly List<User> Users = [];
    private static readonly PasswordHasher<User> Hasher = new();

    /// <summary>
    /// Возвращает данные пользователя по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <returns>Данные пользователя или ответ 404, если пользователь не найден.</returns>
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();

        return Ok(new { user.Id, user.Name, user.Email });
    }

    /// <summary>
    /// Регистрирует нового пользователя.
    /// </summary>
    /// <param name="request">Данные для регистрации.</param>
    /// <returns>Созданный пользователь или ответ 409, если email уже занят.</returns>
    /// <example>
    /// POST /api/users/register
    /// { "name": "Alex", "email": "alex@example.com", "password": "Password123" }
    /// </example>
    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        if (Users.Any(u => u.Email == request.Email))
            return Conflict(new { message = "Пользователь уже существует" });

        var user = new User
        {
            Id = Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1,
            Name = request.Name,
            Email = request.Email
        };

        user.PasswordHash = Hasher.HashPassword(user, request.Password);
        Users.Add(user);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            new { user.Id, user.Name, user.Email });
    }

    /// <summary>
    /// Проверяет учётные данные пользователя.
    /// </summary>
    /// <param name="request">Email и пароль пользователя.</param>
    /// <returns>Данные пользователя при успешном входе или ответ 401 при ошибке.</returns>
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = Users.FirstOrDefault(u => u.Email == request.Email);
        if (user is null) return Unauthorized();

        var result = Hasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized();

        return Ok(new { user.Id, user.Name, user.Email, message = "Вход выполнен" });
    }

    /// <summary>
    /// Изменяет имя и email пользователя.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="request">Новые данные профиля.</param>
    /// <returns>Обновлённые данные или ошибку, если пользователь не найден или данные некорректны.</returns>
    [HttpPut("{id:int}")]
    public IActionResult UpdateProfile(int id, UpdateProfileRequest request)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();

        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Имя и email обязательны" });

        if (Users.Any(u => u.Id != id && u.Email == request.Email))
            return Conflict(new { message = "Этот email уже используется" });

        user.Name = request.Name;
        user.Email = request.Email;

        return Ok(new { user.Id, user.Name, user.Email });
    }
}