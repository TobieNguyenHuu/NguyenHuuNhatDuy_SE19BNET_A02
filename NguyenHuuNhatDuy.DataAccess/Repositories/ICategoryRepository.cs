using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(short id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(short id);
    Task<bool> HasNewsArticlesAsync(short categoryId);
}
