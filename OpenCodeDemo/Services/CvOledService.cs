using OpenCodeDemo.Native;

namespace OpenCodeDemo.Services;

public class CvOledService : ICvOledService, IDisposable
{
    private bool _isInitialized;
    private bool _disposed;

    public CvOledService()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (_isInitialized) return;
        CvOledWrapper.CvOledInit();
        _isInitialized = true;
    }

    public void InitializeWithLogPath(string logPath)
    {
        if (_isInitialized) return;
        CvOledWrapper.CvOledInitWithLogPath(logPath);
        _isInitialized = true;
    }

    public void Dispose()
    {
        if (_disposed) return;
        if (_isInitialized)
        {
            CvOledWrapper.CvOledRealse();
            _isInitialized = false;
        }
        _disposed = true;
    }

    public IntPtr CreateProcess(string json)
    {
        return CvOledWrapper.CvOledProcessCreate(json);
    }

    public bool ReleaseProcess(IntPtr handle)
    {
        return CvOledWrapper.cvOledProcessRelease(handle);
    }
}
