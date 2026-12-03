using StoreService.Infrastructure;
using StoreService.Presentation.Endpoints;
using StoreService.UseCases;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
    options.Limits.MaxRequestBodySize = SubmissionEndpoints.MaxFileBytes + 64 * 1024);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddUseCases();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.UseExceptionHandler();
app.MapSubmissionEndpoints();
app.MapGet("/health", () => Results.Ok());
app.Run();
