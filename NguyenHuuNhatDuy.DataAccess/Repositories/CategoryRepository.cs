using NguyenHuuNhatDuy.DataAccess.DAOs;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly CategoryDAO _dao;

    public CategoryRepository(CategoryDAO dao)
    {
        _dao = dao;
    }

    public Task<List<Category>> GetAllAsync() => _dao.GetAllAsync();
    public Task<Category?> GetByIdAsync(short id) => _dao.GetByIdAsync(id);
    public Task AddAsync(Category category) => _dao.AddAsync(category);
    public Task UpdateAsync(Category category) => _dao.UpdateAsync(category);
    public Task DeleteAsync(short id) => _dao.DeleteAsync(id);
    public Task<bool> HasNewsArticlesAsync(short categoryId) => _dao.HasNewsArticlesAsync(categoryId);
}
