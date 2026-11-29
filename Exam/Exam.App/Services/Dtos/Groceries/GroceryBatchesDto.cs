namespace Exam.App.Services.Dtos.Groceries
{
    public class GroceryBatchesDto
    {
        public List<ShowGroceryBatchDto> NotExpired { get; set; } = new();
        public List<ShowGroceryBatchDto> Expired { get; set; } = new();
    }
}

