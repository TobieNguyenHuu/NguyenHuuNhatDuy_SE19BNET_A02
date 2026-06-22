using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.DataAccess.Repositories;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync();
}
