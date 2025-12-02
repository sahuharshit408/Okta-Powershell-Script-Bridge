namespace OktaPowershellBridge.Models;

public class ScriptRequest
{
    // e.g., "w1w", "w2", "w3", "w4"
    public string WorkflowName { get; set; } = default!;
}
