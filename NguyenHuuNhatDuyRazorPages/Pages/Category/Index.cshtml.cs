using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenHuuNhatDuy.BusinessLogic.Services;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuyRazorPages.Pages.Category;

public class IndexModel : PageModel
{
    private readonly ICategoryService _categoryService;

    public IndexModel(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public List<NguyenHuuNhatDuy.DataAccess.Models.Category> Categories { get; set; } = [];

    private IActionResult RequireStaff()
    {
        if (HttpContext.Session.GetString("Role") != "Staff")
            return RedirectToPage("/Login");
        return null!;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var redirect = RequireStaff();
        if (redirect != null) return redirect;
        Categories = await _categoryService.GetAllAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync(string CategoryName, string CategoryDesciption, short? ParentCategoryId, bool IsActive)
    {
        if (RequireStaff() is not null) return RedirectToPage("/Login");

        var cat = new NguyenHuuNhatDuy.DataAccess.Models.Category
        {
            CategoryName = CategoryName,
            CategoryDesciption = CategoryDesciption,
            ParentCategoryId = ParentCategoryId,
            IsActive = IsActive
        };
        await _categoryService.AddAsync(cat);
        TempData["Success"] = "Category created successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAsync(short CategoryId, string CategoryName, string CategoryDesciption, short? ParentCategoryId, bool IsActive)
    {
        if (RequireStaff() is not null) return RedirectToPage("/Login");

        var cat = new NguyenHuuNhatDuy.DataAccess.Models.Category
        {
            CategoryId = CategoryId,
            CategoryName = CategoryName,
            CategoryDesciption = CategoryDesciption,
            ParentCategoryId = ParentCategoryId,
            IsActive = IsActive
        };
        await _categoryService.UpdateAsync(cat);
        TempData["Success"] = "Category updated successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(short CategoryId)
    {
        if (RequireStaff() is not null) return RedirectToPage("/Login");

        var (success, error) = await _categoryService.DeleteAsync(CategoryId);
        if (!success)
            TempData["Error"] = error;
        else
            TempData["Success"] = "Category deleted successfully.";

        return RedirectToPage();
    }
}
