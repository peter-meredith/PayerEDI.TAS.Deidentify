using System;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

public static class FilenameGenerator
{
    private static string Now = DateTime.Now.ToString("yyyyMMdd hhmmss");
    private static int nextFileIndex = 0;
    private static readonly Random _random = new();

    private static readonly HashSet<string> NatoPhoneticAlphabet =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Alfa",
            "Bravo",
            "Charlie",
            "Delta",
            "Echo",
            "Foxtrot",
            "Golf",
            "Hotel",
            "India",
            "Juliett",
            "Kilo",
            "Lima",
            "Mike",
            "November",
            "Oscar",
            "Papa",
            "Quebec",
            "Romeo",
            "Sierra",
            "Tango",
            "Uniform",
            "Victor",
            "Whiskey",
            "Xray",
            "Yankee",
            "Zulu"
        };

    public static string GenerateFileName(X12NTransactionType transactionType)
    {
        return $"{GetRandomWord()} {GetRandomWord()} {++nextFileIndex} {Now}.{GetExtension(transactionType)} ";
    }

    private static string GetExtension(X12NTransactionType transactionType)
    {
        return transactionType switch
        {
            X12NTransactionType.ProfessionalClaim => "837p",
            X12NTransactionType.InstitutionalClaim => "837i",
            X12NTransactionType.DentalClaim => "837d",
            X12NTransactionType.Remittance => "835",
            _ => "edi"
        };
    }

    private static string GetRandomWord()
    {
        return NatoPhoneticAlphabet.ElementAt(_random.Next(26));
    }
}
