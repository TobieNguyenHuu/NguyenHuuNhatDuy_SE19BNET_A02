using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenHuuNhatDuy.BusinessLogic.Services;

namespace NguyenHuuNhatDuyRazorPages.Pages;

public class LoginModel : PageModel
{
    private readonly ISystemAccountService _accountService;
    private readonly AdminConfigService _adminConfig;

    public LoginModel(ISystemAccountService accountService, AdminConfigService adminConfig)
    {
        _accountService = accountService;
        _adminConfig = adminConfig;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(70)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(70)]
        public string Password { get; set; } = string.Empty;
    }

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("Role") != null)
            return RedirectToRolePage();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        // Check admin first (Singleton, no DB call)
        if (_adminConfig.ValidateAdmin(Input.Email, Input.Password))
        {
            HttpContext.Session.SetString("Role", "Admin");
            HttpContext.Session.SetString("Email", Input.Email);
            HttpContext.Session.SetString("Name", "Admin");
            return RedirectToPage("/Admin/Accounts/Index");
        }

        // Check DB accounts
        var account = await _accountService.LoginAsync(Input.Email, Input.Password);
        if (account == null)
        {
            ErrorMessage = "Invalid email or password.";
            return Page();
        }

        var role = account.AccountRole == 1 ? "Staff" : "Lecturer";
        HttpContext.Session.SetString("Role", role);
        HttpContext.Session.SetString("AccountId", account.AccountId.ToString());
        HttpContext.Session.SetString("Name", account.AccountName ?? "");
        HttpContext.Session.SetString("Email", account.AccountEmail ?? "");

        return RedirectToRolePage();
    }

    private IActionResult RedirectToRolePage()
    {
        var role = HttpContext.Session.GetString("Role");
        return role switch
        {
            "Admin" => RedirectToPage("/Admin/Accounts/Index"),
            "Staff" => RedirectToPage("/News/Index"),
            _ => RedirectToPage("/News/Index")
        };
    }
}
