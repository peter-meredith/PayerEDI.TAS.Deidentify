using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using PayerEDI.TAS.Deidentify.TransactionDeidentifiers;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify;

/// <summary>
/// Deidentifier for 837 Dental (837D) transactions.
/// Removes or replaces sensitive patient and provider information from dental claim transactions.
/// </summary>
public class TS837D_Deidentifier : ITransactionDeidentifier<TS837DWrapper>
{
    private readonly IDeidentifierHelper _dh;
    private readonly TS837DOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="TS837D_Deidentifier"/> class.
    /// </summary>
    /// <param name="deidentifierHelper">Helper for deidentifying common EDI segments.</param>
    /// <param name="options">Configuration options for EDI deidentification.</param>
    /// <exception cref="ArgumentNullException">Thrown when deidentifierHelper or options is null.</exception>
    public TS837D_Deidentifier(
        IDeidentifierHelper deidentifierHelper,
        IOptions<EDIDeidentificationOptions> options
    )
    {
        ArgumentNullException.ThrowIfNull(deidentifierHelper);
        ArgumentNullException.ThrowIfNull(options);
        _dh = deidentifierHelper;
        _options = options.Value.TS837D;
    }

    /// <summary>
    /// Deidentifies a 837D transaction by removing sensitive information.
    /// </summary>
    /// <param name="transaction">The 837D transaction wrapper to deidentify.</param>
    /// <returns>A task that represents the asynchronous operation, containing any errors encountered during deidentification.</returns>
    public async Task<SnipErrors?> Deidentifiy(TS837DWrapper transaction)
    {
        var (isValid, error) = await ValidateTransaction(transaction);
        if (!isValid)
            return error;

        transaction.Transaction.Loop2000A.ForEach(loop2000A =>
        {
            DeidentifyLoop2000A(loop2000A);
        });

        return null;
    }

    /// <summary>
    /// Validates the transaction and returns validation result
    /// </summary>
    /// <param name="wrapper">The 837D transaction wrapper</param>
    /// <returns>Tuple containing validation status and error details if invalid</returns>
    protected virtual async Task<(bool isValid, SnipErrors? error)> ValidateTransaction(
        TS837DWrapper wrapper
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

    /// <summary>
    /// Deidentifies Loop 2000A - Billing Provider Hierarchical Level
    /// </summary>
    protected virtual void DeidentifyLoop2000A(Loop_2000A_837D loop2000A)
    {
        _dh.DeidentifyIdIfCouldBeSocialSecurityNumber(
            loop2000A.AllNM1?.Loop2010AA?.AllREF?.REF_BillingProviderTaxIdentification,
            _options.REF_SY_BillingProviderSocialSecurityNumber
        );
        loop2000A.Loop2000B.ForEach(loop2000B =>
        {
            DeidentifyLoop2000B(loop2000B);
        });
    }

    /// <summary>
    /// Deidentifies Loop 2000B - Subscriber Hierarchical Level
    /// Includes Loop 2010BA (Subscriber Name)
    /// </summary>
    protected virtual void DeidentifyLoop2000B(Loop_2000B_837D loop2000B)
    {
        var loop2010BA = loop2000B.AllNM1.Loop2010BA;
        _dh.Deidentify(
            loop2010BA.NM1_SubscriberName,
            _options.NM1_SubscriberFirstName,
            _options.NM1_SubscriberLastName,
            _options.NM1_SubscriberIdentifier
        );
        _dh.Deidentify(
            loop2010BA.N3_SubscriberAddress,
            _options.N3_SubscriberAddressLine1,
            _options.N3_SubscriberAddressLine2
        );
        _dh.Deidentify(loop2010BA.N4_SubscriberCity_State_ZIPCode, _options.N4_SubscriberCityName);

        // Deidentify all REF segments in Loop 2010BA
        _dh.DeidentifyId(
            loop2010BA.AllREF?.REF_SubscriberSecondaryIdentification,
            _options.REF_SubscriberSocialSecurityNumber
        );
        _dh.DeidentifyId(
            loop2010BA.AllREF?.REF_PropertyandCasualtyClaimNumber,
            _options.REF_SubscriberPropertyandCasualtyClaimNumber
        );

        loop2000B.Loop2000C.ForEach(loop2000C =>
        {
            DeidentifyLoop2000C(loop2000C);
        });
    }

    /// <summary>
    /// Deidentifies Loop 2000C - Patient Hierarchical Level
    /// Includes Loop 2010CA (Patient Name)
    /// </summary>
    protected virtual void DeidentifyLoop2000C(Loop_2000C_837D loop2000C)
    {
        var loop2010CA = loop2000C.Loop2010CA;
        _dh.Deidentify(
            loop2010CA.NM1_PatientName,
            _options.NM1_PatientFirstName,
            _options.NM1_PatientLastName,
            _options.NM1_PatientIdentifier
        );
        _dh.Deidentify(
            loop2010CA.N3_PatientAddress,
            _options.N3_PatientAddressLine1,
            _options.N3_PatientAddressLine2
        );
        _dh.Deidentify(loop2010CA.N4_PatientCity_State_ZIPCode, _options.N4_PatientCityName);

        // Deidentify all REF segments in Loop 2010CA
        _dh.DeidentifyId(
            loop2010CA.AllREF?.REF_PropertyandCasualtyPatientIdentifier,
            _options.REF_PatientPropertyandCasualtyIdentifier
        );
        _dh.DeidentifyId(
            loop2010CA.AllREF?.REF_PropertyandCasualtyClaimNumber,
            _options.REF_PatientPropertyandCasualtyClaimNumber
        );

        loop2000C.Loop2300.ForEach(loop2300 =>
        {
            DeidentifyLoop2300(loop2300);
        });
    }

    /// <summary>
    /// Deidentifies Loop 2300 - Claim Information
    /// Includes NTE segments, Loop 2320 (Other Subscriber Information), and Loop 2400 (Service Line)
    /// </summary>
    protected virtual void DeidentifyLoop2300(Loop_2300_837D loop2300)
    {
        // Deidentify NTE segments in Loop 2300
        if (loop2300.NTE_ClaimNote != null)
        {
            foreach (var nte in loop2300.NTE_ClaimNote)
                _dh.Deidentify(nte, _options.NTE_BillingNoteText);
        }

        // Deidentify K3 segments in Loop 2300
        _dh.DeidentifyK3(loop2300.K3_FileInformation, _options.K3_FixedFormatInformation);

        // Deidentify other subscriber information
        loop2300.Loop2320?.ForEach(loop2320 =>
        {
            DeidentifyLoop2320(loop2320);
        });

        loop2300.Loop2400.ForEach(loop2400 =>
        {
            DeidentifyLoop2400(loop2400);
        });
    }

    /// <summary>
    /// Deidentifies Loop 2320 - Other Subscriber Information
    /// Includes Loop 2330A (Other Subscriber Name)
    /// </summary>
    protected virtual void DeidentifyLoop2320(Loop_2320_837D loop2320)
    {
        var loop2330A = loop2320.AllNM1?.Loop2330A;
        if (loop2330A != null)
        {
            _dh.Deidentify(
                loop2330A.NM1_OtherSubscriberName,
                _options.NM1_OtherSubscriberFirstName,
                _options.NM1_OtherSubscriberLastName,
                _options.NM1_OtherSubscriberIdentifier
            );
            _dh.Deidentify(
                loop2330A.N3_OtherSubscriberAddress,
                _options.N3_PatientAddressLine1,
                _options.N3_OtherSubscriberAddressLine2
            );
            _dh.Deidentify(
                loop2330A.N4_OtherSubscriberCity_State_ZipCode,
                _options.N4_OtherSubscriberCityName
            );
        }
    }

    /// <summary>
    /// Deidentifies Loop 2400 - Service Line Information
    /// Includes K3 segments
    /// </summary>
    protected virtual void DeidentifyLoop2400(Loop_2400_837D loop2400)
    {
        // Deidentify K3 segments in Loop 2400
        _dh.DeidentifyK3(loop2400.K3_FileInformation, _options.K3_FixedFormatInformation);
    }
}
