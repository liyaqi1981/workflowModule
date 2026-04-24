namespace OpenCodeDemo.Steps.Models;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class StepAttribute : Attribute
{
    public string Type { get; }
    public string Name { get; }
    public string Description { get; }
    public string[] ParameterNames { get; }
    public Dictionary<string, List<string>> ParameterOptions { get; }

    public StepAttribute(string type, string name, string description, params string[] parameterNames)
    {
        Type = type;
        Name = name;
        Description = description;
        ParameterNames = parameterNames;
        ParameterOptions = new Dictionary<string, List<string>>();
    }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class BrowsePathAttribute : Attribute
{
    public BrowsePathType PathType { get; }

    public BrowsePathAttribute(BrowsePathType pathType = BrowsePathType.OpenFile)
    {
        PathType = pathType;
    }
}

public enum BrowsePathType
{
    OpenFile,
    SaveFile,
    ImageFile,
    PositionFile,
    Folder
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class StepOptionsAttribute : Attribute
{
    public List<string> Options { get; }

    public StepOptionsAttribute(params string[] options)
    {
        Options = options.ToList();
    }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class StepOptionsSourceAttribute : Attribute
{
    public string SourcePropertyName { get; }

    public StepOptionsSourceAttribute(string sourcePropertyName)
    {
        SourcePropertyName = sourcePropertyName;
    }
}
