using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenHuuNhatDuy.BusinessLogic.Services;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuyRazorPages.Pages.Account;

public class MyHistoryModel : PageModel
{
    private readonly INewsArticleService _newsService;

    public MyHistoryModel(INewsArticleService newsService)
    {
        _newsService = newsService;
    }

    public List<NewsArticle> Articles { get; set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("Role") != "Staff")
            return RedirectToPage("/Login");

        var idStr = HttpContext.Session.GetString("AccountId");
        if (!short.TryParse(idStr, out short id)) return RedirectToPage("/Login");

        Articles = await _newsService.GetByCreatorAsync(id);
        return Page();
    }
}
