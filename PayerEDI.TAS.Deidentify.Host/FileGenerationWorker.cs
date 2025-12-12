using System.Diagnostics;
using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.FileGeneration;
using PayerEDI.TAS.Deidentify.FileGeneration.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.Host;

/// <summary>
/// Background worker for generating test EDI files
/// </summary>
public class FileGenerationWorker : BackgroundService
{
    private readonly FileGenerationOptions _options;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<FileGenerationWorker> _logger;
    private readonly ShutdownManager _shutdownManager;

    public FileGenerationWorker(
        IServiceScopeFactory serviceScopeFactory,
        IOptions<FileGenerationOptions> fileGenerationOptions,
        IOptions<EDIDeidentificationOptions> deidentificationOptions,
        ILogger<FileGenerationWorker> logger,
        ShutdownManager shutdownManager
    )
    {
        ArgumentNullException.ThrowIfNull(serviceScopeFactory);
        ArgumentNullException.ThrowIfNull(fileGenerationOptions);
        ArgumentNullException.ThrowIfNull(deidentificationOptions);
        ArgumentNullException.ThrowIfNull(logger);
        if (string.IsNullOrWhiteSpace(deidentificationOptions.Value?.EdiFabricKey))
            throw new ArgumentException("The edi fabric key is not set");
        _options = fileGenerationOptions.Value;
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
        _shutdownManager = shutdownManager;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.ShouldGenerateTestData)
            return;

        var directoryToWriteTo = _options.DirectoryToWriteGeneratedFiles;

        if (string.IsNullOrWhiteSpace(directoryToWriteTo))
        {
            throw new ArgumentException(
                $"The {nameof(_options.DirectoryToWriteGeneratedFiles)} setting cannot be empty",
                nameof(_options)
            );
        }

        Start();
        if (_options.ShouldDeleteOutputDirectoryBeforeGeneratingFiles)
            DeleteFilesInDirectory(directoryToWriteTo);

        using var scope = _serviceScopeFactory.CreateScope();
        var fileGenerator = scope.ServiceProvider.GetRequiredService<IFileGenerator>();
        foreach (var transactionType in GetTransactionTypes(_options.TransactionTypeToGenerate))
            await GenerateFilesAsync(fileGenerator, directoryToWriteTo, transactionType);

        var deidentificationService =
            scope.ServiceProvider.GetRequiredService<IDeidentificationService>();
        await deidentificationService.ProcessFilesAsync(stoppingToken);

        Stop();
    }

    private IEnumerable<X12NTransactionType> GetTransactionTypes(X12NTransactionType transactionTypeToGenerate)
    {
        return transactionTypeToGenerate switch {
            X12NTransactionType.AllTransactions => [X12NTransactionType.DentalClaim, X12NTransactionType.ProfessionalClaim, X12NTransactionType.InstitutionalClaim, X12NTransactionType.Remittance ],
            _ => [transactionTypeToGenerate]
        };
    }

    private async Task GenerateFilesAsync(IFileGenerator fileGenerator, string directoryToWriteTo, X12NTransactionType transactionType)
    {
        for (int i = 0; i < _options.NumberOfFilesToGenerate; i++)
        {
            var outputFileName = FilenameGenerator.GenerateFileName(
                transactionType
            );
            if (File.Exists(outputFileName))
                throw new Exception($"File {outputFileName} already exists");
            using var outputStream = File.OpenWrite(
                Path.Combine(directoryToWriteTo, outputFileName)
            );
            _logger.LogInformation($"Writing to file {outputFileName}");
            await fileGenerator.GenerateFile(outputStream, transactionType);
            _logger.LogInformation($"Finished writing");
        }
    }

    private void DeleteFilesInDirectory(string directoryToWriteTo)
    {
        foreach (var file in Directory.GetFiles(directoryToWriteTo))
        {
            File.Delete(file);
        }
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
