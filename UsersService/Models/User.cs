namespace UsersService.Models;

/// <summary>
/// Представляет пользователя системы.
/// </summary>
public class User
{
    /// <summary>
    /// Получает или задаёт идентификатор пользователя.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Получает или задаёт имя пользователя.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Получает или задаёт адрес электронной почты.
    /// </summary>
    public string Email { get; set; } = "";

    /// <summary>
    /// Получает или задаёт хеш пароля пользователя.
    /// </summary>
    public string PasswordHash { get; set; } = "";
}