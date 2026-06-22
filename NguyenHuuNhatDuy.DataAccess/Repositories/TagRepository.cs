using NguyenHuuNhatDuy.DataAccess.DAOs;
using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public class TagRepository : ITagRepository
{
    private readonly TagDAO _dao;

    public TagRepository(TagDAO dao)
    {
        _dao = dao;
    }

    public Task<List<Tag>> GetAllAsync() => _dao.GetAllAsync();
}
