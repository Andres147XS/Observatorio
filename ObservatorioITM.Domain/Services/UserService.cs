using Microsoft.Extensions.Logging;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Enums;
using ObservatorioITM.Domain.Interfaces.Repositories;
using ObservatorioITM.Domain.Interfaces.Services;
using System.Security.Cryptography;
using System.Text;

namespace ObservatorioITM.Domain.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        _logger.LogInformation("Obteniendo Todos Los Usuarios");
        return await _userRepository.GetAllAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        _logger.LogInformation("Obteniendo Usuario Con ID: {UserId}", id);
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        _logger.LogInformation("Obteniendo Usuario Por Correo: {Email}", email);
        return await _userRepository.GetByEmailAsync(email);
    }

    public async Task<User> CreateUserAsync(User user, string password)
    {
        // Validar que el email no exista
        var existingUser = await _userRepository.GetByEmailAsync(user.Email);
        if (existingUser != null)
            throw new InvalidOperationException($"Ya Existe Un Usuario Con El Email {user.Email}");

        // Hashear la contraseña
        user.PasswordHash = HashPassword(password);
        user.IsActive = true;

        _logger.LogInformation("Creando Usuario: {Email}", user.Email);
        return await _userRepository.CreateAsync(user);
    }

    public async Task UpdateUserAsync(int id, User updatedUser)
    {
        var existingUser = await _userRepository.GetByIdAsync(id);
        if (existingUser == null)
            throw new KeyNotFoundException($"Usuario Con ID {id} No Encontrado");

        existingUser.FullName = updatedUser.FullName;
        existingUser.Email = updatedUser.Email;
        existingUser.Role = updatedUser.Role;
        existingUser.IsActive = updatedUser.IsActive;

        _logger.LogInformation("Actualizando Usuario Con ID: {UserId}", id);
        await _userRepository.UpdateAsync(existingUser);
    }

    public async Task DeleteUserAsync(int id)
    {
        var exists = await _userRepository.ExistsAsync(id);
        if (!exists)
            throw new KeyNotFoundException($"Usuario Con ID {id} No Encontrado");

        _logger.LogInformation("Eliminando Usuario Con ID: {UserId}", id);
        await _userRepository.DeleteAsync(id);
    }

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        var passwordHash = HashPassword(password);
        var user = await _userRepository.GetByEmailAndPasswordAsync(email, passwordHash);

        if (user != null)
        {
            _logger.LogInformation("Usuario Autenticado: {Email}", email);
        }
        else
        {
            _logger.LogWarning("Intento De Autenticación Fallido Para: {Email}", email);
        }

        return user;
    }

    public async Task ChangeUserRoleAsync(int userId, UserRole newRole)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException($"Usuario Con ID {userId} No Encontrado");

        user.Role = newRole;
        await _userRepository.UpdateAsync(user);

        _logger.LogInformation("Rol Del Usuario {UserId} Cambiado A {NewRole}", userId, newRole);
    }

    // Método privado para hashear contraseñas
    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }
}