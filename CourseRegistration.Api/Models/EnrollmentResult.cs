namespace CourseRegistration.Api.Models;

public class EnrollmentResult
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public EnrollmentResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }
}
