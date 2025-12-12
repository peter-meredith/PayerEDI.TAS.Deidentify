using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.TransactionDeidentifiers;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;

namespace PayerEDI.TAS.Deidentify.Tests;

[TestClass]
public class TS837DDeidentifierTests
{
    private Mock<IDeidentifierHelper> _mockHelper = null!;
    private Mock<IOptions<EDIDeidentificationOptions>> _mockOptions = null!;
    private TestableTS837DDeidentifier _deidentifier = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockHelper = new Mock<IDeidentifierHelper>();

        var options = new EDIDeidentificationOptions
        {
            EdiFabricKey = "test-key",
            TS837D = new TS837DOptions
            {
                REF_SY_BillingProviderSocialSecurityNumber = "987654321",
                NM1_PatientFirstName = "PATIENT FIRST",
                NM1_PatientLastName = "PATIENT LAST",
                NM1_SubscriberFirstName = "SUBSCRIBER FIRST",
                NM1_SubscriberLastName = "SUBSCRIBER LAST",
                NM1_SubscriberIdentifier = "987654321",
                NM1_PatientIdentifier = "987654321",
                NM1_OtherSubscriberFirstName = "SUBSCRIBER FIRST",
                NM1_OtherSubscriberLastName = "SUBSCRIBER LAST",
                NM1_OtherSubscriberIdentifier = "987654321",
                N3_SubscriberAddressLine1 = "2010BA EDI STREET",
                N3_PatientAddressLine1 = "2010CA EDI STREET",
                N3_SubscriberAddressLine2 = "ADDRESS LINE 2",
                N3_PatientAddressLine2 = "ADDRESS LINE 2",
                N3_OtherSubscriberAddressLine2 = "ADDRESS LINE 2",
                N4_SubscriberCityName = "TEST CITY",
                N4_PatientCityName = "TEST CITY",
                N4_OtherSubscriberCityName = "TEST CITY",
                NTE_BillingNoteText = "THIS FREE TEXT DATA HAS BEEN REMOVED",
                REF_SubscriberSocialSecurityNumber = "987654321",
                REF_SubscriberPropertyandCasualtyClaimNumber = "987654321",
                REF_PatientPropertyandCasualtyIdentifier = "987654321",
                REF_PatientPropertyandCasualtyClaimNumber = "987654321",
                K3_FixedFormatInformation = "THIS FREE TEXT DATA HAS BEEN REMOVED"
            }
        };
        _mockOptions = new Mock<IOptions<EDIDeidentificationOptions>>();
        _mockOptions.Setup(o => o.Value).Returns(options);

        _deidentifier = new TestableTS837DDeidentifier(_mockHelper.Object, _mockOptions.Object);
    }

    #region Constructor Tests

    [TestMethod]
    public void Constructor_WithNullHelper_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action act = () => new TS837D_Deidentifier(null!, _mockOptions.Object);
        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public void Constructor_WithValidHelper_CreatesInstance()
    {
        // Act
        var deidentifier = new TS837D_Deidentifier(_mockHelper.Object, _mockOptions.Object);

        // Assert
        deidentifier.Should().NotBeNull();
    }

    #endregion

    #region Deidentifiy (Main Entry Point) Tests

    [TestMethod]
    public async Task Deidentifiy_WithValidTransaction_ReturnsNull()
    {
        // Arrange
        var deidentifier = new TestableTS837DDeidentifier(
            _mockHelper.Object,
            _mockOptions.Object,
            skipValidation: true
        );
        var wrapper = CreateValidTS837DWrapper();

        // Act
        var result = await deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
    }

    [TestMethod]
    public async Task Deidentifiy_WithValidTransaction_ProcessesAllLoop2000A()
    {
        // Arrange
        var deidentifier = new TestableTS837DDeidentifier(
            _mockHelper.Object,
            _mockOptions.Object,
            skipValidation: true
        );
        var wrapper = CreateValidTS837DWrapperWithMultipleLoop2000A(3);

        // Act
        var result = await deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        // Each Loop2000A has one Loop2000B with one subscriber
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_SubscriberName_5>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(3)
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithInvalidTransaction_ReturnsSnipErrors()
    {
        // Arrange
        var wrapper = CreateInvalidTS837DWrapper();

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().NotBeNull();
        result!.SnipLevel.Should().Be(SnipLevel.Two);
        result.ErrorMessages.Should().NotBeEmpty();
    }

    [TestMethod]
    public async Task Deidentifiy_WithInvalidTransaction_DoesNotProcessLoops()
    {
        // Arrange
        var wrapper = CreateInvalidTS837DWrapper();

        // Act
        await _deidentifier.Deidentifiy(wrapper);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_SubscriberName_5>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithEmptyLoop2000A_ReturnsValidationError()
    {
        // Arrange
        var wrapper = CreateValidTS837DWrapperWithEmptyLoop2000A();

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().NotBeNull();
        result!.STControlNumber.Should().Be("0001");
        result.SnipLevel.Should().Be(SnipLevel.Two);
        result.ErrorMessages.Should().NotBeEmpty();
    }

    #endregion

    #region ValidateTransaction Tests

    [TestMethod]
    public async Task ValidateTransaction_WithValidTransaction_ReturnsTrueAndNullError()
    {
        // Arrange
        var deidentifier = new TestableTS837DDeidentifier(
            _mockHelper.Object,
            _mockOptions.Object,
            skipValidation: true
        );
        var wrapper = CreateValidTS837DWrapper();

        // Act - use the overridden version that skips validation
        var (isValid, error) = await deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        isValid.Should().BeTrue();
        error.Should().BeNull();
    }

    [TestMethod]
    public async Task ValidateTransaction_WithInvalidTransaction_ReturnsFalseAndSnipErrors()
    {
        // Arrange
        var wrapper = CreateInvalidTS837DWrapper();

        // Act
        var (isValid, error) = await _deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        isValid.Should().BeFalse();
        error.Should().NotBeNull();
    }

    [TestMethod]
    public async Task ValidateTransaction_WithInvalidTransaction_SnipErrorsHasCorrectLevel()
    {
        // Arrange
        var wrapper = CreateInvalidTS837DWrapper();

        // Act
        var (_, error) = await _deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        error!.SnipLevel.Should().Be(SnipLevel.Two);
    }

    [TestMethod]
    public async Task ValidateTransaction_WithInvalidTransaction_SnipErrorsContainsControlNumber()
    {
        // Arrange
        var wrapper = CreateInvalidTS837DWrapper();
        var controlNumber = wrapper.Transaction.ST.TransactionSetControlNumber_02;

        // Act
        var (_, error) = await _deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        error!.STControlNumber.Should().Be(controlNumber);
    }

    [TestMethod]
    public async Task ValidateTransaction_WithInvalidTransaction_SnipErrorsContainsMessages()
    {
        // Arrange
        var wrapper = CreateInvalidTS837DWrapper();

        // Act
        var (_, error) = await _deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        error!.ErrorMessages.Should().NotBeEmpty();
    }

    #endregion

    #region DeidentifyLoop2000A Tests

    [TestMethod]
    public void DeidentifyLoop2000A_ProcessesAllLoop2000B()
    {
        // Arrange
        var loop2000A = CreateLoop2000AWithMultipleLoop2000B(4);

        // Act
        _deidentifier.PublicDeidentifyLoop2000A(loop2000A);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_SubscriberName_5>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(4)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000A_WithEmptyLoop2000B_DoesNotThrow()
    {
        // Arrange
        var loop2000A = new Loop_2000A_837D { Loop2000B = new List<Loop_2000B_837D>() };

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2000A(loop2000A);

        // Assert
        act.Should().NotThrow();
    }

    #endregion

    #region Loop2000B Tests

    [TestMethod]
    public void DeidentifyLoop2000B_CallsDeidentifyForSubscriberName()
    {
        // Arrange
        var loop2000B = CreateLoop2000B();

        // Act
        _deidentifier.PublicDeidentifyLoop2000B(loop2000B);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2000B.AllNM1.Loop2010BA.NM1_SubscriberName,
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000B_CallsDeidentifyForSubscriberAddress()
    {
        // Arrange
        var loop2000B = CreateLoop2000B();

        // Act
        _deidentifier.PublicDeidentifyLoop2000B(loop2000B);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2000B.AllNM1.Loop2010BA.N3_SubscriberAddress,
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000B_CallsDeidentifyForSubscriberCityStateZip()
    {
        // Arrange
        var loop2000B = CreateLoop2000B();

        // Act
        _deidentifier.PublicDeidentifyLoop2000B(loop2000B);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2000B.AllNM1.Loop2010BA.N4_SubscriberCity_State_ZIPCode,
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000B_ProcessesAllLoop2000CChildren()
    {
        // Arrange
        var loop2000B = CreateLoop2000BWithMultiplePatients(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2000B(loop2000B);

        // Assert - Should have called deidentify for each patient (NM1_PatientName_3 is the actual type)
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_PatientName_3>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(3)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000B_WithNullAllREF_DoesNotThrow()
    {
        // Arrange
        var loop2000B = CreateLoop2000B();
        loop2000B.AllNM1.Loop2010BA.AllREF = null;

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2000B(loop2000B);

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2000B_WithEmptyLoop2000C_DoesNotThrow()
    {
        // Arrange
        var loop2000B = CreateLoop2000B();
        loop2000B.Loop2000C = new List<Loop_2000C_837D>();

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2000B(loop2000B);

        // Assert
        act.Should().NotThrow();
    }

    #endregion

    #region DeidentifyLoop2000C Tests

    [TestMethod]
    public void DeidentifyLoop2000C_CallsDeidentifyForPatientName()
    {
        // Arrange
        var loop2000C = CreateLoop2000C();

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop2000C);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2000C.Loop2010CA.NM1_PatientName,
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000C_CallsDeidentifyForPatientAddress()
    {
        // Arrange
        var loop2000C = CreateLoop2000C();

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop2000C);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2000C.Loop2010CA.N3_PatientAddress,
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000C_CallsDeidentifyForPatientCityStateZip()
    {
        // Arrange
        var loop2000C = CreateLoop2000C();

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop2000C);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(loop2000C.Loop2010CA.N4_PatientCity_State_ZIPCode, It.IsAny<string>()),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000C_WithNullAllREF_DoesNotThrow()
    {
        // Arrange
        var loop2000C = CreateLoop2000C();
        loop2000C.Loop2010CA.AllREF = null;

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2000C(loop2000C);

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2000C_ProcessesAllLoop2300Children()
    {
        // Arrange
        var loop2000C = CreateLoop2000CWithMultipleLoop2300(5);

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop2000C);

        // Assert - Each Loop2300 has one Loop2400, so K3 should be called 10 times (5 for Loop2300 + 5 for Loop2400)
        _mockHelper.Verify(
            h => h.DeidentifyK3(It.IsAny<List<K3_FileInformation>>(), It.IsAny<string>()),
            Times.Exactly(10)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000C_WithEmptyLoop2300_DoesNotThrow()
    {
        // Arrange
        var loop2000C = CreateLoop2000C();
        loop2000C.Loop2300 = new List<Loop_2300_837D>();

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2000C(loop2000C);

        // Assert
        act.Should().NotThrow();
    }

    #endregion

    #region DeidentifyLoop2300 Tests

    [TestMethod]
    public void DeidentifyLoop2300_CallsDeidentifyForEachNTE()
    {
        // Arrange
        var loop2300 = CreateLoop2300WithMultipleNTEs(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop2300);

        // Assert
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE_BillingNote?>(), It.IsAny<string>()),
            Times.Exactly(3)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithNullNTECollection_DoesNotThrow()
    {
        // Arrange
        var loop2300 = CreateLoop2300();
        loop2300.NTE_ClaimNote = null;

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2300(loop2300);

        // Assert
        act.Should().NotThrow();
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE_ClaimNote_2>(), It.IsAny<string>()),
            Times.Never
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithEmptyNTECollection_DoesNotThrow()
    {
        // Arrange
        var loop2300 = CreateLoop2300();
        loop2300.NTE_ClaimNote = new List<NTE_BillingNote>();

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2300(loop2300);

        // Assert
        act.Should().NotThrow();
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE_BillingNote>(), It.IsAny<string>()),
            Times.Never
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_ProcessesAllLoop2320Children()
    {
        // Arrange
        var loop2300 = CreateLoop2300WithMultipleLoop2320(2);

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop2300);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_OtherSubscriberName>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(2)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithNullLoop2320_DoesNotThrow()
    {
        // Arrange
        var loop2300 = CreateLoop2300();
        loop2300.Loop2320 = null;

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2300(loop2300);

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2300_ProcessesAllLoop2400Children()
    {
        // Arrange
        var loop2300 = CreateLoop2300WithMultipleLoop2400(7);

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop2300);

        // Assert - K3 should be called 8 times (1 for Loop2300 + 7 for Loop2400)
        _mockHelper.Verify(
            h => h.DeidentifyK3(It.IsAny<List<K3_FileInformation>>(), It.IsAny<string>()),
            Times.Exactly(8)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithEmptyLoop2400_DoesNotThrow()
    {
        // Arrange
        var loop2300 = CreateLoop2300();
        loop2300.Loop2400 = new List<Loop_2400_837D>();

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2300(loop2300);

        // Assert
        act.Should().NotThrow();
    }

    #endregion

    #region DeidentifyLoop2320 Tests

    [TestMethod]
    public void DeidentifyLoop2320_CallsDeidentifyForOtherSubscriberName()
    {
        // Arrange
        var loop2320 = CreateLoop2320();

        // Act
        _deidentifier.PublicDeidentifyLoop2320(loop2320);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2320.AllNM1!.Loop2330A.NM1_OtherSubscriberName,
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2320_CallsDeidentifyForOtherSubscriberAddress()
    {
        // Arrange
        var loop2320 = CreateLoop2320();

        // Act
        _deidentifier.PublicDeidentifyLoop2320(loop2320);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2320.AllNM1!.Loop2330A.N3_OtherSubscriberAddress,
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2320_CallsDeidentifyForOtherSubscriberCityStateZip()
    {
        // Arrange
        var loop2320 = CreateLoop2320();

        // Act
        _deidentifier.PublicDeidentifyLoop2320(loop2320);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2320.AllNM1!.Loop2330A.N4_OtherSubscriberCity_State_ZipCode,
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2320_WithNullAllNM1_DoesNotThrow()
    {
        // Arrange
        var loop2320 = new Loop_2320_837D { AllNM1 = null };

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2320(loop2320);

        // Assert
        act.Should().NotThrow();
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_OtherSubscriberName>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Never
        );
    }

    [TestMethod]
    public void DeidentifyLoop2320_WithNullLoop2330A_DoesNotThrow()
    {
        // Arrange
        var loop2320 = new Loop_2320_837D { AllNM1 = new All_NM1_837D_4 { Loop2330A = null } };

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2320(loop2320);

        // Assert
        act.Should().NotThrow();
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_OtherSubscriberName>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Never
        );
    }

    #endregion

    #region DeidentifyLoop2400 Tests

    [TestMethod]
    public void DeidentifyLoop2400_CallsDeidentifyK3()
    {
        // Arrange
        var loop2400 = CreateLoop2400();

        // Act
        _deidentifier.PublicDeidentifyLoop2400(loop2400);

        // Assert
        _mockHelper.Verify(
            h => h.DeidentifyK3(loop2400.K3_FileInformation, It.IsAny<string>()),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2400_WithNullK3_DoesNotThrow()
    {
        // Arrange
        var loop2400 = new Loop_2400_837D { K3_FileInformation = null };

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2400(loop2400);

        // Assert
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2400_WithEmptyK3_DoesNotThrow()
    {
        // Arrange
        var loop2400 = new Loop_2400_837D { K3_FileInformation = new List<K3_FileInformation>() };

        // Act
        Action act = () => _deidentifier.PublicDeidentifyLoop2400(loop2400);

        // Assert
        act.Should().NotThrow();
    }

    #endregion

    #region Helper Methods & Test Class

    private static Loop_2000B_837D CreateLoop2000B()
    {
        return new Loop_2000B_837D
        {
            HL_SubscriberHierarchicalLevel = new HL_SubscriberHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "2",
                HierarchicalParentIDNumber_02 = "1",
                HierarchicalLevelCode_03 = "22",
                HierarchicalChildCode_04 = "1"
            },
            SBR_SubscriberInformation = new SBR_SubscriberInformation
            {
                PayerResponsibilitySequenceNumberCode_01 = "P",
                ClaimFilingIndicatorCode_09 = "12"
            },
            AllNM1 = new All_NM1_837D_2
            {
                Loop2010BA = new Loop_2010BA_837D
                {
                    NM1_SubscriberName = new NM1_SubscriberName_5
                    {
                        EntityIdentifierCode_01 = "IL",
                        EntityTypeQualifier_02 = "1",
                        ResponseContactLastorOrganizationName_03 = "Subscriber",
                        ResponseContactFirstName_04 = "Name"
                    },
                    N3_SubscriberAddress = new N3_AdditionalPatientInformationContactAddress
                    {
                        ResponseContactAddressLine_01 = "123 Main St"
                    },
                    N4_SubscriberCity_State_ZIPCode = new N4_AdditionalPatientInformationContactCity
                    {
                        AdditionalPatientInformationContactCityName_01 = "City",
                        AdditionalPatientInformationContactStateCode_02 = "ST",
                        AdditionalPatientInformationContactPostalZoneorZIPCode_03 = "12345"
                    }
                },
                Loop2010BB = new Loop_2010BB_837D
                {
                    NM1_PayerName = new NM1_OtherPayerName
                    {
                        EntityIdentifierCode_01 = "PR",
                        EntityTypeQualifier_02 = "2",
                        ResponseContactLastorOrganizationName_03 = "Payer Name"
                    }
                }
            },
            Loop2000C = new List<Loop_2000C_837D>()
        };
    }

    private static Loop_2000B_837D CreateLoop2000BWithMultiplePatients(int patientCount)
    {
        var loop = CreateLoop2000B();
        for (int i = 0; i < patientCount; i++)
        {
            loop.Loop2000C.Add(CreateLoop2000C());
        }
        return loop;
    }

    private static TS837DWrapper CreateValidTS837DWrapper()
    {
        var transaction = new TS837D
        {
            ST = new ST { TransactionSetControlNumber_02 = "0001" },
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1_Top(),
            Loop2000A = new List<Loop_2000A_837D> { CreateValidLoop2000A() }
        };
        return new TS837DWrapper(transaction);
    }

    private static TS837DWrapper CreateValidTS837DWrapperWithMultipleLoop2000A(int count)
    {
        var transaction = new TS837D
        {
            ST = new ST { TransactionSetControlNumber_02 = "0001" },
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1_Top(),
            Loop2000A = new List<Loop_2000A_837D>()
        };

        for (int i = 0; i < count; i++)
        {
            transaction.Loop2000A.Add(CreateValidLoop2000A());
        }

        return new TS837DWrapper(transaction);
    }

    private static TS837DWrapper CreateValidTS837DWrapperWithEmptyLoop2000A()
    {
        var transaction = new TS837D
        {
            ST = new ST { TransactionSetControlNumber_02 = "0001" },
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1_Top(),
            Loop2000A = new List<Loop_2000A_837D>()
        };
        return new TS837DWrapper(transaction);
    }

    private static TS837DWrapper CreateInvalidTS837DWrapper()
    {
        // Create an invalid transaction (missing required segments)
        var transaction = new TS837D
        {
            ST = new ST { TransactionSetControlNumber_02 = "0002" }
            // Missing required Loop2000A
        };
        return new TS837DWrapper(transaction);
    }

    private static Loop_2000A_837D CreateLoop2000AWithMultipleLoop2000B(int count)
    {
        var loop = new Loop_2000A_837D { Loop2000B = new List<Loop_2000B_837D>() };
        for (int i = 0; i < count; i++)
        {
            loop.Loop2000B.Add(CreateLoop2000B());
        }
        return loop;
    }

    private static Loop_2000C_837D CreateLoop2000C()
    {
        return new Loop_2000C_837D
        {
            Loop2010CA = new Loop_2010CA_837D
            {
                NM1_PatientName = new NM1_PatientName_3(),
                N3_PatientAddress = new N3_AdditionalPatientInformationContactAddress(),
                N4_PatientCity_State_ZIPCode = new N4_AdditionalPatientInformationContactCity()
            },
            Loop2300 = new List<Loop_2300_837D>()
        };
    }

    private static Loop_2000C_837D CreateLoop2000CWithMultipleLoop2300(int count)
    {
        var loop = CreateLoop2000C();
        for (int i = 0; i < count; i++)
        {
            loop.Loop2300.Add(CreateLoop2300());
        }
        return loop;
    }

    private static Loop_2300_837D CreateLoop2300()
    {
        return new Loop_2300_837D
        {
            NTE_ClaimNote = null,
            Loop2320 = null,
            Loop2400 = new List<Loop_2400_837D> { CreateLoop2400() }
        };
    }

    private static Loop_2300_837D CreateLoop2300WithMultipleNTEs(int count)
    {
        var loop = CreateLoop2300();
        loop.NTE_ClaimNote = new List<NTE_BillingNote>();
        for (int i = 0; i < count; i++)
        {
            loop.NTE_ClaimNote.Add(new NTE_BillingNote());
        }
        return loop;
    }

    private static Loop_2300_837D CreateLoop2300WithMultipleLoop2320(int count)
    {
        var loop = CreateLoop2300();
        loop.Loop2320 = new List<Loop_2320_837D>();
        for (int i = 0; i < count; i++)
        {
            loop.Loop2320.Add(CreateLoop2320());
        }
        return loop;
    }

    private static Loop_2300_837D CreateLoop2300WithMultipleLoop2400(int count)
    {
        var loop = CreateLoop2300();
        loop.Loop2400 = new List<Loop_2400_837D>();
        for (int i = 0; i < count; i++)
        {
            loop.Loop2400.Add(CreateLoop2400());
        }
        return loop;
    }

    private static Loop_2320_837D CreateLoop2320()
    {
        return new Loop_2320_837D
        {
            AllNM1 = new All_NM1_837D_4
            {
                Loop2330A = new Loop_2330A_837D
                {
                    NM1_OtherSubscriberName = new NM1_OtherSubscriberName(),
                    N3_OtherSubscriberAddress = new N3_AdditionalPatientInformationContactAddress(),
                    N4_OtherSubscriberCity_State_ZipCode =
                        new N4_AdditionalPatientInformationContactCity()
                }
            }
        };
    }

    private static Loop_2400_837D CreateLoop2400()
    {
        return new Loop_2400_837D { K3_FileInformation = new List<K3_FileInformation>() };
    }

    private static BHT_BeginningOfHierarchicalTransaction_8 CreateBHT()
    {
        return new BHT_BeginningOfHierarchicalTransaction_8
        {
            HierarchicalStructureCode_01 = "0019",
            TransactionSetPurposeCode_02 = "00",
            SubmitterTransactionIdentifier_03 = "244579",
            TransactionSetCreationDate_04 = DateTime.Now.ToString("yyyyMMdd"),
            TransactionSetCreationTime_05 = DateTime.Now.ToString("HHmm"),
            TransactionTypeCode_06 = "CH"
        };
    }

    private static All_NM1_837D_6 CreateAllNM1_Top()
    {
        return new All_NM1_837D_6 { Loop1000A = CreateLoop1000A(), Loop1000B = CreateLoop1000B() };
    }

    private static Loop_1000A_837D CreateLoop1000A()
    {
        return new Loop_1000A_837D
        {
            NM1_SubmitterName = new NM1_InformationReceiverName_4
            {
                EntityIdentifierCode_01 = "41",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = "Submitter Name",
                IdentificationCodeQualifier_08 = "46",
                ResponseContactIdentifier_09 = "SUBMITTER123"
            },
            PER_SubmitterEDIContactInformation = new List<PER_BillingProviderContactInformation>
            {
                new PER_BillingProviderContactInformation
                {
                    ContactFunctionCode_01 = "IC",
                    ResponseContactName_02 = "Contact Name",
                    CommunicationNumberQualifier_03 = "TE",
                    ResponseContactCommunicationNumber_04 = "5555555555"
                }
            }
        };
    }

    private static Loop_1000B_837D CreateLoop1000B()
    {
        return new Loop_1000B_837D
        {
            NM1_ReceiverName = new NM1_ReceiverName
            {
                EntityIdentifierCode_01 = "40",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = "Receiver Name",
                IdentificationCodeQualifier_08 = "46",
                ResponseContactIdentifier_09 = "RECEIVER123"
            }
        };
    }

    private static Loop_2000A_837D CreateValidLoop2000A()
    {
        return new Loop_2000A_837D
        {
            HL_BillingProviderHierarchicalLevel = new HL_BillingProviderHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "1",
                HierarchicalLevelCode_03 = "20",
                HierarchicalChildCode_04 = "1"
            },
            AllNM1 = new All_NM1_837D { Loop2010AA = CreateLoop2010AA() },
            Loop2000B = new List<Loop_2000B_837D> { CreateLoop2000B() }
        };
    }

    private static Loop_2010AA_837D CreateLoop2010AA()
    {
        return new Loop_2010AA_837D
        {
            NM1_BillingProviderName = new NM1_BillingProviderName_2
            {
                EntityIdentifierCode_01 = "85",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = "Billing Provider"
            }
        };
    }

    // Test helper class that exposes protected methods
    private class TestableTS837DDeidentifier : TS837D_Deidentifier
    {
        private readonly bool _skipValidation;

        public TestableTS837DDeidentifier(
            IDeidentifierHelper deidentifierHelper,
            IOptions<EDIDeidentificationOptions> options,
            bool skipValidation = false
        )
            : base(deidentifierHelper, options)
        {
            _skipValidation = skipValidation;
        }

        public new async Task<SnipErrors?> Deidentifiy(TS837DWrapper wrapper) =>
            await base.Deidentifiy(wrapper);

        protected override async Task<(bool isValid, SnipErrors? error)> ValidateTransaction(
            TS837DWrapper wrapper
        )
        {
            if (_skipValidation)
                return (true, null);
            return await base.ValidateTransaction(wrapper);
        }

        public async Task<(bool isValid, SnipErrors? error)> PublicValidateTransaction(
            TS837DWrapper wrapper
        ) => await ValidateTransaction(wrapper); // This now goes through the override

        public void PublicDeidentifyLoop2000A(Loop_2000A_837D loop) => DeidentifyLoop2000A(loop);

        public void PublicDeidentifyLoop2000B(Loop_2000B_837D loop) => DeidentifyLoop2000B(loop);

        public void PublicDeidentifyLoop2000C(Loop_2000C_837D loop) => DeidentifyLoop2000C(loop);

        public void PublicDeidentifyLoop2300(Loop_2300_837D loop) => DeidentifyLoop2300(loop);

        public void PublicDeidentifyLoop2320(Loop_2320_837D loop) => DeidentifyLoop2320(loop);

        public void PublicDeidentifyLoop2400(Loop_2400_837D loop) => DeidentifyLoop2400(loop);
    }

    #endregion
}
