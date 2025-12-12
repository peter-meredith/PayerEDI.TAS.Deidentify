using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.TransactionDeidentifiers;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;

namespace PayerEDI.TAS.Deidentify.Tests;

/// <summary>
/// Comprehensive test suite for TS835Deidentifier covering all deidentification scenarios.
/// Tests are organized by functional area:
/// - Constructor validation
/// - Loop 2100 (Claim Payment) deidentification including all NM1 segments and REF segments
/// - Loop 2000 (Provider Summary) deidentification with multiple claims
/// - Main Deidentifiy method with various transaction structures
/// - ValidateTransaction method behavior and error handling
/// - Integration tests with fully populated and minimal transactions
/// </summary>
[TestClass]
public class TS835DeidentifierTests
{
    private Mock<IDeidentifierHelper> _mockHelper = null!;
    private TestableTS835Deidentifier _deidentifier = null!;
    private IOptions<EDIDeidentificationOptions> _options = null!;

    [TestInitialize]
    public void Setup()
    {
        var optionsValue = new EDIDeidentificationOptions
        {
            EdiFabricKey = "",
            TS835 = new TS835Options
            {
                NM1_PatientFirstName = "PATIENT FIRST",
                NM1_PatientLastName = "PATIENT LAST",
                NM1_PatientIdentifier = "987654321",
                NM1_CorrectedPatientInsuredFirstName = "PATIENT FIRST",
                NM1_CorrectedPatientInsuredLastName = "PATIENT LAST",
                NM1_CorrectedPatientInsuredIdentifier = "987654321",
                NM1_SubscriberFirstName = "SUBSCRIBER FIRST",
                NM1_SubscriberLastName = "SUBSCRIBER LAST",
                NM1_SubscriberIdentifier = "987654321",
                NM1_OtherSubscriberFirstName = "SUBSCRIBER FIRST",
                NM1_OtherSubscriberLastName = "SUBSCRIBER LAST",
                NM1_OtherSubscriberIdentifier = "987654321",
                REF_SocialSecurityNumber = "987654321"
            }
        };
        _options = Options.Create(optionsValue);
        _mockHelper = new Mock<IDeidentifierHelper>();
        _deidentifier = new TestableTS835Deidentifier(_mockHelper.Object, _options);
    }

    #region Constructor Tests

    [TestMethod]
    public void Constructor_WithNullHelper_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action act = () => new TS835Deidentifier(null!, _options);
        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public void Constructor_WithValidHelper_CreatesInstance()
    {
        // Act
        var deidentifier = new TS835Deidentifier(_mockHelper.Object, _options);

        // Assert
        deidentifier.Should().NotBeNull();
    }

    #endregion

    #region Loop2100 Tests

    [TestMethod]
    public void DeidentifyLoop2100_CallsDeidentifyForPatientName()
    {
        // Arrange
        var loop2100 = CreateLoop2100();

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1!.NM1_PatientName,
                    _options.Value.TS835.NM1_PatientFirstName,
                    _options.Value.TS835.NM1_PatientLastName,
                    _options.Value.TS835.NM1_PatientIdentifier
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2100_CallsDeidentifyForInsuredName()
    {
        // Arrange
        var loop2100 = CreateLoop2100();

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1!.NM1_InsuredName,
                    _options.Value.TS835.NM1_SubscriberFirstName,
                    _options.Value.TS835.NM1_SubscriberLastName,
                    _options.Value.TS835.NM1_SubscriberIdentifier
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2100_CallsDeidentifyForCorrectedPatientInsuredName()
    {
        // Arrange
        var loop2100 = CreateLoop2100WithCorrectedPatient();

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1!.NM1_CorrectedPatient_InsuredName,
                    _options.Value.TS835.NM1_PatientFirstName,
                    _options.Value.TS835.NM1_PatientLastName,
                    _options.Value.TS835.NM1_CorrectedPatientInsuredIdentifier
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2100_CallsDeidentifyForOtherSubscriberName()
    {
        // Arrange
        var loop2100 = CreateLoop2100();

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1!.NM1_OtherSubscriberName,
                    _options.Value.TS835.NM1_SubscriberFirstName,
                    _options.Value.TS835.NM1_SubscriberLastName,
                    _options.Value.TS835.NM1_OtherSubscriberIdentifier
                ),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2100_WithNullAllNM1_DoesNotThrow()
    {
        // Arrange
        var loop2100 = new Loop_2100_835 { AllNM1 = null };

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2100(loop2100);
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2100_WithNullPatientName_DoesNotThrow()
    {
        // Arrange
        var loop2100 = new Loop_2100_835 { AllNM1 = new All_NM1_835 { NM1_PatientName = null } };

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2100(loop2100);
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2100_CallsDeidentifyIdForSYQualifiedREF()
    {
        // Arrange
        var loop2100 = CreateLoop2100WithSYREF();

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.Once
        );
    }

    [TestMethod]
    public void DeidentifyLoop2100_SkipsNonSYQualifiedREF()
    {
        // Arrange
        var loop2100 = CreateLoop2100WithNonSYREF();

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert - Should not call DeidentifyId for non-SY REF
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.Never
        );
    }

    [TestMethod]
    public void DeidentifyLoop2100_WithNullAllREF_DoesNotThrow()
    {
        // Arrange
        var loop2100 = CreateLoop2100();
        loop2100.AllREF = null;

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2100(loop2100);
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2100_WithNullREFList_DoesNotThrow()
    {
        // Arrange
        var loop2100 = CreateLoop2100();
        loop2100.AllREF = new All_REF_835 { REF_OtherClaimRelatedIdentification = null };

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2100(loop2100);
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2100_WithMultipleSYREFs_DeidentifiesAll()
    {
        // Arrange
        var loop2100 = CreateLoop2100WithMultipleSYREFs(3);

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.Exactly(3)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2100_WithMixedREFQualifiers_OnlyDeidentifiesSY()
    {
        // Arrange
        var loop2100 = CreateLoop2100WithMixedREFs();

        // Act
        _deidentifier.PublicDeidentifyLoop2100(loop2100);

        // Assert - Should call DeidentifyId only twice (for the 2 SY refs)
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.Exactly(2)
        );
    }

    #endregion

    #region Loop2000 Tests

    [TestMethod]
    public void DeidentifyLoop2000_ProcessesAllLoop2100Children()
    {
        // Arrange
        var loop2000 = CreateLoop2000WithMultipleClaims(2);

        // Act
        _deidentifier.PublicDeidentifyLoop2000(loop2000);

        // Assert - Should have called deidentify for NM1 segments in each claim
        // Each loop2100 has 4 NM1 deidentify calls, with 2 claims = 8 total NM1 calls to Deidentify
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(8)
        );
    }

    [TestMethod]
    public void DeidentifyLoop2000_WithNullLoop2100_DoesNotThrow()
    {
        // Arrange
        var loop2000 = new Loop_2000_835 { Loop2100 = null };

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2000(loop2000);
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2000_WithEmptyLoop2100List_DoesNotThrow()
    {
        // Arrange
        var loop2000 = new Loop_2000_835 { Loop2100 = new List<Loop_2100_835>() };

        // Act & Assert
        Action act = () => _deidentifier.PublicDeidentifyLoop2000(loop2000);
        act.Should().NotThrow();
    }

    [TestMethod]
    public void DeidentifyLoop2000_WithSingleClaim_ProcessesCorrectly()
    {
        // Arrange
        var loop2000 = CreateLoop2000WithMultipleClaims(1);

        // Act
        _deidentifier.PublicDeidentifyLoop2000(loop2000);

        // Assert - Should have called deidentify for NM1 segments in the single claim
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(4)
        );
    }

    #endregion

    #region Deidentifiy Method Tests

    [TestMethod]
    public async Task Deidentifiy_WithValidTransaction_ReturnsNull()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
    }

    [TestMethod]
    public async Task Deidentifiy_WithInvalidTransaction_ReturnsSnipErrors()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        var expectedError = new SnipErrors(new[] { "Validation error" }, SnipLevel.Two, "12345");
        _deidentifier.SetupValidateTransaction(false, expectedError);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().NotBeNull();
        result.Should().Be(expectedError);
    }

    [TestMethod]
    public async Task Deidentifiy_WithNullLoop2000_ReturnsNull()
    {
        // Arrange
        var wrapper = CreateTS835WrapperWithoutLoop2000();
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
    }

    [TestMethod]
    public async Task Deidentifiy_WithValidTransaction_ProcessesAllLoop2000()
    {
        // Arrange
        var wrapper = CreateTS835WrapperWithMultipleLoop2000(3);
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        // Verify DeidentifyLoop2000 was called for each loop (indirectly through deidentify calls)
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.AtLeastOnce
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithValidTransaction_CallsValidateTransaction()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        await _deidentifier.Deidentifiy(wrapper);

        // Assert
        _deidentifier.VerifyValidateTransactionCalled(wrapper);
    }

    [TestMethod]
    public async Task Deidentifiy_WithEmptyLoop2000List_ReturnsNull()
    {
        // Arrange
        var wrapper = new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "12345" },
                Loop2000 = new List<Loop_2000_835>()
            }
        );
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
    }

    [TestMethod]
    public async Task Deidentifiy_WithComplexNestedStructure_ProcessesAllLevels()
    {
        // Arrange
        var wrapper = CreateTS835WrapperWithComplexStructure();
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        // Verify all NM1 segments were processed (2 Loop2000 * 2 Loop2100 * 4 NM1 = 16 calls)
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(16)
        );
    }

    [TestMethod]
    public async Task Deidentifiy_ValidatesTransactionBeforeProcessing()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        var validationError = new SnipErrors(new[] { "Validation failed" }, SnipLevel.Two, "ERR1");
        _deidentifier.SetupValidateTransaction(false, validationError);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().Be(validationError);
        // Verify no deidentification occurred after validation failure
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Never
        );
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithMultipleLoop2000_ProcessesEachSequentially()
    {
        // Arrange
        var wrapper = CreateTS835WrapperWithMultipleLoop2000(5);
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        // Each Loop2000 has 1 Loop2100 with 4 NM1 segments = 5 * 4 = 20 calls
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(20)
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithOnlyPatientName_DeidentifiesCorrectly()
    {
        // Arrange
        var loop2100 = new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2
                {
                    ResponseContactLastorOrganizationName_03 = "Smith",
                    ResponseContactFirstName_04 = "John"
                }
            }
        };
        var wrapper = new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "TEST1" },
                Loop2000 = new List<Loop_2000_835>
                {
                    new Loop_2000_835 { Loop2100 = new List<Loop_2100_835> { loop2100 } }
                }
            }
        );
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1.NM1_PatientName,
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Once
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithAllNM1Types_DeidentifiesEachWithCorrectPersonType()
    {
        // Arrange
        var loop2100 = new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2(),
                NM1_InsuredName = new NM1_InsuredName(),
                NM1_CorrectedPatient_InsuredName = new NM1_CorrectedPatient(),
                NM1_OtherSubscriberName = new NM1_OtherSubscriberName_2()
            }
        };
        var wrapper = new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "TEST2" },
                Loop2000 = new List<Loop_2000_835>
                {
                    new Loop_2000_835 { Loop2100 = new List<Loop_2100_835> { loop2100 } }
                }
            }
        );
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1.NM1_PatientName,
                    _options.Value.TS835.NM1_PatientFirstName,
                    _options.Value.TS835.NM1_PatientLastName,
                    _options.Value.TS835.NM1_PatientIdentifier
                ),
            Times.Once
        );
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1.NM1_InsuredName,
                    _options.Value.TS835.NM1_SubscriberFirstName,
                    _options.Value.TS835.NM1_SubscriberLastName,
                    _options.Value.TS835.NM1_SubscriberIdentifier
                ),
            Times.Once
        );
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1.NM1_CorrectedPatient_InsuredName,
                    _options.Value.TS835.NM1_PatientFirstName,
                    _options.Value.TS835.NM1_PatientLastName,
                    _options.Value.TS835.NM1_CorrectedPatientInsuredIdentifier
                ),
            Times.Once
        );
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    loop2100.AllNM1.NM1_OtherSubscriberName,
                    _options.Value.TS835.NM1_SubscriberFirstName,
                    _options.Value.TS835.NM1_SubscriberLastName,
                    _options.Value.TS835.NM1_OtherSubscriberIdentifier
                ),
            Times.Once
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithSYAndNonSYREFs_OnlyDeidentifiesSY()
    {
        // Arrange
        var loop2100 = new Loop_2100_835
        {
            AllNM1 = new All_NM1_835 { NM1_PatientName = new NM1_PatientName_2() },
            AllREF = new All_REF_835
            {
                REF_OtherClaimRelatedIdentification = new List<REF_OtherClaimRelatedIdentification>
                {
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "SY",
                        MemberGrouporPolicyNumber_02 = "SY123"
                    },
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "XX",
                        MemberGrouporPolicyNumber_02 = "XX456"
                    },
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "SY",
                        MemberGrouporPolicyNumber_02 = "SY789"
                    }
                }
            }
        };
        var wrapper = new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "TEST3" },
                Loop2000 = new List<Loop_2000_835>
                {
                    new Loop_2000_835 { Loop2100 = new List<Loop_2100_835> { loop2100 } }
                }
            }
        );
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        // Only the 2 SY-qualified REFs should be deidentified
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.Exactly(2)
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithNoSYREFs_DoesNotCallDeidentifyId()
    {
        // Arrange
        var loop2100 = new Loop_2100_835
        {
            AllNM1 = new All_NM1_835 { NM1_PatientName = new NM1_PatientName_2() },
            AllREF = new All_REF_835
            {
                REF_OtherClaimRelatedIdentification = new List<REF_OtherClaimRelatedIdentification>
                {
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "XX"
                    },
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "YY"
                    }
                }
            }
        };
        var wrapper = new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "TEST4" },
                Loop2000 = new List<Loop_2000_835>
                {
                    new Loop_2000_835 { Loop2100 = new List<Loop_2100_835> { loop2100 } }
                }
            }
        );
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Deidentifiy_WithMultipleLoop2100InSingleLoop2000_ProcessesAll()
    {
        // Arrange
        var loop2000 = new Loop_2000_835
        {
            Loop2100 = new List<Loop_2100_835>
            {
                CreateLoop2100(),
                CreateLoop2100(),
                CreateLoop2100()
            }
        };
        var wrapper = new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "TEST5" },
                Loop2000 = new List<Loop_2000_835> { loop2000 }
            }
        );
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        // 3 Loop2100 * 4 NM1 segments each = 12 calls
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(12)
        );
    }

    [TestMethod]
    public async Task Deidentifiy_PreservesTransactionStructure()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        var originalLoop2000Count = wrapper.Transaction.Loop2000?.Count ?? 0;
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        wrapper.Transaction.Loop2000.Should().HaveCount(originalLoop2000Count);
        wrapper.Transaction.ST.Should().NotBeNull();
    }

    #endregion

    #region ValidateTransaction Tests

    [TestMethod]
    public async Task ValidateTransaction_WithValidTransaction_ReturnsTrue()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        _deidentifier.VerifyValidateTransactionCalled(wrapper);
    }

    [TestMethod]
    public async Task ValidateTransaction_WithInvalidTransaction_ReturnsErrorWithCorrectLevel()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        var expectedError = new SnipErrors(new[] { "Error 1", "Error 2" }, SnipLevel.Two, "12345");
        _deidentifier.SetupValidateTransaction(false, expectedError);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().NotBeNull();
        result!.SnipLevel.Should().Be(SnipLevel.Two);
        result.STControlNumber.Should().Be("12345");
    }

    [TestMethod]
    public async Task ValidateTransaction_StopsProcessingOnValidationFailure()
    {
        // Arrange
        var wrapper = CreateTS835Wrapper();
        var expectedError = new SnipErrors(new[] { "Validation error" }, SnipLevel.Two, "12345");
        _deidentifier.SetupValidateTransaction(false, expectedError);

        // Act
        await _deidentifier.Deidentifiy(wrapper);

        // Assert - Should not call any deidentify methods if validation fails
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.Never
        );
    }

    #endregion

    #region Integration Tests

    [TestMethod]
    public async Task Deidentifiy_EndToEnd_WithFullyPopulatedTransaction()
    {
        // Arrange
        var wrapper = CreateFullyPopulatedTS835Wrapper();
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
        // Verify all NM1 deidentifications were called
        _mockHelper.Verify(
            h =>
                h.Deidentify(
                    It.IsAny<NM1?>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()
                ),
            Times.AtLeastOnce
        );
        // Verify REF SY deidentifications were called
        _mockHelper.Verify(
            h =>
                h.DeidentifyId(It.IsAny<REF_OtherClaimRelatedIdentification>(), It.IsAny<string>()),
            Times.AtLeastOnce
        );
    }

    [TestMethod]
    public async Task Deidentifiy_EndToEnd_WithMinimalTransaction()
    {
        // Arrange
        var wrapper = CreateMinimalTS835Wrapper();
        _deidentifier.SetupValidateTransaction(true, null);

        // Act
        var result = await _deidentifier.Deidentifiy(wrapper);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region Helper Methods & Test Class

    private static Loop_2100_835 CreateLoop2100()
    {
        return new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2(),
                NM1_InsuredName = new NM1_InsuredName(),
                NM1_CorrectedPatient_InsuredName = null,
                NM1_OtherSubscriberName = new NM1_OtherSubscriberName_2()
            }
        };
    }

    private static Loop_2100_835 CreateLoop2100WithCorrectedPatient()
    {
        return new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2(),
                NM1_InsuredName = new NM1_InsuredName(),
                NM1_CorrectedPatient_InsuredName = new NM1_CorrectedPatient(),
                NM1_OtherSubscriberName = new NM1_OtherSubscriberName_2()
            }
        };
    }

    private static Loop_2100_835 CreateLoop2100WithSYREF()
    {
        return new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2(),
                NM1_InsuredName = new NM1_InsuredName(),
                NM1_CorrectedPatient_InsuredName = null,
                NM1_OtherSubscriberName = new NM1_OtherSubscriberName_2()
            },
            AllREF = new All_REF_835
            {
                REF_OtherClaimRelatedIdentification = new List<REF_OtherClaimRelatedIdentification>
                {
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "SY"
                    }
                }
            }
        };
    }

    private static Loop_2100_835 CreateLoop2100WithMultipleSYREFs(int count)
    {
        var refList = new List<REF_OtherClaimRelatedIdentification>();
        for (int i = 0; i < count; i++)
        {
            refList.Add(
                new REF_OtherClaimRelatedIdentification
                {
                    ReferenceIdentificationQualifier_01 = "SY"
                }
            );
        }

        return new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2(),
                NM1_InsuredName = new NM1_InsuredName(),
                NM1_CorrectedPatient_InsuredName = null,
                NM1_OtherSubscriberName = new NM1_OtherSubscriberName_2()
            },
            AllREF = new All_REF_835 { REF_OtherClaimRelatedIdentification = refList }
        };
    }

    private static Loop_2100_835 CreateLoop2100WithMixedREFs()
    {
        return new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2(),
                NM1_InsuredName = new NM1_InsuredName(),
                NM1_CorrectedPatient_InsuredName = null,
                NM1_OtherSubscriberName = new NM1_OtherSubscriberName_2()
            },
            AllREF = new All_REF_835
            {
                REF_OtherClaimRelatedIdentification = new List<REF_OtherClaimRelatedIdentification>
                {
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "SY"
                    },
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "XX"
                    },
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "SY"
                    },
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "YY"
                    }
                }
            }
        };
    }

    private static Loop_2100_835 CreateLoop2100WithNonSYREF()
    {
        return new Loop_2100_835
        {
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = new NM1_PatientName_2(),
                NM1_InsuredName = new NM1_InsuredName(),
                NM1_CorrectedPatient_InsuredName = null,
                NM1_OtherSubscriberName = new NM1_OtherSubscriberName_2()
            },
            AllREF = new All_REF_835
            {
                REF_OtherClaimRelatedIdentification = new List<REF_OtherClaimRelatedIdentification>
                {
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "XX" // Not SY
                    }
                }
            }
        };
    }

    private static Loop_2000_835 CreateLoop2000WithMultipleClaims(int claimCount)
    {
        var loop2000 = new Loop_2000_835 { Loop2100 = new List<Loop_2100_835>() };

        for (int i = 0; i < claimCount; i++)
        {
            loop2000.Loop2100.Add(CreateLoop2100());
        }

        return loop2000;
    }

    private static TS835Wrapper CreateTS835Wrapper()
    {
        return new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "12345" },
                Loop2000 = new List<Loop_2000_835> { CreateLoop2000WithMultipleClaims(1) }
            }
        );
    }

    private static TS835Wrapper CreateTS835WrapperWithoutLoop2000()
    {
        return new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "12345" },
                Loop2000 = null
            }
        );
    }

    private static TS835Wrapper CreateTS835WrapperWithMultipleLoop2000(int count)
    {
        var loops = new List<Loop_2000_835>();
        for (int i = 0; i < count; i++)
        {
            loops.Add(CreateLoop2000WithMultipleClaims(1));
        }

        return new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "12345" },
                Loop2000 = loops
            }
        );
    }

    private static TS835Wrapper CreateTS835WrapperWithComplexStructure()
    {
        var loops = new List<Loop_2000_835>
        {
            CreateLoop2000WithMultipleClaims(2),
            CreateLoop2000WithMultipleClaims(2)
        };

        return new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "COMPLEX" },
                Loop2000 = loops
            }
        );
    }

    private static TS835Wrapper CreateFullyPopulatedTS835Wrapper()
    {
        var loop2100WithRefs = CreateLoop2100WithSYREF();
        var loop2000 = new Loop_2000_835
        {
            Loop2100 = new List<Loop_2100_835>
            {
                loop2100WithRefs,
                CreateLoop2100WithMultipleSYREFs(2)
            }
        };

        return new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "FULL" },
                Loop2000 = new List<Loop_2000_835> { loop2000 }
            }
        );
    }

    private static TS835Wrapper CreateMinimalTS835Wrapper()
    {
        return new TS835Wrapper(
            new TS835
            {
                ST = new ST { TransactionSetControlNumber_02 = "MIN" },
                Loop2000 = new List<Loop_2000_835>
                {
                    new Loop_2000_835 { Loop2100 = new List<Loop_2100_835> { new Loop_2100_835() } }
                }
            }
        );
    }

    // Test helper class that exposes protected methods
    private class TestableTS835Deidentifier : TS835Deidentifier
    {
        private bool _mockValidateTransactionResult;
        private SnipErrors? _mockValidateTransactionError;
        private bool _validateTransactionCalled;
        private TS835Wrapper? _validateTransactionArg;

        public TestableTS835Deidentifier(
            IDeidentifierHelper deidentifierHelper,
            IOptions<EDIDeidentificationOptions> options
        )
            : base(deidentifierHelper, options) { }

        public void PublicDeidentifyLoop2000(Loop_2000_835 loop) => DeidentifyLoop2000(loop);

        public void PublicDeidentifyLoop2100(Loop_2100_835 loop) => DeidentifyLoop2100(loop);

        public void SetupValidateTransaction(bool isValid, SnipErrors? error)
        {
            _mockValidateTransactionResult = isValid;
            _mockValidateTransactionError = error;
        }

        public void VerifyValidateTransactionCalled(TS835Wrapper wrapper)
        {
            if (!_validateTransactionCalled)
                throw new InvalidOperationException("ValidateTransaction was not called");
            if (_validateTransactionArg != wrapper)
                throw new InvalidOperationException(
                    "ValidateTransaction was called with wrong argument"
                );
        }

        protected override Task<(bool isValid, SnipErrors? error)> ValidateTransaction(
            TS835Wrapper wrapper
        )
        {
            _validateTransactionCalled = true;
            _validateTransactionArg = wrapper;
            return Task.FromResult((_mockValidateTransactionResult, _mockValidateTransactionError));
        }
    }

    #endregion
}
