using ObservatorioITM.Domain.Entities;
using System.Threading.Tasks;

namespace ObservatorioITM.Domain.Interfaces.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByEmailAndPasswordAsync(string email, string passwordHash);
}