using OktaPowershellBridge.Models;

namespace OktaPowershellBridge.Services;

public interface IPowerShellRunner
{
    Task<ScriptResponse> RunScriptAsync(
        string scriptFile,
        CancellationToken cancellationToken = default);
}
