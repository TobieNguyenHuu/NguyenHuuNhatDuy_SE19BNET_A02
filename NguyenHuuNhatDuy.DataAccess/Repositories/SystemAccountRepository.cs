using NguyenHuuNhatDuy.DataAccess.DAOs;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public class SystemAccountRepository : ISystemAccountRepository
{
    private readonly SystemAccountDAO _dao;

    public SystemAccountRepository(SystemAccountDAO dao)
    {
        _dao = dao;
    }

    public Task<SystemAccount?> GetByEmailAndPasswordAsync(string email, string password) => _dao.GetByEmailAndPasswordAsync(email, password);
    public Task<List<SystemAccount>> GetAllAsync() => _dao.GetAllAsync();
    public Task<SystemAccount?> GetByIdAsync(short id) => _dao.GetByIdAsync(id);
    public Task AddAsync(SystemAccount account) => _dao.AddAsync(account);
    public Task UpdateAsync(SystemAccount account) => _dao.UpdateAsync(account);
    public Task DeleteAsync(short id) => _dao.DeleteAsync(id);
    public Task<bool> EmailExistsAsync(string email, short? excludeId = null) => _dao.EmailExistsAsync(email, excludeId);
}
