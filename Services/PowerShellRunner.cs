using System.Management.Automation;
using System.Text;
using OktaPowershellBridge.Models;

namespace OktaPowershellBridge.Services;

public class PowerShellRunner : IPowerShellRunner
{
    private readonly ILogger<PowerShellRunner> _logger;
    private readonly IWebHostEnvironment _env;

    public PowerShellRunner(ILogger<PowerShellRunner> logger, IWebHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public async Task<ScriptResponse> RunScriptAsync(
        string scriptFile,
        CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_env.ContentRootPath, "scripts", scriptFile);

        if (!File.Exists(fullPath))
        {
            _logger.LogError("Script not found: {Path}", fullPath);
            return new ScriptResponse
            {
                Success = false,
                Error = $"Script not found: {scriptFile}"
            };
        }

        _logger.LogInformation("Running PowerShell script: {Script}", scriptFile);

        var scriptText = await File.ReadAllTextAsync(fullPath, cancellationToken);

        using var ps = PowerShell.Create();
        ps.AddScript(scriptText);

        var outputBuilder = new StringBuilder();

        try
        {
            var results = await Task.Factory.FromAsync(ps.BeginInvoke(), ps.EndInvoke);

            foreach (var item in results)
            {
                outputBuilder.AppendLine(item?.ToString());
            }

            var output = outputBuilder.ToString();
            _logger.LogInformation("Script {Script} finished. Output: {Output}", scriptFile, output);

            return new ScriptResponse
            {
                Success = true,
                Output = output
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error running script {Script}", scriptFile);

            return new ScriptResponse
            {
                Success = false,
                Error = ex.Message
            };
        }
    }
}
