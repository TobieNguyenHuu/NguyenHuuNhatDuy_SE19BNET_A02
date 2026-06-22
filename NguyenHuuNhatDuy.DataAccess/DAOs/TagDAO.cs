using Microsoft.EntityFrameworkCore;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.DAOs;

public class TagDAO
{
    private readonly FUNewsManagementContext _context;

    public TagDAO(FUNewsManagementContext context)
    {
        _context = context;
    }

    public async Task<List<Tag>> GetAllAsync()
        => await _context.Tags.OrderBy(t => t.TagName).ToListAsync();
}
