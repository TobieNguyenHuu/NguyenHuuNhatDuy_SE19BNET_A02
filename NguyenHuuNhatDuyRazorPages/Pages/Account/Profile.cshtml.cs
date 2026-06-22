using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenHuuNhatDuy.BusinessLogic.Services;

namespace NguyenHuuNhatDuyRazorPages.Pages.Account;

public class ProfileModel : PageModel
{
    private readonly ISystemAccountService _service;

    public ProfileModel(ISystemAccountService service)
    {
        _service = service;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(100)]
        public string AccountName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(70)]
        public string AccountEmail { get; set; } = string.Empty;

        [StringLength(70)]
        public string? NewPassword { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("Role") != "Staff")
            return RedirectToPage("/Login");

        var idStr = HttpContext.Session.GetString("AccountId");
        if (!short.TryParse(idStr, out short id)) return RedirectToPage("/Login");

        var account = await _service.GetByIdAsync(id);
        if (account == null) return NotFound();

        Input.AccountName = account.AccountName ?? "";
        Input.AccountEmail = account.AccountEmail ?? "";
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (HttpContext.Session.GetString("Role") != "Staff")
            return RedirectToPage("/Login");

        if (!ModelState.IsValid) return Page();

        var idStr = HttpContext.Session.GetString("AccountId");
        if (!short.TryParse(idStr, out short id)) return RedirectToPage("/Login");

        var account = await _service.GetByIdAsync(id);
        if (account == null) return NotFound();

        account.AccountName = Input.AccountName;
        account.AccountEmail = Input.AccountEmail;
        if (!string.IsNullOrWhiteSpace(Input.NewPassword))
            account.AccountPassword = Input.NewPassword;

        var (success, error) = await _service.UpdateAsync(account);
        if (!success)
        {
            TempData["Error"] = error;
            return Page();
        }

        HttpContext.Session.SetString("Name", Input.AccountName);
        HttpContext.Session.SetString("Email", Input.AccountEmail);
        TempData["Success"] = "Profile updated successfully.";
        return RedirectToPage();
    }
}
