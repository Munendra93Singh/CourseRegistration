using CourseRegistration.Api.Data;
using CourseRegistration.Api.Models;
using CourseRegistration.Api.Services;
using Xunit;

namespace CourseRegistration.Tests;

public class EnrollmentServiceTests
{
    private readonly InMemoryDataStore _store;
    private readonly EnrollmentService _service;
    private readonly Guid _eligibleLearnerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _ineligibleLearnerId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public EnrollmentServiceTests()
    {
        _store = new InMemoryDataStore();
        _service = new EnrollmentService(_store);

        // Add test learners
        _store.Learners.AddRange(new[]
        {
            new Learner
            {
                Id = _eligibleLearnerId,
                Name = "Eligible Learner",
                CompletedCourseCodes = new List<string> { "CS101" }
            },
            new Learner
            {
                Id = _ineligibleLearnerId,
                Name = "Ineligible Learner",
                CompletedCourseCodes = new List<string>()
            },
           new Learner
{
    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
    Name = "Eligible Learner 2",
    CompletedCourseCodes = new List<string>
    {
        "CS101", "CS102"
    }
},
            new Learner
{
    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
    Name = "Eligible Learner 3",
    CompletedCourseCodes = new List<string>
    {
        "CS101", "CS103"
    }
}
        });
    }

    [Fact]
    public void Enroll_WithAvailableCapacity_SucceedsAndEnrolls()
    {
        // Arrange & Act
        var result = _service.Enroll(_eligibleLearnerId);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Enrollment successful.", result.Message);
        Assert.Single(_store.Enrollments);
        Assert.Empty(_store.Waitlist);
    }

    [Fact]
    public void Enroll_WhenCourseIsFull_AddsToWaitlist()
    {
        // Arrange
        var learnerId1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var learnerId2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var learnerId3 = Guid.Parse("33333333-3333-3333-3333-333333333333");

        // Act
        var result1 = _service.Enroll(learnerId1);
        var result2 = _service.Enroll(learnerId2);
        var result3 = _service.Enroll(learnerId3);

        // Assert
        Assert.True(result1.Success);
        Assert.True(result2.Success);
        Assert.True(result3.Success);
        Assert.Equal(2, _store.Enrollments.Count);
        Assert.Single(_store.Waitlist);
        Assert.Equal("Course is full. Added to waitlist.", result3.Message);
    }

    [Fact]
    public void Enroll_DuplicateEnrollmentRequest_ReturnsFalse()
    {
        // Arrange & Act
        var result1 = _service.Enroll(_eligibleLearnerId);
        var result2 = _service.Enroll(_eligibleLearnerId);

        // Assert
        Assert.True(result1.Success);
        Assert.False(result2.Success);
        Assert.Equal("Learner already registered.", result2.Message);
        Assert.Single(_store.Enrollments);
    }

    [Fact]
    public void Enroll_IneligibleLearner_ReturnsFalse()
    {
        // Act
        var result = _service.Enroll(_ineligibleLearnerId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Prerequisite not completed.", result.Message);
        Assert.Empty(_store.Enrollments);
        Assert.Empty(_store.Waitlist);
    }

    [Fact]
    public void Drop_RemovesEnrollmentAndPromotesEligibleWaitlistedLearner()
    {
        // Arrange
        var learnerId1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var learnerId2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var learnerId3 = Guid.Parse("33333333-3333-3333-3333-333333333333");

        _service.Enroll(learnerId1);
        _service.Enroll(learnerId2);
        _service.Enroll(learnerId3);

        Assert.Equal(2, _store.Enrollments.Count);
        Assert.Single(_store.Waitlist);

        // Act
        var dropResult = _service.Drop(learnerId1);

        // Assert
        Assert.True(dropResult.Success);
        Assert.Equal(2, _store.Enrollments.Count);
        Assert.Empty(_store.Waitlist);
        Assert.Contains(_store.Enrollments, e => e.LearnerId == learnerId3);
    }

    [Fact]
    public void Drop_NonExistentEnrollment_ReturnsFalse()
    {
        // Act
        var result = _service.Drop(Guid.NewGuid());

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Learner is not enrolled.", result.Message);
    }

    [Fact]
    public void Drop_SameEnrollmentTwice_SecondReturnsFalse()
    {
        // Arrange
        _service.Enroll(_eligibleLearnerId);

        // Act
        var result1 = _service.Drop(_eligibleLearnerId);
        var result2 = _service.Drop(_eligibleLearnerId);

        // Assert
        Assert.True(result1.Success);
        Assert.False(result2.Success);
    }

    [Fact]
    public void Waitlist_SkipsIneligibleLearnersAndPromotesFirstEligible()
    {
        // Arrange
        var eligible1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var ineligible = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var eligible2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var enrolledLearnerId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        // Fill course capacity
        _service.Enroll(enrolledLearnerId);
        var tempLearnerId = Guid.NewGuid();
        _store.Learners.Add(new Learner
        {
            Id = tempLearnerId,
            Name = "Temp",
            CompletedCourseCodes = new List<string> { "CS101" }
        });
        _service.Enroll(tempLearnerId);

        // Add to waitlist: eligible1, ineligible, eligible2
        _service.Enroll(eligible1);
        _service.Enroll(ineligible);
        _service.Enroll(eligible2);

        Assert.Equal(3, _store.Waitlist.Count);

        // Act - Drop first enrolled learner
        _service.Drop(enrolledLearnerId);

        // Assert - Should promote eligible1 (first in queue)
        Assert.Equal(2, _store.Waitlist.Count);
        Assert.DoesNotContain(_store.Waitlist, w => w.LearnerId == eligible1);
        Assert.Contains(_store.Enrollments, e => e.LearnerId == eligible1);
    }

    [Fact]
    public void Enroll_NonExistentLearner_ReturnsFalse()
    {
        // Act
        var result = _service.Enroll(Guid.NewGuid());

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Learner not found.", result.Message);
    }

    [Fact]
    public void Enroll_InWaitlist_ThenTryEnrollAgain_ReturnsFalse()
    {
        // Arrange
        var eligible1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var eligible2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var waitlistLearner = Guid.Parse("33333333-3333-3333-3333-333333333333");

        _service.Enroll(eligible1);
        _service.Enroll(eligible2);
        var waitlistResult = _service.Enroll(waitlistLearner);
        Assert.True(waitlistResult.Success);

        // Act
        var duplicateResult = _service.Enroll(waitlistLearner);

        // Assert
        Assert.False(duplicateResult.Success);
        Assert.Equal("Learner already registered.", duplicateResult.Message);
    }
}