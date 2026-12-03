using Microsoft.OpenApi;
using Refit;
using VyshBuild.ExternalServices;
using VyshBuild.Presentation;
using VyshBuild.UseCases;
using VyshBuild.UseCases.Assignments;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
    options.Limits.MaxRequestBodySize = SubmissionEndpoints.MaxFileBytes + 64 * 1024);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi("api", options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info = new OpenApiInfo
    {
        Title = "VyshBuild API",
        Version = "v1"
    };
    return Task.CompletedTask;
}));

var storeUrl = builder.Configuration["StoreApi:BaseUrl"] ?? "http://localhost:5001";
var buildUrl = builder.Configuration["BuildApi:BaseUrl"] ?? "http://localhost:5002";
builder.Services.AddRefitClient<IStoreServiceApi>().ConfigureHttpClient(client =>
{
    client.BaseAddress = new Uri(storeUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddRefitClient<IBuildServiceApi>().ConfigureHttpClient(client =>
{
    client.BaseAddress = new Uri(buildUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddScoped<SubmissionWorkflow>();
builder.Services.AddScoped<GetAssignmentReportsHandler>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseStaticFiles();
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/api.json", "VyshBuild API");
    options.DefaultModelsExpandDepth(-1);
    options.InjectStylesheet("/swagger/live-response.css");
});
app.MapSubmissionEndpoints();
app.MapGet("/health", () => Results.Ok()).ExcludeFromDescription();
app.Run();
