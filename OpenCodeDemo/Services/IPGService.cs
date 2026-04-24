namespace OpenCodeDemo.Services;

public interface IPGService
{
    string Model { get; }
    Task PowerOnAsync();
    Task PowerOffAsync();
    Task CutTopImageAsync();
    Task CutBottomImageAsync();
    Task CutImageByNameAsync(string imageName);
}