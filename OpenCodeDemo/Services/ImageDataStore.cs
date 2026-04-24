namespace OpenCodeDemo.Services;

public interface IImageDataStore
{
    void Store(string stepId, ImageData? imageData);
    ImageData? Get(string stepId);
    List<string> GetStepIds();
    void Clear();
}

public class ImageDataStore : IImageDataStore
{
    private static readonly ImageDataStore _instance = new();
    private readonly Dictionary<string, ImageData> _store = new();

    public static ImageDataStore Instance => _instance;

    public void Store(string stepId, ImageData? imageData)
    {
        if (imageData != null)
        {
            _store[stepId] = imageData;
        }
        else
        {
            _store.Remove(stepId);
        }
    }

    public ImageData? Get(string stepId)
    {
        return _store.TryGetValue(stepId, out var data) ? data : null;
    }

    public List<string> GetStepIds()
    {
        return _store.Keys.ToList();
    }

    public void Clear()
    {
        _store.Clear();
    }
}