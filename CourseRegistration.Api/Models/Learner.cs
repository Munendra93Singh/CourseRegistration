
namespace CourseRegistration.Api.Models;

public class Learner
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public List<string> CompletedCourseCodes { get; set; } = new();
}
