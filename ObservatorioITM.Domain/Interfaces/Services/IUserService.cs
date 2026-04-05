using ObservatorioITM.Domain.Entities;

namespace ObservatorioITM.Domain.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<User> CreateUserAsync(User user, string password);
    Task UpdateUserAsync(int id, User updatedUser);
    Task DeleteUserAsync(int id);
    Task<User?> AuthenticateAsync(string email, string password);
    Task ChangeUserRoleAsync(int userId, Enums.UserRole newRole);
}