using Refit;

namespace VyshBuild.ExternalServices;

internal interface IStoreServiceApi
{
    [Multipart]
    [Post("/internal/submissions")]
    Task<ApiResponse<SubmissionDto>> SaveAsync(
        [AliasAs("studentId")] string studentId,
        [AliasAs("assignmentId")] string assignmentId,
        [AliasAs("file")] StreamPart file,
        [Header("Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken);

    [Get("/internal/submissions/{id}")]
    Task<ApiResponse<SubmissionDto>> GetAsync(Guid id, CancellationToken cancellationToken);

    [Get("/internal/submissions")]
    Task<ApiResponse<SubmissionDto[]>> ListAsync(string assignmentId, CancellationToken cancellationToken);
}
