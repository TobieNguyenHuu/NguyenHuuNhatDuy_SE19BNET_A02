using NguyenHuuNhatDuy.DataAccess.Models;
using NguyenHuuNhatDuy.DataAccess.Repositories;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public class NewsArticleService : INewsArticleService
{
    private readonly INewsArticleRepository _repo;

    public NewsArticleService(INewsArticleRepository repo)
    {
        _repo = repo;
    }

    public Task<List<NewsArticle>> GetAllAsync() => _repo.GetAllAsync();
    public Task<List<NewsArticle>> GetActiveAsync() => _repo.GetActiveAsync();
    public Task<NewsArticle?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);
    public Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId) => _repo.SearchAsync(keyword, categoryId);
    public Task<List<NewsArticle>> GetByCreatorAsync(short creatorId) => _repo.GetByCreatorAsync(creatorId);
    public Task<List<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end) => _repo.GetByDateRangeAsync(start, end);

    public async Task<(bool Success, string Error)> AddAsync(NewsArticle article, List<int> tagIds)
    {
        if (await _repo.ExistsAsync(article.NewsArticleId))
            return (false, $"News Article ID '{article.NewsArticleId}' already exists.");
        await _repo.AddAsync(article, tagIds);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(NewsArticle article, List<int> tagIds)
    {
        await _repo.UpdateAsync(article, tagIds);
        return (true, string.Empty);
    }

    public Task DeleteAsync(string id) => _repo.DeleteAsync(id);
}
