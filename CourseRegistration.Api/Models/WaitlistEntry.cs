
namespace CourseRegistration.Api.Models;

public class WaitlistEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OfferingId { get; set; }

    public Guid LearnerId { get; set; }

    public long QueueNumber { get; set; }

    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
}
