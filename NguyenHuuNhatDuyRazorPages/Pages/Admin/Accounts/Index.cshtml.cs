using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenHuuNhatDuy.BusinessLogic.Services;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuyRazorPages.Pages.Admin.Accounts;

public class IndexModel : PageModel
{
    private readonly ISystemAccountService _service;

    public IndexModel(ISystemAccountService service)
    {
        _service = service;
    }

    public List<SystemAccount> Accounts { get; set; } = [];

    private IActionResult? RequireAdmin()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToPage("/Login");
        return null;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (RequireAdmin() is { } r) return r;
        Accounts = await _service.GetAllAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync(
        short AccountId, string AccountName, string AccountEmail,
        int AccountRole, string AccountPassword)
    {
        if (RequireAdmin() is { } r) return r;

        var account = new SystemAccount
        {
            AccountId = AccountId,
            AccountName = AccountName,
            AccountEmail = AccountEmail,
            AccountRole = AccountRole,
            AccountPassword = AccountPassword
        };

        var (success, error) = await _service.AddAsync(account);
        if (!success)
            TempData["Error"] = error;
        else
            TempData["Success"] = "Account created successfully.";

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAsync(
        short AccountId, string AccountName, string AccountEmail,
        int AccountRole, string? AccountPassword)
    {
        if (RequireAdmin() is { } r) return r;

        var existing = await _service.GetByIdAsync(AccountId);
        if (existing == null) return NotFound();

        existing.AccountName = AccountName;
        existing.AccountEmail = AccountEmail;
        existing.AccountRole = AccountRole;
        if (!string.IsNullOrWhiteSpace(AccountPassword))
            existing.AccountPassword = AccountPassword;

        var (success, error) = await _service.UpdateAsync(existing);
        if (!success)
            TempData["Error"] = error;
        else
            TempData["Success"] = "Account updated successfully.";

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(short AccountId)
    {
        if (RequireAdmin() is { } r) return r;

        await _service.DeleteAsync(AccountId);
        TempData["Success"] = "Account deleted successfully.";
        return RedirectToPage();
    }
}
