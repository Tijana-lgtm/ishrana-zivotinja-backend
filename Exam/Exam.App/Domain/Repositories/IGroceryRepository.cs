namespace Exam.App.Domain.Repositories
{
    public interface IGroceryRepository
    {
        Task<List<GroceryType>> GetAllTypesAsync(string? name);
        Task <GroceryType> GetTypeByIdAsync(int id);
        Task<GroceryType> AddTypeAsync (GroceryType grocery);

        Task <List<GroceryBatch>> GetBatchesByTypeAsync(int groceryTypeId);
        Task <GroceryBatch> AddBatchAsync(GroceryBatch batch);

        Task <List<GroceryPermission>> GetAllPermissionsAsync ();
        Task <GroceryPermission> GetPermissionByIdAsync (int id);
        Task <GroceryPermission> AddPermissionAsync (GroceryPermission permission);
    }
}
