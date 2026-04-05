using Microsoft.EntityFrameworkCore;
using ObservatorioITM.DataAccess.Context;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces.Repositories;

namespace ObservatorioITM.DataAccess.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ObservatoryDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public async Task<User?> GetByEmailAndPasswordAsync(string email, string passwordHash)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower()
                                   && u.PasswordHash == passwordHash);
    }
}