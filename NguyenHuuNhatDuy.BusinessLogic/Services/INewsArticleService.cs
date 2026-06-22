using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public interface INewsArticleService
{
    Task<List<NewsArticle>> GetAllAsync();
    Task<List<NewsArticle>> GetActiveAsync();
    Task<NewsArticle?> GetByIdAsync(string id);
    Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId);
    Task<List<NewsArticle>> GetByCreatorAsync(short creatorId);
    Task<List<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<(bool Success, string Error)> AddAsync(NewsArticle article, List<int> tagIds);
    Task<(bool Success, string Error)> UpdateAsync(NewsArticle article, List<int> tagIds);
    Task DeleteAsync(string id);
}
