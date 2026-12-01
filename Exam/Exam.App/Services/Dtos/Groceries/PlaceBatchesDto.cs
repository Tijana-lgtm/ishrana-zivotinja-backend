namespace Exam.App.Services.Dtos.Groceries
{
    public class PlaceBatchesDto
    {
        public int CageId { get; set; }
        public List<int> BatchIds { get; set; } = new();
    }
}