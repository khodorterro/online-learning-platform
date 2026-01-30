namespace OnlineLearningPlatform.Presentation.DTOs
{
    public class CertificateResponseDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int UserId { get; set; }
        public string CertificateId { get; set; }
        public DateTime GeneratedAt { get; set; }

        public string CourseTitle { get; set; } = "";
        public string CourseThumbnail { get; set; } = "";
    }

}
