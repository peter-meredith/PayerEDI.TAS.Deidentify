using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.TransactionDeidentifiers;

/// <summary>
/// Deidentifier for 835 Health Care Claim Payment/Advice transactions.
/// </summary>
public class TS835Deidentifier : ITransactionDeidentifier<TS835Wrapper>
{
    private readonly IDeidentifierHelper _dh;
    private readonly TS835Options _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="TS835Deidentifier"/> class.
    /// </summary>
    /// <param name="deidentifierHelper">The deidentifier helper service</param>
    /// <param name="options">The deidentification configuration options</param>
    /// <exception cref="ArgumentNullException">Thrown when deidentifierHelper or options is null</exception>
    public TS835Deidentifier(
        IDeidentifierHelper deidentifierHelper,
        IOptions<EDIDeidentificationOptions> options
    )
    {
        _dh = deidentifierHelper ?? throw new ArgumentNullException(nameof(deidentifierHelper));
        _options = options?.Value.TS835 ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Deidentifies the TS835 transaction by removing or masking sensitive data.
    /// </summary>
    /// <param name="ts835">The wrapped TS835 transaction to deidentify</param>
    /// <returns>A task representing the asynchronous operation with any errors encountered, or null if successful</returns>
    public async Task<SnipErrors?> Deidentifiy(TS835Wrapper ts835)
    {
        var (isValid, error) = await ValidateTransaction(ts835);
        if (!isValid)
            return error;

        // Deidentify Loop 2000 (Provider Summary) and nested loops
        if (ts835.Transaction.Loop2000 is null)
            return null;
        foreach (var loop2000 in ts835.Transaction.Loop2000)
        {
            DeidentifyLoop2000(loop2000);
        }
        return null;
    }

    /// <summary>
    /// Deidentifies Loop 2000 (Provider Summary) including all claim payment loops.
    /// </summary>
    /// <param name="loop2000">The Loop 2000 to deidentify</param>
    protected virtual void DeidentifyLoop2000(Loop_2000_835 loop2000)
    {
        if (loop2000.Loop2100 != null)
        {
            foreach (var loop2100 in loop2000.Loop2100)
            {
                DeidentifyLoop2100(loop2100);
            }
        }
    }

    /// <summary>
    /// Deidentifies Loop 2100 (Claim Payment Information) including NM1 and REF segments.
    /// </summary>
    /// <param name="loop2100">The Loop 2100 to deidentify</param>
    protected virtual void DeidentifyLoop2100(Loop_2100_835 loop2100)
    {
        // Deidentify NM1 segments in AllNM1 group
        if (loop2100.AllNM1 != null)
        {
            // NM1 QC - Patient Name
            _dh.Deidentify(
                loop2100.AllNM1.NM1_PatientName,
                _options.NM1_PatientFirstName,
                _options.NM1_PatientLastName,
                _options.NM1_PatientIdentifier
            );
            // NM1 IL - Insured Name
            _dh.Deidentify(
                loop2100.AllNM1.NM1_InsuredName,
                _options.NM1_SubscriberFirstName,
                _options.NM1_SubscriberLastName,
                _options.NM1_SubscriberIdentifier
            );
            _dh.Deidentify(
                loop2100.AllNM1.NM1_CorrectedPatient_InsuredName,
                _options.NM1_CorrectedPatientInsuredFirstName,
                _options.NM1_CorrectedPatientInsuredLastName,
                _options.NM1_CorrectedPatientInsuredIdentifier
            );
            _dh.Deidentify(
                loop2100.AllNM1.NM1_OtherSubscriberName,
                _options.NM1_OtherSubscriberFirstName,
                _options.NM1_OtherSubscriberLastName,
                _options.NM1_OtherSubscriberIdentifier
            );
        }

        // Deidentify REF SY segments in AllREF group
        if (loop2100.AllREF?.REF_OtherClaimRelatedIdentification != null)
        {
            foreach (var refSegment in loop2100.AllREF.REF_OtherClaimRelatedIdentification)
            {
                // REF SY - Social Security Number
                if (refSegment.ReferenceIdentificationQualifier_01 == "SY")
                {
                    _dh.DeidentifyId(refSegment, _options.REF_SocialSecurityNumber);
                }
            }
        }
    }

    /// <summary>
    /// Validates the transaction and returns validation result.
    /// </summary>
    /// <param name="wrapper">The 835 transaction wrapper</param>
    /// <returns>Tuple containing validation status and error details if invalid</returns>
    protected virtual async Task<(bool isValid, SnipErrors? error)> ValidateTransaction(
        TS835Wrapper wrapper
    )
    {
        var (isValid, messageErrorContext) = await wrapper.Transaction.IsValidAsync();
        if (!isValid)
            return (
                false,
                new SnipErrors(
                    messageErrorContext.Flatten(),
                    SnipLevel.Two,
                    wrapper.Transaction.ST.TransactionSetControlNumber_02
                )
            );
        return (true, null);
    }
}
