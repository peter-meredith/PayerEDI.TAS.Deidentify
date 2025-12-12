using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.Host;

/// <summary>
/// Service interface for deidentifying EDI files by processing files from an input directory
/// and writing deidentified results to an output directory.
/// </summary>
public interface IDeidentificationService
{
    /// <summary>
    /// Processes EDI files from the configured input directory, deidentifies them,
    /// and writes the results to the configured output directory.
    /// </summary>
    /// <param name="stoppingToken">Cancellation token to stop the deidentification process.</param>
    /// <returns>A task representing the asynchronous deidentification operation.</returns>
    Task ProcessFilesAsync(CancellationToken stoppingToken);
}

/// <summary>
/// Service implementation for deidentifying EDI files by processing files from an input directory
/// and writing deidentified results to an output directory.
/// </summary>
public class DeidentificationService : IDeidentificationService
{
    private readonly ILogger<DeidentificationService> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly EDIDeidentificationHostOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeidentificationService"/> class.
    /// </summary>
    /// <param name="logger">Logger for recording deidentification progress and errors.</param>
    /// <param name="serviceScopeFactory">Factory for creating service scopes to resolve scoped dependencies.</param>
    /// <param name="options">Configuration options for deidentification host behavior.</param>
    /// <exception cref="ArgumentNullException">Thrown when any required parameter is null.</exception>
    public DeidentificationService(
        ILogger<DeidentificationService> logger,
        IServiceScopeFactory serviceScopeFactory,
        IOptions<EDIDeidentificationHostOptions> options
    )
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(serviceScopeFactory);
        ArgumentNullException.ThrowIfNull(options?.Value);

        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
        _options = options.Value;
    }

    /// <summary>
    /// Processes EDI files from the configured input directory, deidentifies them,
    /// and writes the results to the configured output directory.
    /// </summary>
    /// <param name="stoppingToken">Cancellation token to stop the deidentification process.</param>
    /// <returns>A task representing the asynchronous deidentification operation.</returns>
    /// <exception cref="ArgumentException">Thrown when required directory configuration is missing.</exception>
    public async Task ProcessFilesAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Deidentification service starting");
        if (!_options.ShouldDeidentifyFiles)
        {
            _logger.LogInformation("Not configured to deidentify files, exiting");
            return;
        }

        var directoryToReadFrom = _options.DirectoryToReadFileWithPHIFrom;
        var directoryToWriteTo = _options.DirectoryToWriteDeidentifiedFilesTo;

        if (string.IsNullOrWhiteSpace(directoryToReadFrom))
        {
            throw new ArgumentException(
                $"The {nameof(_options.DirectoryToReadFileWithPHIFrom)} setting cannot be empty",
                nameof(_options)
            );
        }
        if (string.IsNullOrWhiteSpace(directoryToWriteTo))
        {
            throw new ArgumentException(
                $"The {nameof(_options.DirectoryToWriteDeidentifiedFilesTo)} setting cannot be empty",
                nameof(_options)
            );
        }

        if (_options.ShouldDeleteOutputDirectoryBeforeDeidentifying)
            DeleteFilesInDirectory(directoryToWriteTo);

        using var scope = _serviceScopeFactory.CreateScope();
        var ediFileDeidentifier = scope.ServiceProvider.GetRequiredService<IEDIFileDeidentifier>();

        foreach (var inputFileName in Directory.EnumerateFiles(directoryToReadFrom))
        {
            stoppingToken.ThrowIfCancellationRequested();
            _logger.LogInformation($"Reading {inputFileName}");
            using var inputStream = File.Open(inputFileName, FileMode.Open);

            var outputFileName = Path.Combine(directoryToWriteTo, Path.GetFileName(inputFileName));
            using var outputStream = File.Open(outputFileName, FileMode.CreateNew);

            var errors = ediFileDeidentifier.Deidentify(
                inputStream: inputStream,
                outputStream: outputStream,
                stoppingToken
            );
            bool firstError = false;

            await foreach (var error in errors)
            {
                if (firstError)
                {
                    _logger.LogError(
                        $"File {Path.GetFileName(inputFileName)} had the following errors"
                    );
                    firstError = false;
                }

                foreach (var errorMessage in error.ErrorMessages)
                {
                    if (error.STControlNumber is null)
                        _logger.LogError($"Snip Level: {error.SnipLevel} Error: {errorMessage}");
                    else
                        _logger.LogError(
                            $"Snip Level: {error.SnipLevel} ST Control Number: {error.STControlNumber} Error: {errorMessage}"
                        );
                }
            }
        }

        _logger.LogInformation("Deidentification finished");
    }

    /// <summary>
    /// Deletes all files in the specified directory.
    /// </summary>
    /// <param name="directoryToWriteTo">Directory path from which to delete all files.</param>
    private void DeleteFilesInDirectory(string directoryToWriteTo)
    {
        foreach (var file in Directory.GetFiles(directoryToWriteTo))
        {
            File.Delete(file);
        }
    }
}
