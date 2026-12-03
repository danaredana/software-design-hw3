using BuildService.Infrastructure;
using BuildService.Presentation.Endpoints;
using BuildService.UseCases;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddUseCases();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.UseExceptionHandler();
app.MapBuildEndpoints();
app.MapGet("/health", () => Results.Ok());
app.Run();
