using PayerEDI.TAS.Deidentify;
using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.FileGeneration;
using PayerEDI.TAS.Deidentify.FileGeneration.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using PayerEDI.TAS.Deidentify.Host;
using PayerEDI.TAS.Deidentify.TransactionDeidentifiers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddUserSecrets<Program>()
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.json",
        optional: true,
        reloadOnChange: true
    );

var ediFabricKey = builder.Configuration.GetSection(nameof(Secrets)).Get<Secrets>()?.EdiFabricKey;

builder.Services.Configure<EDIDeidentificationHostOptions>(
    builder.Configuration.GetSection("EDIDeidentifierHost")
);

builder.Services
    .AddOptions<EDIDeidentificationOptions>()
    .Bind(builder.Configuration.GetSection("EDIDeidentification"))
    .Configure(options =>
    {
        if (!string.IsNullOrEmpty(ediFabricKey))
            options.EdiFabricKey = ediFabricKey;
        if (string.IsNullOrEmpty(options.EdiFabricKey))
            throw new Exception(
                "EdiFabricKey is not configure in either the secrets or the appsettings.json"
            );
    })
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.Configure<FileGenerationOptions>(
    builder.Configuration.GetSection("FileGenerationOptions")
);

builder.Services
    .AddScoped<IEDIFileDeidentifier, EDIFileDeidentifier>()
    .AddScoped<IDeidentificationService, DeidentificationService>()
    .AddHostedService<FileGenerationWorker>()
    .AddHostedService<DeidentificationWorker>()
    .AddScoped<IX12NWriterBuilder, X12NWriterBuilder>()
    .AddScoped<IX12NReaderBuilder, X12NReaderBuilder>()
    .AddScoped<IEdiItemReader, EdiItemReader>()
    .AddScoped<ITransactionProcessor, TransactionProcessor>()
    .AddScoped<IDeidentifierHelper, DeidentifierHelper>()
    .AddScoped<ITransactionDeidentifier<TS837PWrapper>, TS837P_Deidentifier>()
    .AddScoped<ITransactionDeidentifier<TS837IWrapper>, TS837I_Deidentifier>()
    .AddScoped<ITransactionDeidentifier<TS837DWrapper>, TS837D_Deidentifier>()
    .AddScoped<ITransactionDeidentifier<TS835Wrapper>, TS835Deidentifier>()
    .AddScoped<IFileGenerator, FileGenerator>()
    .AddSingleton<ShutdownManager>();

var host = builder.Build();
host.Run();
