
using CourseRegistration.Api.Data;
using CourseRegistration.Api.Models;

namespace CourseRegistration.Api.Services;

public class EnrollmentService
{
    private readonly InMemoryDataStore _store;
    private readonly object _sync = new();

    public EnrollmentService(InMemoryDataStore store)
    {
        _store = store;
    }

    public EnrollmentResult Enroll(Guid learnerId)
    {
        lock (_sync)
        {
            var learner = _store.Learners
                .FirstOrDefault(x => x.Id == learnerId);

            if (learner == null)
            {
                return new EnrollmentResult(
                    false, "Learner not found.");
            }

            bool alreadyRegistered =
                _store.Enrollments.Any(x => x.LearnerId == learnerId)
                || _store.Waitlist.Any(x => x.LearnerId == learnerId);

            if (alreadyRegistered)
            {
                return new EnrollmentResult(
                    false, "Learner already registered.");
            }

            // Check available capacity first
            if (_store.Enrollments.Count < _store.Offering.Capacity)
            {
                if (!IsEligible(learner))
                {
                    return new EnrollmentResult(
                        false, "Prerequisite not completed.");
                }

                _store.Enrollments.Add(new Enrollment
                {
                    OfferingId = _store.Offering.Id,
                    LearnerId = learnerId
                });

                return new EnrollmentResult(
                    true, "Enrollment successful.");
            }

            // Course is full: add learner to waitlist.
            // Eligibility will be checked during promotion.
            _store.Waitlist.Add(new WaitlistEntry
            {
                OfferingId = _store.Offering.Id,
                LearnerId = learnerId,
                QueueNumber = _store.GetNextQueueNumber()
            });

            return new EnrollmentResult(
                true, "Course is full. Added to waitlist.");
        }
    }

    private bool IsEligible(Learner learner)
    {
        var prerequisite =
            _store.Offering.RequiredPrerequisiteCourseCode;

        return string.IsNullOrWhiteSpace(prerequisite)
            || learner.CompletedCourseCodes.Any(x =>
                string.Equals(
                    x,
                    prerequisite,
                    StringComparison.OrdinalIgnoreCase));
    }

    private void PromoteNextEligibleLearner()
    {
        var waitingLearners = _store.Waitlist
            .OrderBy(x => x.QueueNumber)
            .ToList();

        foreach (var entry in waitingLearners)
        {
            var learner = _store.Learners
                .FirstOrDefault(x => x.Id == entry.LearnerId);

            if (learner == null || !IsEligible(learner))
            {
                continue;
            }

            _store.Waitlist.Remove(entry);

            _store.Enrollments.Add(new Enrollment
            {
                OfferingId = _store.Offering.Id,
                LearnerId = learner.Id
            });

            break;
        }
    }

    public EnrollmentResult Drop(Guid learnerId)
    {
        lock (_sync)
        {
            var enrollment = _store.Enrollments
                .FirstOrDefault(x => x.LearnerId == learnerId);

            if (enrollment == null)
            {
                return new EnrollmentResult(
                    false, "Learner is not enrolled.");
            }

            _store.Enrollments.Remove(enrollment);

            PromoteNextEligibleLearner();

            return new EnrollmentResult(
                true, "Enrollment dropped successfully.");
        }
    }
}
