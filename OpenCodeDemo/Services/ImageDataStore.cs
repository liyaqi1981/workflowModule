namespace OpenCodeDemo.Services;

public interface IImageDataStore
{
    void Store(string stepId, string stepType, ImageData? imageData);
    ImageData? Get(string stepId);
    List<string> GetStepIds();
    List<string> GetStepIdsByType(params string[] stepTypes);
    void Clear();
}

public class ImageDataStore : IImageDataStore
{
    private static readonly ImageDataStore _instance = new();
    private readonly Dictionary<string, ImageData> _store = new();
    private readonly Dictionary<string, string> _stepTypes = new();

    public static ImageDataStore Instance => _instance;

    public void Store(string stepId, string stepType, ImageData? imageData)
    {
        if (imageData != null)
        {
            _store[stepId] = imageData;
            _stepTypes[stepId] = stepType;
        }
        else
        {
            _store.Remove(stepId);
            _stepTypes.Remove(stepId);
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

    public List<string> GetStepIdsByType(params string[] stepTypes)
    {
        return _store.Keys.Where(key => _stepTypes.TryGetValue(key, out var type) && stepTypes.Contains(type)).ToList();
    }

    public void Clear()
    {
        _store.Clear();
        _stepTypes.Clear();
    }
}