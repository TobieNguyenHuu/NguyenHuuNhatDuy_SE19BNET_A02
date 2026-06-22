using NguyenHuuNhatDuy.DataAccess.Models;
using NguyenHuuNhatDuy.DataAccess.Repositories;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public class TagService : ITagService
{
    private readonly ITagRepository _repo;

    public TagService(ITagRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Tag>> GetAllAsync() => _repo.GetAllAsync();
}
