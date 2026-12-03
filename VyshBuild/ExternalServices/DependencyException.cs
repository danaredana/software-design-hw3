namespace VyshBuild.ExternalServices;

internal sealed class DependencyException(int statusCode, string message, Guid? submissionId, Exception? cause = null)
    : Exception(message, cause)
{
    public int StatusCode { get; } = statusCode;
    public Guid? SubmissionId { get; } = submissionId;
}
