using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify.Utilities;

public interface IDeidentifierHelper
{
    void Deidentify(NM1? nm1, string firstName, string lastName, string identifier);
    void Deidentify(N3? n3, string address1);
    void Deidentify(N3? n3, string address1, string address2);
    void Deidentify(N4? n4, string cityName);
    void Deidentify(
        PER per,
        string contactName,
        string phoneNumber,
        string phoneExtension,
        string emailAddress
    );
    void Deidentify(NTE? nte, string billingNoteText);
    void DeidentifyId(REF? refSy, string memberGroupPolicyNumber);
    void DeidentifyIdIfCouldBeSocialSecurityNumber(REF? refSy, string memberGroupPolicyNumber);
    void DeidentifyK3(IEnumerable<K3>? k3s, string fixedFormatInformation);
    void Deidentify(CLM clm);
}

public class DeidentifierHelper : IDeidentifierHelper
{
    private static readonly Random _random = new();

    public void Deidentify(NM1? nm1, string firstName, string lastName, string identifier)
    {
        if (nm1 is null)
            return;
        if (ShouldReplace(nm1.ResponseContactFirstName_04))
            nm1.ResponseContactFirstName_04 = firstName;
        if (ShouldReplace(nm1.ResponseContactLastorOrganizationName_03))
            nm1.ResponseContactLastorOrganizationName_03 = lastName;
        if (CouldBeSocialSecurityNumber(nm1.ResponseContactIdentifier_09))
            nm1.ResponseContactIdentifier_09 = identifier;
    }

    public void Deidentify(N3? n3, string address1)
    {
        if (n3 is null)
            return;
        if (ShouldReplace(n3.ResponseContactAddressLine_01))
            n3.ResponseContactAddressLine_01 = address1;
    }

    public void Deidentify(N3? n3, string address1, string address2)
    {
        if (n3 is null)
            return;
        if (ShouldReplace(n3.ResponseContactAddressLine_01))
            n3.ResponseContactAddressLine_01 = address1;
        if (ShouldReplace(n3.ResponseContactAddressLine_02))
            n3.ResponseContactAddressLine_02 = address2;
    }

    public void Deidentify(N4? n4, string cityName)
    {
        if (n4 is null)
            return;
        if (ShouldReplace(n4.AdditionalPatientInformationContactCityName_01))
            n4.AdditionalPatientInformationContactCityName_01 = cityName;
    }

    public void DeidentifyId(REF? @ref, string memberGroupPolicyNumber)
    {
        if (ShouldReplace(@ref?.MemberGrouporPolicyNumber_02))
            @ref!.MemberGrouporPolicyNumber_02 = memberGroupPolicyNumber;
    }

    public void DeidentifyIdIfCouldBeSocialSecurityNumber(
        REF? refSy,
        string memberGroupPolicyNumber
    )
    {
        if (refSy is null || string.IsNullOrEmpty(refSy.MemberGrouporPolicyNumber_02))
            return;

        if (
            refSy.ReferenceIdentificationQualifier_01 == "SY"
            || CouldBeSocialSecurityNumber(refSy.MemberGrouporPolicyNumber_02)
        )
            refSy.MemberGrouporPolicyNumber_02 = memberGroupPolicyNumber;
    }

    private static bool CouldBeSocialSecurityNumber(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || identifier.Length != 9)
            return false;
        if (!int.TryParse(identifier, out _))
            return false;
        return true;
    }

    public void Deidentify(CLM clm)
    {
        if (clm is null || string.IsNullOrEmpty(clm.PatientControlNumber_01))
            return;
        clm.PatientControlNumber_01 = GenerateRandomControlNumber();
    }

    public string GenerateRandomControlNumber()
    {
        return _random.NextInt64(100_000_000_000_000, 999_999_999_999_999).ToString();
    }

    public static bool ShouldReplace(string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    public static bool ShouldReplaceId(string value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    public void Deidentify(
        PER per,
        string contactName,
        string phoneNumber,
        string phoneExtension,
        string emailAddress
    )
    {
        if (per is null)
            return;
        if (ShouldReplace(per.ResponseContactName_02))
            per.ResponseContactName_02 = contactName;

        // Handle communication number 04
        if (ShouldReplace(per.ResponseContactCommunicationNumber_04))
        {
            per.ResponseContactCommunicationNumber_04 = per.CommunicationNumberQualifier_03 switch
            {
                "EM" => emailAddress,
                "EX" => phoneExtension,
                _ => phoneNumber
            };
        }

        // Handle communication number 06
        if (ShouldReplace(per.ResponseContactCommunicationNumber_06))
        {
            per.ResponseContactCommunicationNumber_06 = per.CommunicationNumberQualifier_05 switch
            {
                "EM" => emailAddress,
                "EX" => phoneExtension,
                _ => phoneNumber
            };
        }

        // Handle communication number 08
        if (ShouldReplace(per.ResponseContactCommunicationNumber_08))
        {
            per.ResponseContactCommunicationNumber_08 = per.CommunicationNumberQualifier_07 switch
            {
                "EM" => emailAddress,
                "EX" => phoneExtension,
                _ => phoneNumber
            };
        }
    }

    public void Deidentify(NTE? nte, string billingNoteText)
    {
        if (nte is null)
            return;
        if (ShouldReplace(nte.BillingNoteText_02))
            nte.BillingNoteText_02 = billingNoteText;
    }

    public void DeidentifyK3(IEnumerable<K3>? k3s, string fixedFormatInformation)
    {
        if (k3s is null || !k3s.Any())
            return;
        foreach (var k3 in k3s)
        {
            if (ShouldReplace(k3.FixedFormatInformation_01))
                k3.FixedFormatInformation_01 = fixedFormatInformation;
        }
    }
}
