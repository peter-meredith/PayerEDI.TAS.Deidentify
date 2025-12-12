using System.Reflection.Metadata;
using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

public class TransactionGenerator
{
    private static Random _random = new();

    protected static T? Random<T>(T value, int chance)
        where T : class
    {
        return _random.Next(100) < chance ? value : null;
    }

    protected static T Random<T>(IEnumerable<T> values)
    {
        var count = values.Count();
        var index = _random.Next(0, count);
        var result = values.ElementAt(index);
        return result;
    }

    protected static T CreateN3<T>(
        string address1 = Constants.UNSAFE_TEXT,
        string address2 = Constants.UNSAFE_TEXT
    )
        where T : N3, new()
    {
        return new T
        {
            ResponseContactAddressLine_01 = address1,
            ResponseContactAddressLine_02 = Random(address2, 20)
        };
    }

    protected static T CreateN4<T>(
        string city = Constants.UNSAFE_TEXT,
        string state = "VA",
        string postalCode = "12345"
    )
        where T : N4, new()
    {
        return new T
        {
            AdditionalPatientInformationContactCityName_01 = city,
            AdditionalPatientInformationContactStateCode_02 = state,
            AdditionalPatientInformationContactPostalZoneorZIPCode_03 = postalCode
        };
    }

    protected static T CreateRef<T>(
        string qualifier = "SY",
        string code = Constants.UNSAFE_ID
    ) where T : REF, new()
    {
        return new T
        {
            ReferenceIdentificationQualifier_01 = qualifier,
            MemberGrouporPolicyNumber_02 = code
        };
    }

    protected static T CreatePersonNM1<T>(string qualifier, string idQualifier = "MI")
        where T : NM1, new()
    {
        return new T
        {
            EntityIdentifierCode_01 = qualifier,
            EntityTypeQualifier_02 = "1",
            ResponseContactFirstName_04 = Constants.UNSAFE_TEXT,
            ResponseContactMiddleName_05 = Random(Constants.SAFE_TEXT, 20),
            ResponseContactLastorOrganizationName_03 = Constants.UNSAFE_TEXT,
            IdentificationCodeQualifier_08 = idQualifier,
            ResponseContactIdentifier_09 = Random([Constants.UNSAFE_ID, Constants.SAFE_TEXT])
        };
    }

    protected static T CreatePersonNM1WithNoIdentifier<T>(string qualifier)
        where T : NM1, new()
    {
        return new T
        {
            EntityIdentifierCode_01 = qualifier,
            EntityTypeQualifier_02 = "1",
            ResponseContactFirstName_04 = Constants.UNSAFE_TEXT,
            ResponseContactMiddleName_05 = Random(Constants.SAFE_TEXT, 20),
            ResponseContactLastorOrganizationName_03 = Constants.UNSAFE_TEXT            
        };
    }

    protected static T CreateNonPersonNM1<T>(string qualifier, string idQualifier)
        where T : NM1, new()
    {
        return new T
        {
            EntityIdentifierCode_01 = qualifier,
            EntityTypeQualifier_02 = "2",
            ResponseContactLastorOrganizationName_03 = Constants.SAFE_TEXT,
            IdentificationCodeQualifier_08 = idQualifier,
            ResponseContactIdentifier_09 = Constants.SAFE_TEXT
        };
    }

    protected static T CreateNonPersonNM1WithNoName<T>(string qualifier)
        where T : NM1, new()
    {
        return new T { EntityIdentifierCode_01 = qualifier, EntityTypeQualifier_02 = "2" };
    }

    protected static T CreateDMG<T>()
        where T : DMG, new()
    {
        return new T
        {
            DateTimePeriodFormatQualifier_01 = "D8",
            DependentBirthDate_02 = Constants.UNSAFE_DATE,
            DependentGenderCode_03 = Random(Constants.Genders)
        };
    }

    protected static List<K3_FileInformation> CreateK3()
    {
        return [
                new K3_FileInformation{
                     FixedFormatInformation_01 = Constants.UNSAFE_TEXT
                }
            ];
    }
}
