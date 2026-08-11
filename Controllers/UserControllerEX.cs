using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Forum.Data;
using System.ComponentModel.DataAnnotations;
using BCrypt.Net;
using Forum.Models;

namespace Forum.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly DataBaseContext _db;

    public UserController(DataBaseContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if(await _db.Users.AnyAsync(x => x.Email == request.Email))
        {
            ModelState.AddModelError("Email", "Пользователь с таким Email уже существует.");
            return Conflict(ModelState);
        }

        if(await _db.Users.AnyAsync(x => x.Username == request.Username))
        {
            ModelState.AddModelError("Username", "Пользователь с таким именем уже существует.");
            return Conflict(ModelState);
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        User user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash
        };

        _db.Users.Add(user);

        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUserById), new {id = user.Id}, new { user.Id, user.Username, user.Email });

    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(new { user.Id, user.Username, user.Email });
    }


}

public class CreateUserRequest
{
    [Required(ErrorMessage = "Имя пользователя обязательно.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Имя пользователя должно быть от 3 до 50 символов.")]
    public string Username { get; set; }

    [Required(ErrorMessage = "Email обязателен.")]
    [EmailAddress(ErrorMessage = "Некорректный формат Email.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Пароль обязателен.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен быть от 6 до 100 символов.")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Подтверждение пароля обязательно.")]
    [Compare("Password", ErrorMessage = "Пароли не совпадают.")]
    public string ConfirmPassword { get; set; }
}
