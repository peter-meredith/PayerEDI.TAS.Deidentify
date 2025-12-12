using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PayerEDI.TAS.Deidentify.Host;

/// <summary>
/// Background service worker that executes the deidentification service and manages application lifetime.
/// </summary>
public class DeidentificationWorker : BackgroundService
{
    private readonly ILogger<DeidentificationWorker> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ShutdownManager _shutdownManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeidentificationWorker"/> class.
    /// </summary>
    /// <param name="appLifetime">Application lifetime manager to control shutdown.</param>
    /// <param name="logger">Logger for recording worker lifecycle events.</param>
    /// <param name="serviceScopeFactory">Factory for creating service scopes to resolve scoped dependencies.</param>
    /// <exception cref="ArgumentNullException">Thrown when any required parameter is null.</exception>
    public DeidentificationWorker(
        ILogger<DeidentificationWorker> logger,
        IServiceScopeFactory serviceScopeFactory,
        ShutdownManager shutdownManager
    )
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(serviceScopeFactory);

        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
        _shutdownManager = shutdownManager;
    }

    /// <summary>
    /// Executes the deidentification worker, delegates to the deidentification service,
    /// and manages application shutdown.
    /// </summary>
    /// <param name="stoppingToken">Cancellation token to stop the worker.</param>
    /// <returns>A task representing the asynchronous worker operation.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Deidentification worker starting up");
        Start();

        using var scope = _serviceScopeFactory.CreateScope();
        var deidentificationService =
            scope.ServiceProvider.GetRequiredService<IDeidentificationService>();

        await deidentificationService.ProcessFilesAsync(stoppingToken);

        _logger.LogInformation("Deidentification worker finished, exiting");
        Stop();
    }

    private void Start()
    {
        if (_shutdownManager != null)
            _shutdownManager.RegisterStart(this);
    }

    private void Stop()
    {
        if (_shutdownManager != null)
            _shutdownManager.RegisterStop(this);
    }
}
