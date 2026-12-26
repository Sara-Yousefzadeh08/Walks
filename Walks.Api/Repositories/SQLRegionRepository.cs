using Microsoft.EntityFrameworkCore;
using Walks.Api.Data;
using Walks.Api.Model.Domain;

namespace Walks.Api.Repositories
{
    public class SQLRegionRepository:IRegionRepository
    {
        private readonly WalksDbContext _dbContext;

        public SQLRegionRepository(WalksDbContext dbcontext)
        {
            _dbContext= dbcontext;
        }
        public async Task<List<Region>> GetAllAsync()
        {
            return await _dbContext.Regions.ToListAsync();
        }
      
    }
}
