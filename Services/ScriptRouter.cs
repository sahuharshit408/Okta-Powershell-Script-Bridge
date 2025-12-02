namespace OktaPowershellBridge.Services;

public class ScriptRouter
{
    private static readonly Dictionary<string, string> Map =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["w1w"] = "script1.ps1",
            ["w2"]  = "script2.ps1",
            ["w3"]  = "script3.ps1",
            ["w4"]  = "script4.ps1"
        };

    public bool TryGetScript(string workflowName, out string scriptFile)
        => Map.TryGetValue(workflowName, out scriptFile);
}
