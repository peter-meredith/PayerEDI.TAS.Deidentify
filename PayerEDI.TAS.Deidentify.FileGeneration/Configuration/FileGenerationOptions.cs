using System;

namespace PayerEDI.TAS.Deidentify.FileGeneration.Configuration;

public class FileGenerationOptions
{
    public string? DirectoryToWriteGeneratedFiles { get; set; }
    public bool ShouldGenerateTestData { get; set; } = false;
    public bool ShouldDeleteOutputDirectoryBeforeGeneratingFiles { get; set; } = true;
    public int NumberOfFilesToGenerate { get; set; } = 100;
    public int MinNumberOfTransactionsPerFile { get; set; } = 1;
    public int MaxNumberOfTransactionsPerFile { get; set; } = 50;
    public X12NTransactionType TransactionTypeToGenerate { get; set; } =
        X12NTransactionType.ProfessionalClaim;
}
