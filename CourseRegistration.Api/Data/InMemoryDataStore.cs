
using CourseRegistration.Api.Models;

namespace CourseRegistration.Api.Data;

public class InMemoryDataStore
{
    private long _nextQueueNumber = 1;

    public CourseOffering Offering { get; } = new()
    {
        CourseName = "Dotnet full Stack Developer with(.Net & Angular Programming)",
        Capacity = 2,
        RequiredPrerequisiteCourseCode = "CS101"
    };

    public List<Learner> Learners { get; } = new();

    public List<Enrollment> Enrollments { get; } = new();

    public List<WaitlistEntry> Waitlist { get; } = new();

    public long GetNextQueueNumber()
    {
        return _nextQueueNumber++;
    }
}
