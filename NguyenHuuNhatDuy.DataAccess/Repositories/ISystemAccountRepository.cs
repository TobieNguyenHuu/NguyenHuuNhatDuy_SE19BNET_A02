using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public interface ISystemAccountRepository
{
    Task<SystemAccount?> GetByEmailAndPasswordAsync(string email, string password);
    Task<List<SystemAccount>> GetAllAsync();
    Task<SystemAccount?> GetByIdAsync(short id);
    Task AddAsync(SystemAccount account);
    Task UpdateAsync(SystemAccount account);
    Task DeleteAsync(short id);
    Task<bool> EmailExistsAsync(string email, short? excludeId = null);
}
