using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(short id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task<(bool Success, string Error)> DeleteAsync(short id);
}
