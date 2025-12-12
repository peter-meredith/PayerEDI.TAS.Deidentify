# PayerEDI.TAS.Deidentify Integration Guide

This guide explains how to integrate the PayerEDI.TAS.Deidentify project and its test project into your existing solution.

## Overview

The PayerEDI.TAS.Deidentify solution provides EDI (Electronic Data Interchange) file deidentification and generation capabilities for healthcare transaction sets (835, 837D, 837I, 837P).

## Core Projects

-   **PayerEDI.TAS.Deidentify** - Core library for EDI deidentification
-   **PayerEDI.TAS.Deidentify.Tests** - Unit tests for the core library

## Supporting projects I created that aren't necessary for deployment

-   **PayerEDI.TAS.Deidentify.FileGeneration** - Generates 837i, 837p, 837d, and 835 files with all the segments that would need deidentifying, for testing purposes
-   **PayerEDI.TAS.Deidentify.Host** - Program.cs is where the service locator is configured for DI. There are also two background workers here, one for file generation and one for file deidentification

## Integration Steps

-   **Create a host project** - This will be the code that calls the deidentification library. It could be a AWS background worker, lambda, whatever is best.
-   **Figure out how the EDI Fabric Key will be stored and retrieved** - Doug or one of the other tenured developers can provide guidance on this, if he hasn't already. In my host project I stored it in the user secrets, but allowed for it to be stored in the appsettings too. The EDIFabricKey is being passed to the deidentifier in its options currently. I don't know if you'll need to modify that and set the key elsewhere, like the host project.

    Currently the EDI Fabric Key is being set in the constructor of the[EDIFileDeidentifier class](../PayerEDI.TAS.Deidentify/EDIFileDeidentifier.cs). It doesn't have to be. You could move that call to your host project if its more convenient. I didn't want the host project to be dependent on the EDIFabric library (not that it't that big a deal if it is, I just tried to make this library as simple as I could to integrate).

-   **Your code will need to provide the replacement values in the configuration** - There is a configuration object, [EDIDeidentificationOptions](../PayerEDI.TAS.Deidentify/Configuration/EDIDeidentificationOptions.cs), that is used to retrieve the values from configuration. You can just copy the values from my [appsettings.json](appsettings.json) file. Everything in, and including, "EDIDeidentification" is what you want. Each element that gets replaced in a file has its own value in the configuration, so if any distinct element needs to be changed we can do that without code changes.
-   **Wire up the configuration** Here's the bare bones of what will need to be added for configuration. This will load the configuration from appsettings or environment variables, add it to the service locator, and validate it at the same time. The validation will throw a runtime exception if any of the configuration values are missing.

```c#
builder.Services
    .AddOptions<EDIDeidentificationOptions>()
    .Bind(builder.Configuration.GetSection("EDIDeidentification"))
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

-   **Wire up the service locator** - Here's the barebones dependency injection configuration for the libary. If you look in my [Program.cs](Program.cs) you'll see a bit more to support my host project, but this is the basic configuration needed:

```c#
builder.Services
    .AddScoped<IEDIFileDeidentifier, EDIFileDeidentifier>()
    .AddScoped<IX12NWriterBuilder, X12NWriterBuilder>()
    .AddScoped<IX12NReaderBuilder, X12NReaderBuilder>()
    .AddScoped<IEdiItemReader, EdiItemReader>()
    .AddScoped<ITransactionProcessor, TransactionProcessor>()
    .AddScoped<IDeidentifierHelper, DeidentifierHelper>()
    .AddScoped<ITransactionDeidentifier<TS837PWrapper>, TS837P_Deidentifier>()
    .AddScoped<ITransactionDeidentifier<TS837IWrapper>, TS837I_Deidentifier>()
    .AddScoped<ITransactionDeidentifier<TS837DWrapper>, TS837D_Deidentifier>()
    .AddScoped<ITransactionDeidentifier<TS835Wrapper>, TS835Deidentifier>();
```

-   **Feed files to the deidentifier** - Your code will need to feed file input and output streams to the deidentifier and handle the snip validation errors that are returned, if any. You can see how I did that in [the ProcessFilesAsync method in DeidentificationService](DeidentificationService.cs). Here's the important part, along with the class definition for the errors object that is returned:

```c#
    var errors = ediFileDeidentifier.Deidentify(
        inputStream: inputStream,
        outputStream: outputStream,
        stoppingToken
    );
    bool firstError = false;

    await foreach (var error in errors)
    {
        // The acceptance tests say:
        // The transaction that was bypassed will be
        // noted in the process logs to include the transaction
        // number ST02
    }
```

```c#
    public class SnipErrors(IEnumerable<string> errorMessages, SnipLevel snipLevel, string? stControlNumber = null)
    {
        public IEnumerable<string> ErrorMessages { get; init; } = errorMessages;
        public SnipLevel SnipLevel { get; init; } = snipLevel;
        public string? STControlNumber { get; init; } = stControlNumber;
    }
```

## Post integration

If there are major changes that need to be made to the library I'd be happy to make them, but any minor changes would be easier for you to make than for us to go through this whole hand off process again, since we aren't both working in git.

To facilitate your changes I've added documentation for the libary in a [README.md](../PayerEDI.TAS.Deidentify/README.md) in that project.

## The test data

The file generation project can create test files for each transaction type. It can be configured to create a set number of files per transaction type and a random number of transactions per file. Each file and transaction contains all the data elements that would be replaced by this project, but not much more. Data elements that do not need replacing will typically either be set 'SAFE TEXT'. Data elements that DO need replacing will be set to either 'UNSAFE TEXT' or '123456789' (indicating a ssn). Here's an example:

```
NTE*ADD*UNSAFE TEXT
HI*ABK>J189
HI*ABJ>J189
SBR*S*18
OI***Y***Y
NM1*IL*1*UNSAFE TEXT*UNSAFE TEXT****MI*123456789
N3*UNSAFE TEXT
N4*UNSAFE TEXT*VA*12345
REF*SY*UNSAFE TEXT
NM1*PR*2*SAFE TEXT*****PI*SAFE TEXT
```

This makes verifying the deidentification works easy since you just need to search for 'UNSAFE TEXT' or '123456789'. If both aren't present then the data elements were at the least removed. Verifying they were replaced properly would require more extensive investigation.

Currently there are a number of test files in the Host project's incoming directory. The file extension indicates the transaction type (.837p, etc).

### EdiFabric License Key

Here are the different ways my host project supports adding the EDIFabricKey, in case any are of use to you:

#### 1. User Secrets (Recommended for Development)

```powershell
cd PayerEDI.TAS.Deidentify.Host
dotnet user-secrets init
dotnet user-secrets set "Secrets:EdiFabricKey" "your-license-key-here"
```

#### 2. appsettings.json

```json
{
	"EDIDeidentification": {
		"EdiFabricKey": "You could add the key here",
}
```

#### 3. Environment Variables

I don't have example code of how to do this, but it is possible if you need to

## Project Dependencies

```
PayerEDI.TAS.Deidentify (Core Library)
    │
    ├── PayerEDI.TAS.Deidentify.FileGeneration
    │   └── References: Core Library
    │
    ├── PayerEDI.TAS.Deidentify.Host
    │   ├── References: Core Library
    │   └── References: FileGeneration
    │
    └── PayerEDI.TAS.Deidentify.Tests
        └── References: Core Library
```

## Supported Transaction Types

-   **835** - Health Care Claim Payment/Advice
-   **837D** - Dental Claim
-   **837I** - Institutional Claim
-   **837P** - Professional Claim

## Nuget packages

All the nuget packages required should restore, but just in case here's the commands to add them:

```powershell
# PayerEDI.TAS.Deidentify
dotnet add PayerEDI.TAS.Deidentify/PayerEDI.TAS.Deidentify.csproj package EdiFabric --version 10.7.5
dotnet add PayerEDI.TAS.Deidentify/PayerEDI.TAS.Deidentify.csproj package EdiFabric.Templates.Hipaa --version 2.7.6
dotnet add PayerEDI.TAS.Deidentify/PayerEDI.TAS.Deidentify.csproj package Microsoft.Extensions.Logging --version 9.0.0

# PayerEDI.TAS.Deidentify.FileGeneration
dotnet add PayerEDI.TAS.Deidentify.FileGeneration/PayerEDI.TAS.Deidentify.FileGeneration.csproj package Microsoft.Extensions.Logging --version 9.0.0
dotnet add PayerEDI.TAS.Deidentify.FileGeneration/PayerEDI.TAS.Deidentify.FileGeneration.csproj package Microsoft.Extensions.Options.ConfigurationExtensions --version 9.0.0

# PayerEDI.TAS.Deidentify.Host
dotnet add PayerEDI.TAS.Deidentify.Host/PayerEDI.TAS.Deidentify.Host.csproj package Microsoft.Extensions.Configuration.Json --version 9.0.0
dotnet add PayerEDI.TAS.Deidentify.Host/PayerEDI.TAS.Deidentify.Host.csproj package Microsoft.Extensions.DependencyInjection --version 9.0.0
dotnet add PayerEDI.TAS.Deidentify.Host/PayerEDI.TAS.Deidentify.Host.csproj package Microsoft.Extensions.Hosting --version 9.0.0
dotnet add PayerEDI.TAS.Deidentify.Host/PayerEDI.TAS.Deidentify.Host.csproj package Microsoft.Extensions.Options.DataAnnotations --version 10.0.1

# PayerEDI.TAS.Deidentify.Tests
dotnet add PayerEDI.TAS.Deidentify.Tests/PayerEDI.TAS.Deidentify.Tests.csproj package FluentAssertions --version 8.8.0
dotnet add PayerEDI.TAS.Deidentify.Tests/PayerEDI.TAS.Deidentify.Tests.csproj package Moq --version 4.20.72
dotnet add PayerEDI.TAS.Deidentify.Tests/PayerEDI.TAS.Deidentify.Tests.csproj package MSTest --version 4.0.1
```
