namespace OnlineLearningPlatform.Presentation.DTOs.CoursesDTOs
{
    public class CourseResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? ShortDescription { get; set; } = null!;
        public string? LongDescription { get; set; }
        public string? Difficulty { get; set; } = null!;
        public bool IsPublished { get; set; }
        public string? Thumbnail { get; set; }
        public int? CategoryId { get; set; }

    }
}
