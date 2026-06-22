using NguyenHuuNhatDuy.DataAccess.DAOs;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public class NewsArticleRepository : INewsArticleRepository
{
    private readonly NewsArticleDAO _dao;

    public NewsArticleRepository(NewsArticleDAO dao)
    {
        _dao = dao;
    }

    public Task<List<NewsArticle>> GetAllAsync() => _dao.GetAllAsync();
    public Task<List<NewsArticle>> GetActiveAsync() => _dao.GetActiveAsync();
    public Task<NewsArticle?> GetByIdAsync(string id) => _dao.GetByIdAsync(id);
    public Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId) => _dao.SearchAsync(keyword, categoryId);
    public Task<List<NewsArticle>> GetByCreatorAsync(short creatorId) => _dao.GetByCreatorAsync(creatorId);
    public Task<List<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end) => _dao.GetByDateRangeAsync(start, end);
    public Task AddAsync(NewsArticle article, List<int> tagIds) => _dao.AddAsync(article, tagIds);
    public Task UpdateAsync(NewsArticle article, List<int> tagIds) => _dao.UpdateAsync(article, tagIds);
    public Task DeleteAsync(string id) => _dao.DeleteAsync(id);
    public Task<bool> ExistsAsync(string id) => _dao.ExistsAsync(id);
}
