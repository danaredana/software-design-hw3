namespace VyshBuild.UseCases.Assignments;

// Response DTO
public sealed record AssignmentReports(
    string AssignmentId, int Passed, int Failed, int AwaitingAnalysis, AssignmentSubmission[] Submissions);
