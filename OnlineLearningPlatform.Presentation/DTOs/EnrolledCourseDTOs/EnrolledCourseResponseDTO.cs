namespace OnlineLearningPlatform.Presentation.DTOs.EnrolledCourseDTOs
{
    public class EnrolledCourseResponseDTO
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; }

        public string CourseThumbnail {  get; set; }
        public DateTime EnrolledDate { get; set; }
    }
}
