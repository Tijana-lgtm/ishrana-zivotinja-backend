namespace Exam.App.Domain
{
    public class GroceryBatch
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public double Amount { get; set; }
        public DateOnly DateOfArrival { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public int GroceryTypeId { get; set; }
        public GroceryType GroceryType { get; set; } = null!;
    }
}
