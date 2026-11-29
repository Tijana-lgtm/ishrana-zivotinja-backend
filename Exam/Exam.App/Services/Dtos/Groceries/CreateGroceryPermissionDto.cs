using Exam.App.Domain;

namespace Exam.App.Services.Dtos.Groceries
{
    public class CreateGroceryPermissionDto
    {
        public int GroceryTypeId { get; set; }
        public int AnimalSpeciesId { get; set; }
        public bool IsPreferred { get; set; }
    }
}
