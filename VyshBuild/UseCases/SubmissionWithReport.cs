using VyshBuild.ExternalServices;

namespace VyshBuild.UseCases;

// Response DTO
public sealed record SubmissionWithReport(SubmissionDto Submission, BuildReportDto Report);
