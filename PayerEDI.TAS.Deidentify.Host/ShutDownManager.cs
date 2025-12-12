using Microsoft.Extensions.Hosting;

/// <summary>
/// This class only exists because I have two background workers
/// (FileGeneration and Deidentifier) in
/// the solution.  Normally console apps with background workers
/// don't exit, but that's annoying, so I have the background
/// workers stop the application when they're done, but since
/// I have two background workers that may or may not each run
/// I have to coordinate the start and stop of each worker
/// so I know when both have stopped and the application can be
/// safely stopped
/// </summary>

public class ShutdownManager
{
    private IHostApplicationLifetime _appLifetime;
    private List<object> _startedWorkers = new List<object>();

    public ShutdownManager(IHostApplicationLifetime appLifetime)
    {
        _appLifetime = appLifetime;
    }

    public void RegisterStart(object worker)
    {
        if (_startedWorkers.Contains(worker))
            return;
        lock (_startedWorkers)
        {
            if (_startedWorkers.Contains(worker))
                return;
            _startedWorkers.Add(worker);
        }
    }

    public void RegisterStop(object worker)
    {
        if (!_startedWorkers.Contains(worker))
            return;
        lock (_startedWorkers)
        {
            if (!_startedWorkers.Contains(worker))
                return;
            _startedWorkers.Remove(worker);
        }

        if (!_startedWorkers.Any())
            _appLifetime.StopApplication();
    }
}
