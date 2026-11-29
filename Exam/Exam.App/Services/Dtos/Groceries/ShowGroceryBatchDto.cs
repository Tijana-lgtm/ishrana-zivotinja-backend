using Exam.App.Domain;

namespace Exam.App.Services.Dtos.Groceries
{
    public class ShowGroceryBatchDto
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public double Amount { get; set; }
        public DateOnly DateOfArrival { get; set; }
        public DateOnly ExpirationDate { get; set; }
    }
}
