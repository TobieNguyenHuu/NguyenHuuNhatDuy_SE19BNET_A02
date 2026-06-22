using NguyenHuuNhatDuy.DataAccess.Models;
using NguyenHuuNhatDuy.DataAccess.Repositories;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Category>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Category?> GetByIdAsync(short id) => _repo.GetByIdAsync(id);
    public Task AddAsync(Category category) => _repo.AddAsync(category);
    public Task UpdateAsync(Category category) => _repo.UpdateAsync(category);

    public async Task<(bool Success, string Error)> DeleteAsync(short id)
    {
        // Business rule: cannot delete category that has news articles
        if (await _repo.HasNewsArticlesAsync(id))
            return (false, "Cannot delete this category because it has associated news articles.");

        await _repo.DeleteAsync(id);
        return (true, string.Empty);
    }
}
