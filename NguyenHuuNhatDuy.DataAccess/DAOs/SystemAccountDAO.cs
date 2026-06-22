using Microsoft.EntityFrameworkCore;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.DAOs;

public class SystemAccountDAO
{
    private readonly FUNewsManagementContext _context;

    public SystemAccountDAO(FUNewsManagementContext context)
    {
        _context = context;
    }

    public async Task<SystemAccount?> GetByEmailAndPasswordAsync(string email, string password)
        => await _context.SystemAccounts
            .FirstOrDefaultAsync(a => a.AccountEmail == email && a.AccountPassword == password);

    public async Task<List<SystemAccount>> GetAllAsync()
        => await _context.SystemAccounts.OrderBy(a => a.AccountName).ToListAsync();

    public async Task<SystemAccount?> GetByIdAsync(short id)
        => await _context.SystemAccounts.FindAsync(id);

    public async Task AddAsync(SystemAccount account)
    {
        _context.SystemAccounts.Add(account);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(SystemAccount account)
    {
        _context.SystemAccounts.Update(account);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(short id)
    {
        var account = await _context.SystemAccounts.FindAsync(id);
        if (account != null)
        {
            _context.SystemAccounts.Remove(account);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> EmailExistsAsync(string email, short? excludeId = null)
        => await _context.SystemAccounts
            .AnyAsync(a => a.AccountEmail == email && a.AccountId != excludeId);
}
