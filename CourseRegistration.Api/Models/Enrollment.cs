
namespace CourseRegistration.Api.Models;

public class Enrollment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OfferingId { get; set; }

    public Guid LearnerId { get; set; }

    public DateTime EnrolledAtUtc { get; set; } = DateTime.UtcNow;
}
