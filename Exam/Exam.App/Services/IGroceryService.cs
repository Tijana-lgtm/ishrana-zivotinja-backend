using Exam.App.Domain;
using Exam.App.Services.Dtos.Groceries;

namespace Exam.App.Services
{
    public interface IGroceryService
    {
        Task<List<ShowGroceryTypeDto>> GetAllTypesAsync(string? name);
        Task<ShowGroceryTypeDto> GetTypeByIdAsync(int id);
        Task <ShowGroceryTypeDto> CreateTypeAsync (CreateGroceryTypeDto dto);

        Task <GroceryBatchesDto> GetBatchesByTypeAsync(int groceryTypeId);

        Task <ShowGroceryBatchDto> AddBatchAsync (CreateGroceryBatchDto dto);

        Task<List<ShowGroceryPermissionDto>> GetAllPermissionsAsync();
        Task<ShowGroceryPermissionDto> AddPermissionAsync(CreateGroceryPermissionDto permission);

        Task<List<ShowGroceryBatchDto>> GetAvailableBatchesAsync(int groceryId, double amount);

        Task<List<CageFeedingDto>> GetCagesByGroceryTypeAsync(int groceryTypeId);

        Task<List<ShowGroceryBatchDto>> PlaceBatchesAsync(PlaceBatchesDto dto);
    }
}
