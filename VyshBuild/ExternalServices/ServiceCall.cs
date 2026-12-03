using System.Net;
using Refit;

namespace VyshBuild.ExternalServices;

internal static class ServiceCall
{
    public static async Task<T> ExecuteAsync<T>(
        Func<Task<ApiResponse<T>>> send, string service, CancellationToken cancellationToken, Guid? submissionId = null)
        where T : class
    {
        try
        {
            using var response = await send();
            if (response.IsSuccessful && response.Content is { } content)
                return content;

            var (status, message) = response.StatusCode switch
            {
                HttpStatusCode.BadRequest => (400, "Invalid request metadata."),
                HttpStatusCode.NotFound => (404, "Submission or report was not found."),
                HttpStatusCode.Conflict => (409, "The idempotency key belongs to a different submission."),
                HttpStatusCode.RequestEntityTooLarge => (413, "The upload exceeds 10 MiB."),
                HttpStatusCode.BadGateway => (502, "Build could not read the artifact from Store."),
                HttpStatusCode.GatewayTimeout => (504, $"{service} timed out waiting for a dependency."),
                _ => (503, $"{service} could not complete the request.")
            };

            throw new DependencyException(status, message, submissionId, response.Error);
        }
        catch (HttpRequestException exception)
        {
            throw new DependencyException(503, $"{service} is unavailable.", submissionId, exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DependencyException(504, $"{service} did not respond in time.", submissionId, exception);
        }
    }
}
