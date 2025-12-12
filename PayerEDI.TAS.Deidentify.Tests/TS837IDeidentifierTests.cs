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
public class TS837IDeidentifierTests
{
    private Mock<IDeidentifierHelper> _mockHelper = null!;
    private Mock<IOptions<EDIDeidentificationOptions>> _mockOptions = null!;
    private TestableTS837IDeidentifier _deidentifier = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockHelper = new Mock<IDeidentifierHelper>();

        var options = new EDIDeidentificationOptions
        {
            EdiFabricKey = "test-key",
            TS837I = new TS837IOptions
            {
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
                REF_OtherSubscriberSocialSecurityNumber = "987654321",
                K3_FixedFormatInformation = "THIS FREE TEXT DATA HAS BEEN REMOVED"
            }
        };
        _mockOptions = new Mock<IOptions<EDIDeidentificationOptions>>();
        _mockOptions.Setup(o => o.Value).Returns(options);

        _deidentifier = new TestableTS837IDeidentifier(_mockHelper.Object, _mockOptions.Object);
    }

    #region Constructor Tests

    [TestMethod]
    public void Constructor_WithNullHelper_DoesNotThrow()
    {
        // Note: Constructor does not currently validate parameters
        // Act & Assert
        Action act = () => new TS837I_Deidentifier(null!, _mockOptions.Object);
        act.Should().NotThrow();
    }

    #endregion

    #region Deidentifiy Tests

    [TestMethod]
    public async Task Deidentifiy_WithValidTransaction_ReturnsNull()
    {
        // Arrange
        var deidentifier = new TestableTS837IDeidentifier(
            _mockHelper.Object,
            _mockOptions.Object,
            skipValidation: true
        );
        var wrapper = CreateValidTS837IWrapper();

        // Act
        var result = await deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
    }

    [TestMethod]
    public async Task Deidentifiy_WithValidTransaction_ProcessesAllLoop2000A()
    {
        // Arrange
        var deidentifier = new TestableTS837IDeidentifier(
            _mockHelper.Object,
            _mockOptions.Object,
            skipValidation: true
        );
        var wrapper = CreateValidTS837IWrapperWithMultipleLoop2000A(3);

        // Act
        var result = await deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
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
        var wrapper = CreateInvalidTS837IWrapper();

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().NotBeNull();
        result!.STControlNumber.Should().Be("0002");
        result.SnipLevel.Should().Be(SnipLevel.Two);
    }

    [TestMethod]
    public async Task Deidentifiy_WithNullWrapper_ThrowsNullReferenceException()
    {
        // Act
        Func<Task> act = async () => await _deidentifier.Deidentifiy(null!);

        // Assert
        await act.Should().ThrowAsync<NullReferenceException>();
    }

    [TestMethod]
    public async Task Deidentifiy_WithEmptyLoop2000A_ReturnsValidationError()
    {
        // Arrange
        var wrapper = CreateValidTS837IWrapperWithEmptyLoop2000A();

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
        var deidentifier = new TestableTS837IDeidentifier(
            _mockHelper.Object,
            _mockOptions.Object,
            skipValidation: true
        );
        var wrapper = CreateValidTS837IWrapper();

        // Act
        var (isValid, error) = await deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        isValid.Should().BeTrue();
        error.Should().BeNull();
    }

    [TestMethod]
    public async Task ValidateTransaction_WithInvalidTransaction_ReturnsFalseAndError()
    {
        // Arrange
        var wrapper = CreateInvalidTS837IWrapper();

        // Act
        var (isValid, error) = await _deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        isValid.Should().BeFalse();
        error.Should().NotBeNull();
        error!.STControlNumber.Should().Be("0002");
    }

    [TestMethod]
    public async Task ValidateTransaction_WithNullWrapper_ThrowsNullReferenceException()
    {
        // Act
        Func<Task> act = async () => await _deidentifier.PublicValidateTransaction(null!);

        // Assert
        await act.Should().ThrowAsync<NullReferenceException>();
    }

    [TestMethod]
    public async Task ValidateTransaction_WithNullTransaction_ThrowsNullReferenceException()
    {
        // Arrange
        var wrapper = new TS837IWrapper(null!);

        // Act
        Func<Task> act = async () => await _deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        await act.Should().ThrowAsync<NullReferenceException>();
    }

    [TestMethod]
    public async Task ValidateTransaction_WithMissingRequiredSegments_ReturnsErrorWithMessages()
    {
        // Arrange
        var wrapper = CreateInvalidTS837IWrapper();

        // Act
        var (isValid, error) = await _deidentifier.PublicValidateTransaction(wrapper);

        // Assert
        isValid.Should().BeFalse();
        error.Should().NotBeNull();
        error!.ErrorMessages.Should().NotBeEmpty();
    }

    #endregion

    #region DeidentifyLoop2000A Tests

    [TestMethod]
    public void DeidentifyLoop2000A_WithNullLoop_ThrowsNullReferenceException()
    {
        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2000A(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [TestMethod]
    public void DeidentifyLoop2000A_WithMultipleLoop2000B_ProcessesAll()
    {
        // Arrange
        var loop = CreateLoop2000AWithMultipleLoop2000B(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2000A(loop);

        // Assert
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

    #endregion

    #region DeidentifyLoop2000B Tests

    [TestMethod]
    public void DeidentifyLoop2000B_WithNullLoop_ThrowsNullReferenceException()
    {
        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2000B(null!);
        act.Should().Throw<NullReferenceException>();
    }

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
    public void DeidentifyLoop2000B_WithMultiplePatients_ProcessesAll()
    {
        // Arrange
        var loop2000B = CreateLoop2000BWithMultiplePatients(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2000B(loop2000B);

        // Assert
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
    public void DeidentifyLoop2000B_WithEmptyLoop2000C_DoesNotThrow()
    {
        // Arrange
        var loop = CreateLoop2000B();
        loop.Loop2000C = new List<Loop_2000C_837I>();

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2000B(loop);
        act.Should().NotThrow();
    }

    #endregion

    #region DeidentifyLoop2000C Tests

    [TestMethod]
    public void DeidentifyLoop2000C_WithNullLoop_ThrowsNullReferenceException()
    {
        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2000C(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [TestMethod]
    public void DeidentifyLoop2000C_CallsDeidentifyForPatientName()
    {
        // Arrange
        var loop = CreateLoop2000C();

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop.Loop2010CA.NM1_PatientName,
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
        var loop = CreateLoop2000C();

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop.Loop2010CA.N3_PatientAddress,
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
        var loop = CreateLoop2000C();

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop);

        // Assert
        _mockHelper.Verify(
            h => h.Deidentify(loop.Loop2010CA.N4_PatientCity_State_ZIPCode, It.IsAny<string>()),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000C_WithMultipleLoop2300_ProcessesAll()
    {
        // Arrange
        var loop = CreateLoop2000C();
        loop.Loop2300.Clear();
        for (int i = 0; i < 3; i++)
        {
            var loop2300 = CreateLoop2300();
            loop2300.Loop2400.Add(CreateLoop2400());
            loop.Loop2300.Add(loop2300);
        }

        // Act
        _deidentifier.PublicDeidentifyLoop2000C(loop);

        // Assert
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE?>(), It.IsAny<string>()),
            Times.AtLeast(3)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000C_WithEmptyLoop2300_DoesNotThrow()
    {
        // Arrange
        var loop = CreateLoop2000C();
        loop.Loop2300 = new List<Loop_2300_837I>();

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2000C(loop);
        act.Should().NotThrow();
    }

    #endregion

    #region DeidentifyLoop2300 Tests

    [TestMethod]
    public void DeidentifyLoop2300_WithNullLoop_ThrowsNullReferenceException()
    {
        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2300(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithClaimNotes_DeidentifiesAllNotes()
    {
        // Arrange
        var loop = CreateLoop2300WithMultipleNTEs(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop);

        // Assert
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE?>(), It.IsAny<string>()),
            Times.AtLeast(3)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithBillingNote_DeidentifiesBillingNote()
    {
        // Arrange
        var loop = CreateLoop2300WithBillingNote();

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop);

        // Assert
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE_BillingNote?>(), It.IsAny<string>()),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithK3FileInformation_DeidentifiesK3()
    {
        // Arrange
        var loop = CreateLoop2300WithK3();

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop);

        // Assert
        _mockHelper.Verify(
            h => h.DeidentifyK3(It.IsAny<List<K3_FileInformation>>(), It.IsAny<string>()),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithMultipleLoop2320_ProcessesAll()
    {
        // Arrange
        var loop = CreateLoop2300WithMultipleLoop2320(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_OtherSubscriberName>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(3)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithMultipleLoop2400_ProcessesAll()
    {
        // Arrange
        var loop = CreateLoop2300WithMultipleLoop2400(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2300(loop);

        // Assert
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE?>(), It.IsAny<string>()),
            Times.AtLeast(3)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithNullAllNTE_DoesNotThrow()
    {
        // Arrange
        var loop = CreateLoop2300();
        loop.AllNTE = null;

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2300(loop);
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2300_WithNullLoop2320_DoesNotThrow()
    {
        // Arrange
        var loop = CreateLoop2300();
        loop.Loop2320 = null;

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2300(loop);
        act.Should().NotThrow();
    }

    #endregion

    #region DeidentifyLoop2320 Tests

    [TestMethod]
    public void DeidentifyLoop2320_WithNullLoop_ThrowsNullReferenceException()
    {
        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2320(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [TestMethod]
    public void DeidentifyLoop2320_CallsDeidentifyForOtherSubscriberName()
    {
        // Arrange
        var loop = CreateLoop2320();

        // Act
        _deidentifier.PublicDeidentifyLoop2320(loop);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1_OtherSubscriberName>(),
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
        var loop = CreateLoop2320();

        // Act
        _deidentifier.PublicDeidentifyLoop2320(loop);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<N3_AdditionalPatientInformationContactAddress>(),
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
        var loop = CreateLoop2320();

        // Act
        _deidentifier.PublicDeidentifyLoop2320(loop);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<N4_AdditionalPatientInformationContactCity>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2320_WithNullAllNM1_DoesNotThrow()
    {
        // Arrange
        var loop = new Loop_2320_837I { AllNM1 = null };

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2320(loop);
        act.Should().NotThrow();
    }

    #endregion

    #region DeidentifyLoop2400 Tests

    [TestMethod]
    public void DeidentifyLoop2400_WithNullLoop_ThrowsNullReferenceException()
    {
        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2400(null!);
        act.Should().Throw<NullReferenceException>();
    }

    [TestMethod]
    public void DeidentifyLoop2400_CallsDeidentifyForThirdPartyNotes()
    {
        // Arrange
        var loop = CreateLoop2400();

        // Act
        _deidentifier.PublicDeidentifyLoop2400(loop);

        // Assert
        _mockHelper.Verify(
            h => h.Deidentify(It.IsAny<NTE_ThirdPartyOrganizationNotes?>(), It.IsAny<string>()),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2400_WithNullNTE_DoesNotThrow()
    {
        // Arrange
        var loop = new Loop_2400_837I { NTE_ThirdPartyOrganizationNotes = null };

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2400(loop);
        act.Should().NotThrow();
    }

    #endregion

    #region Helper Methods & Factory Methods

    private static TS837IWrapper CreateValidTS837IWrapper()
    {
        var transaction = new TS837I
        {
            ST = new ST { TransactionSetControlNumber_02 = "0001" },
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1_Top(),
            Loop2000A = new List<Loop_2000A_837I> { CreateValidLoop2000A() }
        };
        return new TS837IWrapper(transaction);
    }

    private static TS837IWrapper CreateValidTS837IWrapperWithMultipleLoop2000A(int count)
    {
        var transaction = new TS837I
        {
            ST = new ST { TransactionSetControlNumber_02 = "0001" },
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1_Top(),
            Loop2000A = new List<Loop_2000A_837I>()
        };

        for (int i = 0; i < count; i++)
        {
            transaction.Loop2000A.Add(CreateValidLoop2000A());
        }

        return new TS837IWrapper(transaction);
    }

    private static TS837IWrapper CreateValidTS837IWrapperWithEmptyLoop2000A()
    {
        var transaction = new TS837I
        {
            ST = new ST { TransactionSetControlNumber_02 = "0001" },
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1_Top(),
            Loop2000A = new List<Loop_2000A_837I>()
        };
        return new TS837IWrapper(transaction);
    }

    private static TS837IWrapper CreateInvalidTS837IWrapper()
    {
        var transaction = new TS837I { ST = new ST { TransactionSetControlNumber_02 = "0002" } };
        return new TS837IWrapper(transaction);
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

    private static All_NM1_837I_6 CreateAllNM1_Top()
    {
        return new All_NM1_837I_6 { Loop1000A = CreateLoop1000A(), Loop1000B = CreateLoop1000B() };
    }

    private static Loop_1000A_837I CreateLoop1000A()
    {
        return new Loop_1000A_837I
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

    private static Loop_1000B_837I CreateLoop1000B()
    {
        return new Loop_1000B_837I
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

    private static Loop_2000A_837I CreateValidLoop2000A()
    {
        return new Loop_2000A_837I
        {
            HL_BillingProviderHierarchicalLevel = new HL_BillingProviderHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "1",
                HierarchicalLevelCode_03 = "20",
                HierarchicalChildCode_04 = "1"
            },
            AllNM1 = new All_NM1_837I { Loop2010AA = CreateLoop2010AA() },
            Loop2000B = new List<Loop_2000B_837I> { CreateLoop2000B() }
        };
    }

    private static Loop_2010AA_837I CreateLoop2010AA()
    {
        return new Loop_2010AA_837I
        {
            NM1_BillingProviderName = new NM1_BillingProviderName_3
            {
                EntityIdentifierCode_01 = "85",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = "Billing Provider"
            }
        };
    }

    private static Loop_2000A_837I CreateLoop2000AWithMultipleLoop2000B(int count)
    {
        var loop = CreateValidLoop2000A();
        loop.Loop2000B = new List<Loop_2000B_837I>();
        for (int i = 0; i < count; i++)
        {
            loop.Loop2000B.Add(CreateLoop2000B());
        }
        return loop;
    }

    private static Loop_2000B_837I CreateLoop2000B()
    {
        return new Loop_2000B_837I
        {
            HL_SubscriberHierarchicalLevel = new HL_SubscriberHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "2",
                HierarchicalParentIDNumber_02 = "1",
                HierarchicalLevelCode_03 = "22",
                HierarchicalChildCode_04 = "1"
            },
            SBR_SubscriberInformation = new SBR_SubscriberInformation_2
            {
                PayerResponsibilitySequenceNumberCode_01 = "P",
                ClaimFilingIndicatorCode_09 = "12"
            },
            AllNM1 = new All_NM1_837I_2
            {
                Loop2010BA = new Loop_2010BA_837I
                {
                    NM1_SubscriberName = new NM1_SubscriberName_5(),
                    N3_SubscriberAddress = new N3_AdditionalPatientInformationContactAddress(),
                    N4_SubscriberCity_State_ZIPCode =
                        new N4_AdditionalPatientInformationContactCity()
                }
            },
            Loop2000C = new List<Loop_2000C_837I>()
        };
    }

    private static Loop_2000B_837I CreateLoop2000BWithMultiplePatients(int patientCount)
    {
        var loop = CreateLoop2000B();
        for (int i = 0; i < patientCount; i++)
        {
            loop.Loop2000C.Add(CreateLoop2000C());
        }
        return loop;
    }

    private static Loop_2000C_837I CreateLoop2000C()
    {
        return new Loop_2000C_837I
        {
            Loop2010CA = new Loop_2010CA_837I
            {
                NM1_PatientName = new NM1_PatientName_3(),
                N3_PatientAddress = new N3_AdditionalPatientInformationContactAddress(),
                N4_PatientCity_State_ZIPCode = new N4_AdditionalPatientInformationContactCity()
            },
            Loop2300 = new List<Loop_2300_837I> { CreateLoop2300() }
        };
    }

    private static Loop_2000C_837I CreateLoop2000CWithMultipleLoop2300(int count)
    {
        var loop = CreateLoop2000C();
        loop.Loop2300.Clear();
        for (int i = 0; i < count; i++)
        {
            loop.Loop2300.Add(CreateLoop2300());
        }
        return loop;
    }

    private static Loop_2300_837I CreateLoop2300()
    {
        return new Loop_2300_837I
        {
            AllNTE = null,
            K3_FileInformation = null,
            Loop2320 = null,
            Loop2400 = new List<Loop_2400_837I>()
        };
    }

    private static Loop_2300_837I CreateLoop2300WithMultipleNTEs(int count)
    {
        var loop = CreateLoop2300();
        loop.AllNTE = new All_NTE_837I { NTE_ClaimNote = new List<NTE_ClaimNote>() };
        for (int i = 0; i < count; i++)
        {
            loop.AllNTE.NTE_ClaimNote.Add(new NTE_ClaimNote());
        }
        return loop;
    }

    private static Loop_2300_837I CreateLoop2300WithBillingNote()
    {
        var loop = CreateLoop2300();
        loop.AllNTE = new All_NTE_837I { NTE_BillingNote = new NTE_BillingNote() };
        return loop;
    }

    private static Loop_2300_837I CreateLoop2300WithK3()
    {
        var loop = CreateLoop2300();
        loop.K3_FileInformation = new List<K3_FileInformation> { new K3_FileInformation() };
        return loop;
    }

    private static Loop_2300_837I CreateLoop2300WithMultipleLoop2320(int count)
    {
        var loop = CreateLoop2300();
        loop.Loop2320 = new List<Loop_2320_837I>();
        for (int i = 0; i < count; i++)
        {
            loop.Loop2320.Add(CreateLoop2320());
        }
        return loop;
    }

    private static Loop_2300_837I CreateLoop2300WithMultipleLoop2400(int count)
    {
        var loop = CreateLoop2300();
        for (int i = 0; i < count; i++)
        {
            loop.Loop2400.Add(CreateLoop2400());
        }
        return loop;
    }

    private static Loop_2320_837I CreateLoop2320()
    {
        return new Loop_2320_837I
        {
            AllNM1 = new All_NM1_837I_4
            {
                Loop2330A = new Loop_2330A_837I
                {
                    NM1_OtherSubscriberName = new NM1_OtherSubscriberName(),
                    N3_OtherSubscriberAddress = new N3_AdditionalPatientInformationContactAddress(),
                    N4_OtherSubscriberCity_State_ZIPCode =
                        new N4_AdditionalPatientInformationContactCity()
                }
            }
        };
    }

    private static Loop_2400_837I CreateLoop2400()
    {
        return new Loop_2400_837I
        {
            NTE_ThirdPartyOrganizationNotes = new NTE_ThirdPartyOrganizationNotes()
        };
    }

    // Test helper class that exposes protected methods
    private class TestableTS837IDeidentifier : TS837I_Deidentifier
    {
        private readonly bool _skipValidation;

        public TestableTS837IDeidentifier(
            IDeidentifierHelper deidentifierHelper,
            IOptions<EDIDeidentificationOptions> options,
            bool skipValidation = false
        )
            : base(deidentifierHelper, options)
        {
            _skipValidation = skipValidation;
        }

        public new async Task<SnipErrors?> Deidentifiy(TS837IWrapper wrapper) =>
            await base.Deidentifiy(wrapper);

        protected override async Task<(bool isValid, SnipErrors? error)> ValidateTransaction(
            TS837IWrapper wrapper
        )
        {
            if (_skipValidation)
                return (true, null);
            return await base.ValidateTransaction(wrapper);
        }

        public async Task<(bool isValid, SnipErrors? error)> PublicValidateTransaction(
            TS837IWrapper wrapper
        ) => await ValidateTransaction(wrapper);

        public void PublicDeidentifyLoop2000A(Loop_2000A_837I loop) => DeidentifyLoop2000A(loop);

        public void PublicDeidentifyLoop2000B(Loop_2000B_837I loop) => DeidentifyLoop2000B(loop);

        public void PublicDeidentifyLoop2000C(Loop_2000C_837I loop) => DeidentifyLoop2000C(loop);

        public void PublicDeidentifyLoop2300(Loop_2300_837I loop) => DeidentifyLoop2300(loop);

        public void PublicDeidentifyLoop2320(Loop_2320_837I loop) => DeidentifyLoop2320(loop);

        public void PublicDeidentifyLoop2400(Loop_2400_837I loop) => DeidentifyLoop2400(loop);
    }

    #endregion
}
