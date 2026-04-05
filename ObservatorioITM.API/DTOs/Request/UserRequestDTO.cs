using ObservatorioITM.Domain.Enums;

namespace ObservatorioITM.API.DTOs.Request;

public class UserRequestDTO
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}