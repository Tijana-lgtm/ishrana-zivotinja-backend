using Exam.App.Domain;

namespace Exam.App.Services.Dtos.Groceries
{
    public class ShowGroceryPermissionDto
    {
        public int Id { get; set; }
        public required string GroceryTypeName { get; set; } 
        public required string AnimalSpeciesName { get; set; } 
        public bool IsPreferred { get; set; }
    }
}
