namespace OpenCodeDemo.Services;

public interface IAlgorithmService
{
    string Name { get; }
    string Description { get; }
    Task<Dictionary<string, object>> ComputeAsync(ImageData image, string paramPath);
    Task<Dictionary<string, object>> ComputeAsync(string imagePath, string paramPath);
    Dictionary<string, object> Compute(ImageData image, string paramPath);
}