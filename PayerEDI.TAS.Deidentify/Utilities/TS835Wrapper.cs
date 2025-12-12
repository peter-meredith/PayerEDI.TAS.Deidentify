using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify.Utilities;

/// <summary>
/// Wrapper class for TS835 (Health Care Claim Payment/Advice) transaction.
/// </summary>
/// <param name="Transaction">The 835 transaction to wrap</param>
public record TS835Wrapper(TS835 Transaction) { }
