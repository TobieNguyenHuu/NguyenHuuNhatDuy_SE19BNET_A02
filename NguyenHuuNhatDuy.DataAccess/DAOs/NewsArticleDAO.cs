using Microsoft.EntityFrameworkCore;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.DAOs;

public class NewsArticleDAO
{
    private readonly FUNewsManagementContext _context;

    public NewsArticleDAO(FUNewsManagementContext context)
    {
        _context = context;
    }

    public async Task<List<NewsArticle>> GetAllAsync()
        => await _context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Include(n => n.Tags)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();

    public async Task<List<NewsArticle>> GetActiveAsync()
        => await _context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.Tags)
            .Where(n => n.NewsStatus == true)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();

    public async Task<NewsArticle?> GetByIdAsync(string id)
        => await _context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Include(n => n.Tags)
            .FirstOrDefaultAsync(n => n.NewsArticleId == id);

    public async Task<List<NewsArticle>> SearchAsync(string? keyword, short? categoryId)
    {
        var query = _context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Include(n => n.Tags)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(n => n.NewsTitle!.Contains(keyword) || n.Headline.Contains(keyword));

        if (categoryId.HasValue)
            query = query.Where(n => n.CategoryId == categoryId);

        return await query.OrderByDescending(n => n.CreatedDate).ToListAsync();
    }

    public async Task<List<NewsArticle>> GetByCreatorAsync(short creatorId)
        => await _context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.Tags)
            .Where(n => n.CreatedById == creatorId)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();

    public async Task<List<NewsArticle>> GetByDateRangeAsync(DateTime start, DateTime end)
        => await _context.NewsArticles
            .Include(n => n.Category)
            .Include(n => n.CreatedBy)
            .Where(n => n.CreatedDate >= start && n.CreatedDate <= end)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();

    public async Task AddAsync(NewsArticle article, List<int> tagIds)
    {
        var tags = await _context.Tags.Where(t => tagIds.Contains(t.TagId)).ToListAsync();
        article.Tags = tags;
        _context.NewsArticles.Add(article);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(NewsArticle article, List<int> tagIds)
    {
        var existing = await _context.NewsArticles
            .Include(n => n.Tags)
            .FirstOrDefaultAsync(n => n.NewsArticleId == article.NewsArticleId);

        if (existing == null) return;

        existing.NewsTitle = article.NewsTitle;
        existing.Headline = article.Headline;
        existing.NewsContent = article.NewsContent;
        existing.NewsSource = article.NewsSource;
        existing.CategoryId = article.CategoryId;
        existing.NewsStatus = article.NewsStatus;
        existing.UpdatedById = article.UpdatedById;
        existing.ModifiedDate = article.ModifiedDate;

        var tags = await _context.Tags.Where(t => tagIds.Contains(t.TagId)).ToListAsync();
        existing.Tags.Clear();
        foreach (var tag in tags) existing.Tags.Add(tag);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        var article = await _context.NewsArticles
            .Include(n => n.Tags)
            .FirstOrDefaultAsync(n => n.NewsArticleId == id);

        if (article != null)
        {
            article.Tags.Clear();
            _context.NewsArticles.Remove(article);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(string id)
        => await _context.NewsArticles.AnyAsync(n => n.NewsArticleId == id);
}
