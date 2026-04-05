using ObservatorioITM.Domain.Enums;

namespace ObservatorioITM.Domain.Entities;

public class User : AuditBase
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }  //Enums De usuario: Visitante, Semillerista, Profesor o Investigador, Admin
    public bool IsActive { get; set; } = true;
}