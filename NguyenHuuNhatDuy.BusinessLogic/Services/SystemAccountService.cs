using NguyenHuuNhatDuy.DataAccess.Models;
using NguyenHuuNhatDuy.DataAccess.Repositories;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public class SystemAccountService : ISystemAccountService
{
    private readonly ISystemAccountRepository _repo;

    public SystemAccountService(ISystemAccountRepository repo)
    {
        _repo = repo;
    }

    public Task<SystemAccount?> LoginAsync(string email, string password)
        => _repo.GetByEmailAndPasswordAsync(email, password);

    public Task<List<SystemAccount>> GetAllAsync() => _repo.GetAllAsync();

    public Task<SystemAccount?> GetByIdAsync(short id) => _repo.GetByIdAsync(id);

    public async Task<(bool Success, string Error)> AddAsync(SystemAccount account)
    {
        if (await _repo.EmailExistsAsync(account.AccountEmail!))
            return (false, "Email already exists.");
        await _repo.AddAsync(account);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(SystemAccount account)
    {
        if (await _repo.EmailExistsAsync(account.AccountEmail!, account.AccountId))
            return (false, "Email already used by another account.");
        await _repo.UpdateAsync(account);
        return (true, string.Empty);
    }

    public Task DeleteAsync(short id) => _repo.DeleteAsync(id);
}
