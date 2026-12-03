using VyshBuild.ExternalServices;

namespace VyshBuild.UseCases.Assignments;

// Response DTO
public sealed record AssignmentSubmission(
    SubmissionDto Submission, string Status, bool? Success, BuildReportDto? Report);
