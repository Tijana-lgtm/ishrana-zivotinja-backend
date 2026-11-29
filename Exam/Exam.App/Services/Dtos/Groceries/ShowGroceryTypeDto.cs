using Exam.App.Domain;

namespace Exam.App.Services.Dtos.Groceries
{
    public class ShowGroceryTypeDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public UnitOfMeasure UnitOfMeasure { get; set; }

    }
}
