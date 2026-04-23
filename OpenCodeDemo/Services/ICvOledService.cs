namespace OpenCodeDemo.Services;

public interface ICvOledService
{
    void Initialize();
    void InitializeWithLogPath(string logPath);
    void Dispose();
    IntPtr CreateProcess(string json);
    bool ReleaseProcess(IntPtr handle);
}
