namespace Exam.App.Domain
{
    public class GroceryType
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public UnitOfMeasure UnitOfMeasure { get; set; }

    }
}
