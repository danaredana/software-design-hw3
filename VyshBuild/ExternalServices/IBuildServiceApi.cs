using Refit;

namespace VyshBuild.ExternalServices;

internal interface IBuildServiceApi
{
    [Post("/internal/reports/{id}")]
    Task<ApiResponse<BuildReportDto>> AnalyzeAsync(Guid id, CancellationToken cancellationToken);

    [Get("/internal/reports/{id}")]
    Task<ApiResponse<BuildReportDto>> GetReportAsync(Guid id, CancellationToken cancellationToken);

    [Post("/internal/reports/query")]
    Task<ApiResponse<BuildReportDto[]>> ListAsync([Body] Guid[] submissionIds, CancellationToken cancellationToken);
}
