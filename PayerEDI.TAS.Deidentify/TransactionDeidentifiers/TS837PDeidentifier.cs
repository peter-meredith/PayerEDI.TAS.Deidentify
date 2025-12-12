using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.TransactionDeidentifiers;

public class TS837P_Deidentifier : ITransactionDeidentifier<TS837PWrapper>
{
    protected readonly IDeidentifierHelper _dh;
    protected readonly TS837POptions _options;

    public TS837P_Deidentifier(
        IDeidentifierHelper deidentifierHelper,
        IOptions<EDIDeidentificationOptions> options
    )
    {
        _dh = deidentifierHelper;
        _options = options.Value.TS837P;
    }

    public async Task<SnipErrors?> Deidentifiy(TS837PWrapper ts837P)
    {
        var (isValid, error) = await ValidateTransaction(ts837P);
        if (!isValid)
            return error;

        ts837P.Transaction.Loop2000A.ForEach(loop2000A =>
        {
            DeidentifyLoop2000A(loop2000A);
        });

        return null;
    }

    protected virtual async Task<(bool isValid, SnipErrors? error)> ValidateTransaction(
        TS837PWrapper wrapper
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

    protected virtual void DeidentifyLoop2000A(Loop_2000A_837P loop2000A)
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

    protected virtual void DeidentifyLoop2000B(Loop_2000B_837P loop2000B)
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
        _dh.Deidentify(
            loop2010BA.PER_PropertyandCasualtySubscriberContactInformation,
            _options.PER_SubscriberContactName,
            _options.PER_SubscriberPhoneNumber,
            _options.PER_SubscriberPhoneExtension,
            _options.PER_SubscriberEmailAddress
        );
        loop2000B.Loop2000C.ForEach(loop2000C =>
        {
            DeidentifyLoop2000C(loop2000C);
        });
    }

    protected virtual void DeidentifyLoop2000C(Loop_2000C_837P loop2000C)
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
        _dh.Deidentify(
            loop2010CA.PER_PropertyandCasualtyPatientContactInformation,
            _options.PER_PatientContactName,
            _options.PER_PatientPhoneNumber,
            _options.PER_PatientPhoneExtension,
            _options.PER_PatientEmailAddress
        );
        loop2000C.Loop2300.ForEach(loop2300 =>
        {
            DeidentifyLoop2300(loop2300);
        });
    }

    protected virtual void DeidentifyLoop2300(Loop_2300_837P loop2300)
    {
        var loop2320 = loop2300.Loop2320;
        _dh.Deidentify(loop2300.CLM_ClaimInformation);
        _dh.Deidentify(loop2300.NTE_ClaimNote, _options.NTE_BillingNoteText);
        _dh.DeidentifyK3(loop2300.K3_FileInformation, _options.K3_FixedFormatInformation);

        var loop2310E = loop2300.AllNM1?.Loop2310E;
        _dh.Deidentify(
            loop2310E?.N3_AmbulancePick_LocationAddress,
            _options.N3_AmbulanceAddressLine1,
            _options.N3_AmbulanceAddressLine2
        );

        var loop2310F = loop2300.AllNM1?.Loop2310F;
        _dh.Deidentify(
            loop2310F?.N4_AmbulanceDrop_LocationCity_State_ZipCode,
            _options.N4_AmbulanceCityName
        );

        loop2300.Loop2320?.ForEach(loop2320 =>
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
            _dh.DeidentifyId(
                loop2330A?.REF_OtherSubscriberSecondaryIdentification,
                _options.REF_OtherSubscriberSocialSecurityNumber
            );
        });

        loop2300.Loop2400.ForEach(loop2400 =>
        {
            DeidentifyLoop2400(loop2400);
        });
    }

    protected virtual void DeidentifyLoop2400(Loop_2400_837P loop2400)
    {
        _dh.Deidentify(loop2400.AllNTE?.NTE_LineNote, _options.NTE_BillingNoteText);
        _dh.Deidentify(
            loop2400.AllNTE?.NTE_ThirdPartyOrganizationNotes,
            _options.NTE_BillingNoteText
        );
        _dh.DeidentifyK3(loop2400.K3_FileInformation, _options.K3_FixedFormatInformation);
        var loop2420G = loop2400.AllNM1?.Loop2420G;
        _dh.Deidentify(
            loop2420G?.N3_AmbulancePick_LocationAddress,
            _options.N3_AmbulanceAddressLine1,
            _options.N3_AmbulanceAddressLine2
        );
        var loop2420H = loop2400.AllNM1?.Loop2420H;
        _dh.Deidentify(
            loop2420H?.N4_AmbulanceDrop_LocationCity_State_ZipCode,
            _options.N4_AmbulanceCityName
        );
    }
}
