using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.TransactionDeidentifiers;

public class TS837I_Deidentifier : ITransactionDeidentifier<TS837IWrapper>
{
    private readonly IDeidentifierHelper _dh;
    private readonly TS837IOptions _options;

    public TS837I_Deidentifier(
        IDeidentifierHelper deidentifierHelper,
        IOptions<EDIDeidentificationOptions> options
    )
    {
        _dh = deidentifierHelper;
        _options = options.Value.TS837I;
    }

    public async Task<SnipErrors?> Deidentifiy(TS837IWrapper ts837I)
    {
        var (isValid, error) = await ValidateTransaction(ts837I);
        if (!isValid)
            return error;

        ts837I.Transaction.Loop2000A.ForEach(loop2000A =>
        {
            DeidentifyLoop2000A(loop2000A);
        });

        return null;
    }

    /// <summary>
    /// Validates the transaction and returns validation result
    /// </summary>
    /// <param name="wrapper">The 837I transaction wrapper</param>
    /// <returns>Tuple containing validation status and error details if invalid</returns>
    protected virtual async Task<(bool isValid, SnipErrors? error)> ValidateTransaction(
        TS837IWrapper wrapper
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
    protected virtual void DeidentifyLoop2000A(Loop_2000A_837I loop2000A)
    {
        loop2000A.Loop2000B.ForEach(loop2000B =>
        {
            DeidentifyLoop2000B(loop2000B);
        });
    }

    /// <summary>
    /// Deidentifies Loop 2000B - Subscriber Hierarchical Level
    /// Includes Loop 2010BA (Subscriber Name)
    /// </summary>
    protected virtual void DeidentifyLoop2000B(Loop_2000B_837I loop2000B)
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
    protected virtual void DeidentifyLoop2000C(Loop_2000C_837I loop2000C)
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
    /// Includes claim notes, K3 file information, service facility location,
    /// Loop 2320 (Other Subscriber Information with Loop 2330A), and Loop 2400 (Service Line)
    /// </summary>
    protected virtual void DeidentifyLoop2300(Loop_2300_837I loop2300)
    {
        _dh.Deidentify(loop2300.CLM_ClaimInformation);
        // Deidentify claim notes
        if (loop2300.AllNTE?.NTE_ClaimNote != null)
        {
            foreach (var nte in loop2300.AllNTE.NTE_ClaimNote)
            {
                _dh.Deidentify(nte, _options.NTE_BillingNoteText);
            }
        }
        _dh.Deidentify(loop2300.AllNTE?.NTE_BillingNote, _options.NTE_BillingNoteText);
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
    protected virtual void DeidentifyLoop2320(Loop_2320_837I loop2320)
    {
        var loop2330A = loop2320.AllNM1?.Loop2330A;
        _dh.Deidentify(
            loop2330A?.NM1_OtherSubscriberName,
            _options.NM1_OtherSubscriberFirstName,
            _options.NM1_OtherSubscriberLastName,
            _options.NM1_OtherSubscriberIdentifier
        );
        _dh.Deidentify(
            loop2330A?.N3_OtherSubscriberAddress,
            _options.N3_PatientAddressLine1,
            _options.N3_OtherSubscriberAddressLine2
        );
        _dh.Deidentify(
            loop2330A?.N4_OtherSubscriberCity_State_ZIPCode,
            _options.N4_OtherSubscriberCityName
        );

        // Deidentify all REF segments in the array
        if (loop2330A?.REF_OtherSubscriberSecondaryInformation != null)
        {
            foreach (var refSegment in loop2330A.REF_OtherSubscriberSecondaryInformation)
            {
                _dh.DeidentifyIdIfCouldBeSocialSecurityNumber(
                    refSegment,
                    _options.REF_OtherSubscriberSocialSecurityNumber
                );
            }
        }
    }

    /// <summary>
    /// Deidentifies Loop 2400 - Service Line Information
    /// Includes third party organization notes
    /// </summary>
    protected virtual void DeidentifyLoop2400(Loop_2400_837I loop2400)
    {
        _dh.Deidentify(loop2400.NTE_ThirdPartyOrganizationNotes, _options.NTE_BillingNoteText);
    }
}
