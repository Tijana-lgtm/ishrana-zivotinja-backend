namespace Exam.App.Services.Dtos.Groceries
{
    public class CreateGroceryBatchDto
    {
        public required string Code { get; set; }
        public double Amount { get; set; }
        public DateOnly DateOfArrival { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public int GroceryTypeId { get; set; }
    }
}
