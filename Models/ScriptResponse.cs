namespace OktaPowershellBridge.Models;

public class ScriptResponse
{
    public bool Success { get; set; }
    public string? Output { get; set; }
    public string? Error { get; set; }
}
