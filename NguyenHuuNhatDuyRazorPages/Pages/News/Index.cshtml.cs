using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using NguyenHuuNhatDuy.BusinessLogic.Services;
using NguyenHuuNhatDuy.DataAccess.Models;
using NguyenHuuNhatDuyRazorPages.Hubs;
using CategoryModel = NguyenHuuNhatDuy.DataAccess.Models.Category;

namespace NguyenHuuNhatDuyRazorPages.Pages.News;

public class IndexModel : PageModel
{
    private readonly INewsArticleService _newsService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;
    private readonly IHubContext<NewsHub> _hubContext;

    public IndexModel(INewsArticleService newsService, ICategoryService categoryService,
        ITagService tagService, IHubContext<NewsHub> hubContext)
    {
        _newsService = newsService;
        _categoryService = categoryService;
        _tagService = tagService;
        _hubContext = hubContext;
    }

    public List<NewsArticle> Articles { get; set; } = [];
    public List<CategoryModel> Categories { get; set; } = [];
    public List<Tag> Tags { get; set; } = [];
    public string? Keyword { get; set; }
    public short? CategoryId { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync(string? keyword, short? categoryId)
    {
        Keyword = keyword;
        CategoryId = categoryId;
        Categories = await _categoryService.GetAllAsync();
        Tags = await _tagService.GetAllAsync();

        var role = HttpContext.Session.GetString("Role");

        if (role == "Staff")
        {
            Articles = (!string.IsNullOrEmpty(keyword) || categoryId.HasValue)
                ? await _newsService.SearchAsync(keyword, categoryId)
                : await _newsService.GetAllAsync();
        }
        else
        {
            // Guest and Lecturer: only active articles
            Articles = await _newsService.GetActiveAsync();
        }
    }

    public async Task<IActionResult> OnPostCreateAsync(
        string ArticleId, string NewsTitle, string Headline,
        string? NewsContent, string? NewsSource, short CategoryId,
        bool NewsStatus, [FromForm] List<int> TagIds)
    {
        if (HttpContext.Session.GetString("Role") != "Staff")
            return Forbid();

        var staffIdStr = HttpContext.Session.GetString("AccountId");
        if (!short.TryParse(staffIdStr, out short staffId))
            return RedirectToPage();

        var article = new NewsArticle
        {
            NewsArticleId = ArticleId,
            NewsTitle = NewsTitle,
            Headline = Headline,
            NewsContent = NewsContent,
            NewsSource = NewsSource,
            CategoryId = CategoryId,
            NewsStatus = NewsStatus,
            CreatedById = staffId,
            UpdatedById = staffId,
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now
        };

        var (success, error) = await _newsService.AddAsync(article, TagIds);
        if (!success)
        {
            ErrorMessage = error;
            await LoadPageDataAsync();
            return Page();
        }

        // Broadcast to all SignalR clients
        var created = await _newsService.GetByIdAsync(ArticleId);
        await _hubContext.Clients.Group("NewsListeners").SendAsync("NewsCreated", new
        {
            newsArticleId = created!.NewsArticleId,
            newsTitle = created.NewsTitle,
            categoryName = created.Category?.CategoryName,
            newsStatus = created.NewsStatus,
            createdDate = created.CreatedDate?.ToString("dd/MM/yyyy"),
            tagNames = created.Tags.Select(t => t.TagName).ToList()
        });

        TempData["Success"] = "Article created successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAsync(
        string ArticleId, string NewsTitle, string Headline,
        string? NewsContent, string? NewsSource, short CategoryId,
        bool NewsStatus, [FromForm] List<int> TagIds)
    {
        if (HttpContext.Session.GetString("Role") != "Staff")
            return Forbid();

        var staffIdStr = HttpContext.Session.GetString("AccountId");
        if (!short.TryParse(staffIdStr, out short staffId))
            return RedirectToPage();

        var article = new NewsArticle
        {
            NewsArticleId = ArticleId,
            NewsTitle = NewsTitle,
            Headline = Headline,
            NewsContent = NewsContent,
            NewsSource = NewsSource,
            CategoryId = CategoryId,
            NewsStatus = NewsStatus,
            UpdatedById = staffId,
            ModifiedDate = DateTime.Now
        };

        await _newsService.UpdateAsync(article, TagIds);

        var updated = await _newsService.GetByIdAsync(ArticleId);
        await _hubContext.Clients.Group("NewsListeners").SendAsync("NewsUpdated", new
        {
            newsArticleId = updated!.NewsArticleId,
            newsTitle = updated.NewsTitle,
            categoryName = updated.Category?.CategoryName,
            newsStatus = updated.NewsStatus,
            createdDate = updated.CreatedDate?.ToString("dd/MM/yyyy"),
            tagNames = updated.Tags.Select(t => t.TagName).ToList()
        });

        TempData["Success"] = "Article updated successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string ArticleId)
    {
        if (HttpContext.Session.GetString("Role") != "Staff")
            return Forbid();

        await _newsService.DeleteAsync(ArticleId);

        await _hubContext.Clients.Group("NewsListeners").SendAsync("NewsDeleted", ArticleId);

        TempData["Success"] = "Article deleted successfully.";
        return RedirectToPage();
    }

    private async Task LoadPageDataAsync()
    {
        Categories = await _categoryService.GetAllAsync();
        Tags = await _tagService.GetAllAsync();
        Articles = await _newsService.GetAllAsync();
    }
}
