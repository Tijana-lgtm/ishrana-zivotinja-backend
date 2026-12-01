namespace Exam.App.Services.Dtos.Groceries
{
    public class CageFeedingDto
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public CageFeedingStatus Status { get; set; }
    }
}
