namespace OpenCodeDemo.Steps.Models;

public class StepDefinition
{
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> ParameterNames { get; set; } = new();
    public Dictionary<string, List<string>> ParameterOptions { get; set; } = new();
}
