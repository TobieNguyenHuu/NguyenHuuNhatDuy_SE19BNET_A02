using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenHuuNhatDuy.BusinessLogic.Services;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuyRazorPages.Pages.Admin;

public class ReportModel : PageModel
{
    private readonly INewsArticleService _newsService;

    public ReportModel(INewsArticleService newsService)
    {
        _newsService = newsService;
    }

    public List<NewsArticle> Articles { get; set; } = [];
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public async Task<IActionResult> OnGetAsync(DateTime? startDate, DateTime? endDate)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToPage("/Login");

        StartDate = startDate;
        EndDate = endDate;

        if (startDate.HasValue && endDate.HasValue)
        {
            Articles = await _newsService.GetByDateRangeAsync(startDate.Value, endDate.Value.AddDays(1).AddSeconds(-1));
        }

        return Page();
    }
}
