using System;

namespace PayerEDI.TAS.Deidentify;

public class SnipErrors(IEnumerable<string> errorMessages, SnipLevel snipLevel, string? stControlNumber = null)
{
    public IEnumerable<string> ErrorMessages { get; init; } = errorMessages;
    public SnipLevel SnipLevel { get; init; } = snipLevel;
    public string? STControlNumber { get; init; } = stControlNumber;
}