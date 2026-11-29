using Exam.App.Domain;

namespace Exam.App.Services.Dtos.Groceries
{
    public class CreateGroceryTypeDto
    {
        public required string Name { get; set; }
        public UnitOfMeasure UnitOfMeasure { get; set; }

    }
}
