using Microsoft.EntityFrameworkCore;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.DAOs;

public class CategoryDAO
{
    private readonly FUNewsManagementContext _context;

    public CategoryDAO(FUNewsManagementContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllAsync()
        => await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();

    public async Task<Category?> GetByIdAsync(short id)
        => await _context.Categories.Include(c => c.InverseParentCategory).FirstOrDefaultAsync(c => c.CategoryId == id);

    public async Task AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(short id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> HasNewsArticlesAsync(short categoryId)
        => await _context.NewsArticles.AnyAsync(n => n.CategoryId == categoryId);
}
