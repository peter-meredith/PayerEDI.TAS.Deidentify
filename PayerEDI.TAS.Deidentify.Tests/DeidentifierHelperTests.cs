using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Templates.Hipaa5010;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.Tests;

[TestClass]
public class DeidentifierHelperTests
{
    private DeidentifierHelper _helper = null!;
    private EDIDeidentificationOptions _options = null!;

    [TestInitialize]
    public void Setup()
    {
        _options = new EDIDeidentificationOptions
        {
            EdiFabricKey = "",
            TS835 = new TS835Options
            {
                NM1_PatientFirstName = "PATIENT FIRST",
                NM1_PatientLastName = "PATIENT LAST",
                NM1_SubscriberFirstName = "SUBSCRIBER FIRST",
                NM1_SubscriberLastName = "SUBSCRIBER LAST",
                NM1_PatientIdentifier = "987654321",
                NM1_SubscriberIdentifier = "987654321",
                NM1_CorrectedPatientInsuredIdentifier = "987654321",
                NM1_OtherSubscriberIdentifier = "987654321",
                REF_SocialSecurityNumber = "987654321"
            }
        };
        _helper = new DeidentifierHelper();
    }

    #region Deidentify(NM1, Person) Tests

    [TestMethod]
    public void Deidentify_NM1_WithNullNM1_ShouldNotThrow()
    {
        // Arrange
        NM1? nm1 = null;

        // Act
        Action act = () => _helper.Deidentify(nm1, "FirstName", "LastName", "123456");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void Deidentify_NM1_WithValidData_ShouldReplaceFirstName()
    {
        // Arrange
        var nm1 = new NM1 { ResponseContactFirstName_04 = "John" };

        // Act
        _helper.Deidentify(nm1, "Patient FIRST", "Patient LAST", "123456");

        // Assert
        nm1.ResponseContactFirstName_04.Should().Be("Patient FIRST");
    }

    [TestMethod]
    public void Deidentify_NM1_WithValidData_ShouldReplaceLastName()
    {
        // Arrange
        var nm1 = new NM1 { ResponseContactLastorOrganizationName_03 = "Doe" };

        // Act
        _helper.Deidentify(nm1, "Patient FIRST", "Patient LAST", "123456");

        // Assert
        nm1.ResponseContactLastorOrganizationName_03.Should().Be("Patient LAST");
    }

    [TestMethod]
    public void Deidentify_NM1_WithValidData_ShouldReplaceIdentifier()
    {
        // Arrange
        var nm1 = new NM1 { ResponseContactIdentifier_09 = "123456789" };

        // Act
        _helper.Deidentify(
            nm1,
            "Patient FIRST",
            "Patient LAST",
            _options.TS835.NM1_PatientIdentifier
        );

        // Assert
        nm1.ResponseContactIdentifier_09.Should().Be(_options.TS835.NM1_PatientIdentifier);
    }

    [TestMethod]
    public void Deidentify_NM1_WithValidData_ShouldNotReplaceIdentifier()
    {
        // Arrange
        var nm1 = new NM1 { ResponseContactIdentifier_09 = "1" };

        // Act
        _helper.Deidentify(
            nm1,
            "Patient FIRST",
            "Patient LAST",
            _options.TS835.NM1_PatientIdentifier
        );

        // Assert
        nm1.ResponseContactIdentifier_09.Should().Be("1");
    }

    [TestMethod]
    public void Deidentify_NM1_WithEmptyStrings_ShouldNotReplace()
    {
        // Arrange
        var nm1 = new NM1
        {
            ResponseContactFirstName_04 = "",
            ResponseContactLastorOrganizationName_03 = "  ",
            ResponseContactIdentifier_09 = null
        };

        // Act
        _helper.Deidentify(nm1, "Patient FIRST", "Patient LAST", "123456");

        // Assert
        nm1.ResponseContactFirstName_04.Should().Be("");
        nm1.ResponseContactLastorOrganizationName_03.Should().Be("  ");
        nm1.ResponseContactIdentifier_09.Should().BeNull();
    }

    #endregion

    #region Deidentify(N3, string) Tests

    [TestMethod]
    public void Deidentify_N3_WithNullN3_ShouldNotThrow()
    {
        // Arrange
        N3? n3 = null;

        // Act
        Action act = () => _helper.Deidentify(n3, "123 Test St");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void Deidentify_N3_WithValidAddress_ShouldReplaceAddressLine1()
    {
        // Arrange
        var n3 = new N3 { ResponseContactAddressLine_01 = "123 Main St" };

        // Act
        _helper.Deidentify(n3, "456 Test Ave");

        // Assert
        n3.ResponseContactAddressLine_01.Should().Be("456 Test Ave");
    }

    [TestMethod]
    public void Deidentify_N3_WithValidAddress_ShouldReplaceAddressLine2()
    {
        // Arrange
        var n3 = new N3 { ResponseContactAddressLine_02 = "Apt 5" };

        // Act
        _helper.Deidentify(n3, "456 Test Ave", "ADDRESS LINE 2");

        // Assert
        n3.ResponseContactAddressLine_02.Should().Be("ADDRESS LINE 2");
    }

    [TestMethod]
    public void Deidentify_N3_WithEmptyAddresses_ShouldNotReplace()
    {
        // Arrange
        var n3 = new N3
        {
            ResponseContactAddressLine_01 = "",
            ResponseContactAddressLine_02 = null
        };

        // Act
        _helper.Deidentify(n3, "456 Test Ave");

        // Assert
        n3.ResponseContactAddressLine_01.Should().Be("");
        n3.ResponseContactAddressLine_02.Should().BeNull();
    }

    #endregion

    #region Deidentify(N4, string) Tests

    [TestMethod]
    public void Deidentify_N4WithCity_WithNullN4_ShouldNotThrow()
    {
        // Arrange
        N4? n4 = null;

        // Act
        Action act = () => _helper.Deidentify(n4, "TestCity");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void Deidentify_N4WithCity_WithValidCity_ShouldReplaceCity()
    {
        // Arrange
        var n4 = new N4 { AdditionalPatientInformationContactCityName_01 = "OldCity" };

        // Act
        _helper.Deidentify(n4, "NewCity");

        // Assert
        n4.AdditionalPatientInformationContactCityName_01.Should().Be("NewCity");
    }

    [TestMethod]
    public void Deidentify_N4WithCity_WithEmptyCity_ShouldNotReplace()
    {
        // Arrange
        var n4 = new N4 { AdditionalPatientInformationContactCityName_01 = "" };

        // Act
        _helper.Deidentify(n4, "NewCity");

        // Assert
        n4.AdditionalPatientInformationContactCityName_01.Should().Be("");
    }

    #endregion

    #region Deidentify(N4) Tests

    [TestMethod]
    public void Deidentify_N4_WithValidCity_ShouldReplaceWithDefaultCity()
    {
        // Arrange
        var n4 = new N4 { AdditionalPatientInformationContactCityName_01 = "OldCity" };

        // Act
        _helper.Deidentify(n4, "TEST CITY");

        // Assert
        n4.AdditionalPatientInformationContactCityName_01.Should().Be("TEST CITY");
    }

    #endregion

    #region Deidentify(PER, string) Tests

    [TestMethod]
    public void Deidentify_PER_WithNullPER_ShouldNotThrow()
    {
        // Arrange
        PER? per = null;

        // Act
        Action act = () =>
            _helper.Deidentify(per!, "Test Contact", "555-1234", "1234", "test@test.com");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void Deidentify_PER_WithValidName_ShouldReplaceContactName()
    {
        // Arrange
        var per = new PER { ResponseContactName_02 = "John Doe" };

        // Act
        _helper.Deidentify(per, "Test Contact", "111-222-3333", "4321", "TEST@EMAIL.COM");

        // Assert
        per.ResponseContactName_02.Should().Be("Test Contact");
    }

    [TestMethod]
    public void Deidentify_PER_WithPhoneQualifier_ShouldReplaceWithPhone()
    {
        // Arrange
        var per = new PER
        {
            CommunicationNumberQualifier_03 = "TE",
            ResponseContactCommunicationNumber_04 = "555-1234"
        };

        // Act
        _helper.Deidentify(per, "Test Contact", "111-222-3333", "4321", "TEST@EMAIL.COM");

        // Assert
        per.ResponseContactCommunicationNumber_04.Should().Be("111-222-3333");
    }

    [TestMethod]
    public void Deidentify_PER_WithEmailQualifier_ShouldReplaceWithEmail()
    {
        // Arrange
        var per = new PER
        {
            CommunicationNumberQualifier_03 = "EM",
            ResponseContactCommunicationNumber_04 = "test@example.com"
        };

        // Act
        _helper.Deidentify(per, "Test Contact", "111-222-3333", "4321", "TEST@EMAIL.COM");

        // Assert
        per.ResponseContactCommunicationNumber_04.Should().Be("TEST@EMAIL.COM");
    }

    [TestMethod]
    public void Deidentify_PER_WithExtensionQualifier_ShouldReplaceWithExtension()
    {
        // Arrange
        var per = new PER
        {
            CommunicationNumberQualifier_03 = "EX",
            ResponseContactCommunicationNumber_04 = "1234"
        };

        // Act
        _helper.Deidentify(per, "Test Contact", "111-222-3333", "4321", "TEST@EMAIL.COM");

        // Assert
        per.ResponseContactCommunicationNumber_04.Should().Be("4321");
    }

    [TestMethod]
    public void Deidentify_PER_WithMultipleCommunicationNumbers_ShouldReplaceAll()
    {
        // Arrange
        var per = new PER
        {
            CommunicationNumberQualifier_03 = "TE",
            ResponseContactCommunicationNumber_04 = "555-1234",
            ResponseContactCommunicationNumber_06 = "555-5678",
            ResponseContactCommunicationNumber_08 = "555-9012"
        };

        // Act
        _helper.Deidentify(per, "Test Contact", "111-222-3333", "4321", "TEST@EMAIL.COM");

        // Assert
        per.ResponseContactCommunicationNumber_04.Should().Be("111-222-3333");
        per.ResponseContactCommunicationNumber_06.Should().Be("111-222-3333");
        per.ResponseContactCommunicationNumber_08.Should().Be("111-222-3333");
    }

    #endregion

    #region Deidentify(NTE) Tests

    [TestMethod]
    public void Deidentify_NTE_WithNullNTE_ShouldNotThrow()
    {
        // Arrange
        NTE? nte = null;

        // Act
        Action act = () => _helper.Deidentify(nte, "Test Note");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void Deidentify_NTE_WithValidText_ShouldReplaceText()
    {
        // Arrange
        var nte = new NTE { BillingNoteText_02 = "Sensitive note text" };

        // Act
        _helper.Deidentify(nte, "THIS FREE TEXT DATA HAS BEEN REMOVED");

        // Assert
        nte.BillingNoteText_02.Should().Be("THIS FREE TEXT DATA HAS BEEN REMOVED");
    }

    [TestMethod]
    public void Deidentify_NTE_WithEmptyText_ShouldNotReplace()
    {
        // Arrange
        var nte = new NTE { BillingNoteText_02 = "" };

        // Act
        _helper.Deidentify(nte, "THIS FREE TEXT DATA HAS BEEN REMOVED");

        // Assert
        nte.BillingNoteText_02.Should().Be("");
    }

    #endregion

    #region DeidentifyId(REF) Tests

    [TestMethod]
    public void DeidentifyId_REF_WithNullREF_ShouldNotThrow()
    {
        // Arrange
        REF? refSy = null;

        // Act
        Action act = () => _helper.DeidentifyId(refSy, "POLICY123");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyId_REF_WithValidId_ShouldReplaceId()
    {
        // Arrange
        var refSy = new REF { MemberGrouporPolicyNumber_02 = "POLICY123" };

        // Act
        _helper.DeidentifyId(refSy, "987654321");

        // Assert
        refSy.MemberGrouporPolicyNumber_02.Should().Be("987654321");
    }

    [TestMethod]
    public void DeidentifyId_REF_WithEmptyId_ShouldNotReplace()
    {
        // Arrange
        var refSy = new REF { MemberGrouporPolicyNumber_02 = "" };

        // Act
        _helper.DeidentifyId(refSy, "987654321");

        // Assert
        refSy.MemberGrouporPolicyNumber_02.Should().Be("");
    }

    #endregion

    #region DeidentifyK3(IEnumerable<K3>) Tests

    [TestMethod]
    public void DeidentifyK3_WithNullCollection_ShouldNotThrow()
    {
        // Arrange
        IEnumerable<K3>? k3s = null;

        // Act
        Action act = () => _helper.DeidentifyK3(k3s, "Test Info");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyK3_WithEmptyCollection_ShouldNotThrow()
    {
        // Arrange
        var k3s = new List<K3>();

        // Act
        Action act = () => _helper.DeidentifyK3(k3s, "Test Info");

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyK3_WithValidItems_ShouldReplaceAllText()
    {
        // Arrange
        var k3s = new List<K3>
        {
            new K3 { FixedFormatInformation_01 = "Sensitive info 1" },
            new K3 { FixedFormatInformation_01 = "Sensitive info 2" },
            new K3 { FixedFormatInformation_01 = "Sensitive info 3" }
        };

        // Act
        _helper.DeidentifyK3(k3s, "THIS FREE TEXT DATA HAS BEEN REMOVED");

        // Assert
        k3s.Should()
            .AllSatisfy(
                k3 =>
                    k3.FixedFormatInformation_01.Should().Be("THIS FREE TEXT DATA HAS BEEN REMOVED")
            );
    }

    [TestMethod]
    public void DeidentifyK3_WithMixedEmptyAndValidItems_ShouldOnlyReplaceValid()
    {
        // Arrange
        var k3s = new List<K3>
        {
            new K3 { FixedFormatInformation_01 = "Sensitive info" },
            new K3 { FixedFormatInformation_01 = "" },
            new K3 { FixedFormatInformation_01 = null }
        };

        // Act
        _helper.DeidentifyK3(k3s, "THIS FREE TEXT DATA HAS BEEN REMOVED");

        // Assert
        k3s[0].FixedFormatInformation_01.Should().Be("THIS FREE TEXT DATA HAS BEEN REMOVED");
        k3s[1].FixedFormatInformation_01.Should().Be("");
        k3s[2].FixedFormatInformation_01.Should().BeNull();
    }

    #endregion

    #region ShouldReplace Tests

    [TestMethod]
    [DataRow("Valid text")]
    [DataRow("123")]
    [DataRow("X")]
    public void ShouldReplace_WithValidText_ShouldReturnTrue(string value)
    {
        // Act
        var result = DeidentifierHelper.ShouldReplace(value);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("\t")]
    public void ShouldReplace_WithEmptyOrWhitespace_ShouldReturnFalse(string? value)
    {
        // Act
        var result = DeidentifierHelper.ShouldReplace(value!);

        // Assert
        result.Should().BeFalse();
    }

    #endregion
}
