using PayerEDI.TAS.Deidentify.TransactionDeidentifiers;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;
using FluentAssertions;
using Moq;

namespace PayerEDI.TAS.Deidentify.Tests;

[TestClass]
public class TransactionProcessorTests
{
    private Mock<ITransactionDeidentifier<TS837PWrapper>> _ts837PDeidentifier = null!;
    private Mock<ITransactionDeidentifier<TS837IWrapper>> _ts837IDeidentifier = null!;
    private Mock<ITransactionDeidentifier<TS837DWrapper>> _ts837DDeidentifier = null!;
    private Mock<ITransactionDeidentifier<TS835Wrapper>> _ts835Deidentifier = null!;
    private Mock<IX12NWriter> _writer = null!;
    private TransactionProcessor _processor = null!;

    [TestInitialize]
    public void Setup()
    {
        _ts837PDeidentifier = new Mock<ITransactionDeidentifier<TS837PWrapper>>();
        _ts837IDeidentifier = new Mock<ITransactionDeidentifier<TS837IWrapper>>();
        _ts837DDeidentifier = new Mock<ITransactionDeidentifier<TS837DWrapper>>();
        _ts835Deidentifier = new Mock<ITransactionDeidentifier<TS835Wrapper>>();
        _writer = new Mock<IX12NWriter>();

        _processor = new TransactionProcessor(
            _ts837PDeidentifier.Object,
            _ts837IDeidentifier.Object,
            _ts837DDeidentifier.Object,
            _ts835Deidentifier.Object
        );
    }

    #region Constructor Tests

    [TestMethod]
    public void Constructor_WithNullTS837PDeidentifier_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () =>
            new TransactionProcessor(
                null!,
                _ts837IDeidentifier.Object,
                _ts837DDeidentifier.Object,
                _ts835Deidentifier.Object
            );

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("ts837P_Deidentifier");
    }

    [TestMethod]
    public void Constructor_WithNullTS837IDeidentifier_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () =>
            new TransactionProcessor(
                _ts837PDeidentifier.Object,
                null!,
                _ts837DDeidentifier.Object,
                _ts835Deidentifier.Object
            );

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("ts837I_Deidentifier");
    }

    [TestMethod]
    public void Constructor_WithNullTS837DDeidentifier_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () =>
            new TransactionProcessor(
                _ts837PDeidentifier.Object,
                _ts837IDeidentifier.Object,
                null!,
                _ts835Deidentifier.Object
            );

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("ts837D_Deidentifier");
    }

    [TestMethod]
    public void Constructor_WithNullTS835Deidentifier_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () =>
            new TransactionProcessor(
                _ts837PDeidentifier.Object,
                _ts837IDeidentifier.Object,
                _ts837DDeidentifier.Object,
                null!
            );

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("ts835_Deidentifier");
    }

    #endregion

    #region ProcessItemAsync - Argument Validation Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithNullItem_ShouldThrowArgumentNullException()
    {
        // Act
        Func<Task> act = async () => await _processor.ProcessItemAsync(null!, _writer.Object);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("item");
    }

    [TestMethod]
    public async Task ProcessItemAsync_WithNullWriter_ShouldThrowArgumentNullException()
    {
        // Arrange
        var item = new ISA();

        // Act
        Func<Task> act = async () => await _processor.ProcessItemAsync(item, null!);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("writer");
    }

    #endregion

    #region ProcessItemAsync - ISA Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithISA_ShouldWriteISAAndReturnNull()
    {
        // Arrange
        var isa = new ISA();

        // Act
        var result = await _processor.ProcessItemAsync(isa, _writer.Object);

        // Assert
        result.Should().BeNull();
        _writer.Verify(w => w.WriteAsync(isa), Times.Once);
    }

    #endregion

    #region ProcessItemAsync - GS Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithGS_ShouldWriteGSAndReturnNull()
    {
        // Arrange
        var gs = new GS();

        // Act
        var result = await _processor.ProcessItemAsync(gs, _writer.Object);

        // Assert
        result.Should().BeNull();
        _writer.Verify(w => w.WriteAsync(gs), Times.Once);
    }

    #endregion

    #region ProcessItemAsync - TS837P Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithTS837P_WithNoErrors_ShouldDeidentifyAndWrite()
    {
        // Arrange
        var ts837P = new TS837P();
        _ts837PDeidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS837PWrapper>()))
            .ReturnsAsync((SnipErrors?)null);

        // Act
        var result = await _processor.ProcessItemAsync(ts837P, _writer.Object);

        // Assert
        result.Should().BeNull();
        _ts837PDeidentifier.Verify(
            d => d.Deidentifiy(It.Is<TS837PWrapper>(w => w.Transaction == ts837P)),
            Times.Once
        );
        _writer.Verify(w => w.WriteAsync(ts837P), Times.Once);
    }

    [TestMethod]
    public async Task ProcessItemAsync_WithTS837P_WithErrors_ShouldReturnErrorsAndNotWrite()
    {
        // Arrange
        var ts837P = new TS837P();
        var expectedErrors = new SnipErrors(new[] { "Error 1" }, SnipLevel.Two);
        _ts837PDeidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS837PWrapper>()))
            .ReturnsAsync(expectedErrors);

        // Act
        var result = await _processor.ProcessItemAsync(ts837P, _writer.Object);

        // Assert
        result.Should().BeSameAs(expectedErrors);
        _ts837PDeidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS837PWrapper>()), Times.Once);
        _writer.Verify(w => w.WriteAsync(It.IsAny<EdiMessage>()), Times.Never);
    }

    #endregion

    #region ProcessItemAsync - TS837I Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithTS837I_WithNoErrors_ShouldDeidentifyAndWrite()
    {
        // Arrange
        var ts837I = new TS837I();
        _ts837IDeidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS837IWrapper>()))
            .ReturnsAsync((SnipErrors?)null);

        // Act
        var result = await _processor.ProcessItemAsync(ts837I, _writer.Object);

        // Assert
        result.Should().BeNull();
        _ts837IDeidentifier.Verify(
            d => d.Deidentifiy(It.Is<TS837IWrapper>(w => w.Transaction == ts837I)),
            Times.Once
        );
        _writer.Verify(w => w.WriteAsync(ts837I), Times.Once);
    }

    [TestMethod]
    public async Task ProcessItemAsync_WithTS837I_WithErrors_ShouldReturnErrorsAndNotWrite()
    {
        // Arrange
        var ts837I = new TS837I();
        var expectedErrors = new SnipErrors(new[] { "Error 1", "Error 2" }, SnipLevel.Two);
        _ts837IDeidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS837IWrapper>()))
            .ReturnsAsync(expectedErrors);

        // Act
        var result = await _processor.ProcessItemAsync(ts837I, _writer.Object);

        // Assert
        result.Should().BeSameAs(expectedErrors);
        _ts837IDeidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS837IWrapper>()), Times.Once);
        _writer.Verify(w => w.WriteAsync(It.IsAny<EdiMessage>()), Times.Never);
    }

    #endregion

    #region ProcessItemAsync - TS837D Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithTS837D_WithNoErrors_ShouldDeidentifyAndWrite()
    {
        // Arrange
        var ts837D = new TS837D();
        _ts837DDeidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS837DWrapper>()))
            .ReturnsAsync((SnipErrors?)null);

        // Act
        var result = await _processor.ProcessItemAsync(ts837D, _writer.Object);

        // Assert
        result.Should().BeNull();
        _ts837DDeidentifier.Verify(
            d => d.Deidentifiy(It.Is<TS837DWrapper>(w => w.Transaction == ts837D)),
            Times.Once
        );
        _writer.Verify(w => w.WriteAsync(ts837D), Times.Once);
    }

    [TestMethod]
    public async Task ProcessItemAsync_WithTS837D_WithErrors_ShouldReturnErrorsAndNotWrite()
    {
        // Arrange
        var ts837D = new TS837D();
        var expectedErrors = new SnipErrors(new[] { "Validation error" }, SnipLevel.Three);
        _ts837DDeidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS837DWrapper>()))
            .ReturnsAsync(expectedErrors);

        // Act
        var result = await _processor.ProcessItemAsync(ts837D, _writer.Object);

        // Assert
        result.Should().BeSameAs(expectedErrors);
        _ts837DDeidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS837DWrapper>()), Times.Once);
        _writer.Verify(w => w.WriteAsync(It.IsAny<EdiMessage>()), Times.Never);
    }

    #endregion

    #region ProcessItemAsync - TS835 Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithTS835_WithNoErrors_ShouldDeidentifyAndWrite()
    {
        // Arrange
        var ts835 = new TS835();
        _ts835Deidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS835Wrapper>()))
            .ReturnsAsync((SnipErrors?)null);

        // Act
        var result = await _processor.ProcessItemAsync(ts835, _writer.Object);

        // Assert
        result.Should().BeNull();
        _ts835Deidentifier.Verify(
            d => d.Deidentifiy(It.Is<TS835Wrapper>(w => w.Transaction == ts835)),
            Times.Once
        );
        _writer.Verify(w => w.WriteAsync(ts835), Times.Once);
    }

    [TestMethod]
    public async Task ProcessItemAsync_WithTS835_WithErrors_ShouldReturnErrorsAndNotWrite()
    {
        // Arrange
        var ts835 = new TS835();
        var expectedErrors = new SnipErrors(new[] { "Processing error" }, SnipLevel.One);
        _ts835Deidentifier
            .Setup(d => d.Deidentifiy(It.IsAny<TS835Wrapper>()))
            .ReturnsAsync(expectedErrors);

        // Act
        var result = await _processor.ProcessItemAsync(ts835, _writer.Object);

        // Assert
        result.Should().BeSameAs(expectedErrors);
        _ts835Deidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS835Wrapper>()), Times.Once);
        _writer.Verify(w => w.WriteAsync(It.IsAny<EdiMessage>()), Times.Never);
    }

    #endregion

    #region ProcessItemAsync - Unknown Transaction Type Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithUnknownTransactionType_ShouldReturnNull()
    {
        // Arrange - Using a different IEdiItem type that's not handled
        var unknownItem = new GE();

        // Act
        var result = await _processor.ProcessItemAsync(unknownItem, _writer.Object);

        // Assert
        result.Should().BeNull();
        _writer.Verify(w => w.WriteAsync(It.IsAny<EdiMessage>()), Times.Never);
        _ts837PDeidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS837PWrapper>()), Times.Never);
        _ts837IDeidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS837IWrapper>()), Times.Never);
        _ts837DDeidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS837DWrapper>()), Times.Never);
        _ts835Deidentifier.Verify(d => d.Deidentifiy(It.IsAny<TS835Wrapper>()), Times.Never);
    }

    #endregion

    #region CancellationToken Tests

    [TestMethod]
    public async Task ProcessItemAsync_WithCancellationToken_ShouldPassThroughWithoutError()
    {
        // Arrange
        var isa = new ISA();
        var cts = new CancellationTokenSource();

        // Act
        var result = await _processor.ProcessItemAsync(isa, _writer.Object, cts.Token);

        // Assert
        result.Should().BeNull();
        _writer.Verify(w => w.WriteAsync(isa), Times.Once);
    }

    #endregion
}
