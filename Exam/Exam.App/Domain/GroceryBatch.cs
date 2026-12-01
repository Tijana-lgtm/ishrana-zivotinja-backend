using Microsoft.VisualBasic;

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

        public int? CageId { get; set; }
        public Cage? Cage { get; set; } 
        public DateTime? PlacedAt {  get; set; }
    }
}
