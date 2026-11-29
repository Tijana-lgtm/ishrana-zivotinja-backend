using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Exam.App.Infrastructure.Database.Repositories
{
    public class GroceryRepository : IGroceryRepository
    {

        private readonly AppDbContext _context;

        public GroceryRepository (AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<GroceryType>> GetAllTypesAsync(string? name)
        {
            var query = _context.GroceryTypes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(g => g.Name.ToLower().Contains(name.ToLower()));
            }

            return await query.ToListAsync();
        }

        public async Task<GroceryType> GetTypeByIdAsync(int id)
        {
            return await _context.GroceryTypes.FirstOrDefaultAsync(g=>g.Id==id);
        }

        public async Task<GroceryType> AddTypeAsync(GroceryType grocery)
        {
            _context.GroceryTypes.Add(grocery);
            await _context.SaveChangesAsync();
            return grocery;
        }

        public async Task <List<GroceryBatch>> GetBatchesByTypeAsync (int groceryTypeId)
        {
            return await _context.GroceryBatches
                .Where (g => g.GroceryTypeId == groceryTypeId)
                .ToListAsync();
        }

        public async Task <GroceryBatch> AddBatchAsync (GroceryBatch batch)
        {
            _context.GroceryBatches.Add(batch);
            await _context.SaveChangesAsync();
            return batch;
        }

        public async Task<List<GroceryPermission>> GetAllPermissionsAsync()
        {
            return await _context.GroceryPermissions
                .Include(p=>p.AnimalSpecies)
                .Include(p=>p.GroceryType)
                .ToListAsync();
        }

        public async Task<GroceryPermission> GetPermissionByIdAsync(int id)
        {
            return await _context.GroceryPermissions
                .Include(p => p.AnimalSpecies)
                .Include(p => p.GroceryType)
                .FirstOrDefaultAsync(p=>p.Id==id);
        }
        public async Task<GroceryPermission> AddPermissionAsync(GroceryPermission permission)
        {
            _context.GroceryPermissions.Add(permission);
            await _context.SaveChangesAsync();
            return permission;
        }
    }
}
