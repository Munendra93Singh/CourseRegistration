
namespace CourseRegistration.Api.Models;

public class CourseOffering
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string CourseName { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public string? RequiredPrerequisiteCourseCode { get; set; }
}
