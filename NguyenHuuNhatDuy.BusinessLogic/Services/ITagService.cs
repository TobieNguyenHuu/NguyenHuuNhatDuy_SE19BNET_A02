using NguyenHuuNhatDuy.DataAccess.Models;

namespace NguyenHuuNhatDuy.BusinessLogic.Services;

public interface ITagService
{
    Task<List<Tag>> GetAllAsync();
}
