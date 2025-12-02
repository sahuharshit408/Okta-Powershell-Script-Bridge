using Microsoft.AspNetCore.Mvc;
using OktaPowershellBridge.Models;
using OktaPowershellBridge.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ScriptRouter>();
builder.Services.AddScoped<IPowerShellRunner, PowerShellRunner>();

var app = builder.Build();

//app.UseHttpsRedirection();

// Health check / sanity endpoint
app.MapGet("/", () => "Okta PowerShell bridge is running");

// Main endpoint Okta Workflows (and you) will call
app.MapPost("/api/scripts/run", async (
    [FromBody] ScriptRequest request,
    ScriptRouter router,
    IPowerShellRunner runner,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.WorkflowName))
        return Results.BadRequest("WorkflowName is required");

    if (!router.TryGetScript(request.WorkflowName, out var scriptFile))
    {
        logger.LogWarning("No script mapped for workflow {Workflow}", request.WorkflowName);
        return Results.NotFound($"No script for workflow '{request.WorkflowName}'");
    }

    logger.LogInformation("Received request for workflow {Workflow} → script {Script}",
        request.WorkflowName, scriptFile);

    var result = await runner.RunScriptAsync(scriptFile, cancellationToken);

    return result.Success ? Results.Ok(result) : Results.Json(result, statusCode: StatusCodes.Status500InternalServerError);
});

app.Run();

public partial class Program { }
