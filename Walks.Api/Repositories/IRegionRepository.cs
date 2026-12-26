using Walks.Api.Model.Domain;

namespace Walks.Api.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>>? GetAllAsync();
    }
}
