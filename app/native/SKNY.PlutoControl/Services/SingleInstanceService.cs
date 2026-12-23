namespace SKNY.PlutoControl.Services;

public sealed class SingleInstanceService : IDisposable
{
    private const string BaseName = "Local\\SKNYLabs.SKNYPlutoControl";
    private readonly Mutex _mutex;
    private readonly EventWaitHandle _activationEvent;
    private readonly RegisteredWaitHandle? _registration;
    private readonly bool _ownsMutex;

    public SingleInstanceService()
    {
        _mutex = new Mutex(true, BaseName + ".Mutex", out _ownsMutex);
        _activationEvent = new EventWaitHandle(false, EventResetMode.AutoReset, BaseName + ".Activate");
        if (_ownsMutex)
            _registration = ThreadPool.RegisterWaitForSingleObject(_activationEvent, (_, _) => ActivationRequested?.Invoke(this, EventArgs.Empty), null, Timeout.Infinite, false);
    }

    public bool IsFirstInstance => _ownsMutex;
    public event EventHandler? ActivationRequested;
    public void SignalFirstInstance() => _activationEvent.Set();

    public void Dispose()
    {
        _registration?.Unregister(null);
        if (_ownsMutex)
        {
            try { _mutex.ReleaseMutex(); } catch (ApplicationException) { }
        }
        _activationEvent.Dispose();
        _mutex.Dispose();
    }
}
