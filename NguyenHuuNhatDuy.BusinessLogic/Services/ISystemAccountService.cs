using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public interface ISystemAccountService
{
    Task<SystemAccount?> LoginAsync(string email, string password);
    Task<List<SystemAccount>> GetAllAsync();
    Task<SystemAccount?> GetByIdAsync(short id);
    Task<(bool Success, string Error)> AddAsync(SystemAccount account);
    Task<(bool Success, string Error)> UpdateAsync(SystemAccount account);
    Task DeleteAsync(short id);
}
