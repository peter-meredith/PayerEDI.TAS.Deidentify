using System;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

public enum X12NTransactionType
{
    ProfessionalClaim,
    InstitutionalClaim,
    DentalClaim,
    Remittance,
    AllTransactions
}
