using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public interface INewsArticleRepository
{
    Task<List<NewsArticle>> GetAllAsync();
    Task<List<NewsArticle>> GetActiveAsync();
    Task<NewsArticle?> GetByIdAsync(string id);
    Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId);
    Task<List<NewsArticle>> GetByCreatorAsync(short creatorId);
    Task<List<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task AddAsync(NewsArticle article, List<int> tagIds);
    Task UpdateAsync(NewsArticle article, List<int> tagIds);
    Task DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}
