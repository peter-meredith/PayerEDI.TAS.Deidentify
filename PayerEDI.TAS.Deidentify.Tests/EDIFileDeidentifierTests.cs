using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Framework.Readers;
using EdiFabric.Framework.Writers;
using EdiFabric.Templates.Hipaa5010;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Reflection;

namespace PayerEDI.TAS.Deidentify.Tests;

[TestClass]
public class EDIFileDeidentifierTests
{
    
    private Mock<ILogger<EDIFileDeidentifier>> _mockLogger = null!;    
    private Mock<IX12NWriterBuilder> _mockWriterBuilder = null!;
    private Mock<IX12NReaderBuilder> _mockReaderBuilder = null!;
    private Mock<IEdiItemReader> _mockEdiItemReader = null!;
    private Mock<ITransactionProcessor> _mockTransactionProcessor = null!;
    private IOptions<EDIDeidentificationOptions> _options = null!;

    public EDIFileDeidentifierTests() {
        
    }

    public EDIFileDeidentifierTests(IOptions<EDIDeidentificationOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
    }

    [TestInitialize]
    public void Setup()
    {
        _mockLogger = new Mock<ILogger<EDIFileDeidentifier>>();        
        _mockWriterBuilder = new Mock<IX12NWriterBuilder>();
        _mockReaderBuilder = new Mock<IX12NReaderBuilder>();
        _mockEdiItemReader = new Mock<IEdiItemReader>();
        _mockTransactionProcessor = new Mock<ITransactionProcessor>();               
    }

    #region Constructor Tests    

    [TestMethod]
    public void Constructor_WithNullWriterBuilder_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action act = () => new EDIFileDeidentifier(
            _mockLogger.Object,            
            null!,
            _mockReaderBuilder.Object,
            _mockEdiItemReader.Object,
            _mockTransactionProcessor.Object
        );
        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public void Constructor_WithNullReaderBuilder_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action act = () => new EDIFileDeidentifier(
            _mockLogger.Object,            
            _mockWriterBuilder.Object,
            null!,
            _mockEdiItemReader.Object,
            _mockTransactionProcessor.Object
        );
        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public void Constructor_WithNullEdiItemReader_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action act = () => new EDIFileDeidentifier(
            _mockLogger.Object,
            _options,
            _mockWriterBuilder.Object,
            _mockReaderBuilder.Object,
            null!,
            _mockTransactionProcessor.Object
        );
        act.Should().Throw<ArgumentNullException>();
    }

    [TestMethod]
    public void Constructor_WithNullTransactionProcessor_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action act = () => new EDIFileDeidentifier(
            _mockLogger.Object,
            _options,
            _mockWriterBuilder.Object,
            _mockReaderBuilder.Object,
            _mockEdiItemReader.Object,
            null!
        );
        act.Should().Throw<ArgumentNullException>();
    }    

    [TestMethod]
    public void Constructor_WithValidParameters_CreatesInstance()
    {
        // Act
        var deidentifier = new EDIFileDeidentifier(
            _mockLogger.Object,            
            _mockWriterBuilder.Object,
            _mockReaderBuilder.Object,
            _mockEdiItemReader.Object,
            _mockTransactionProcessor.Object
        );

        // Assert
        deidentifier.Should().NotBeNull();
    }

    #endregion

    #region Deidentify Method Tests

    [TestMethod]
    public async Task Deidentify_WithNullInputStream_ThrowsArgumentNullException()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var outputStream = new MemoryStream();

        // Act
        Func<Task> act = async () =>
        {
            await foreach (var _ in deidentifier.Deidentify(null!, outputStream, CancellationToken.None)) { }
        };

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [TestMethod]
    public async Task Deidentify_WithNonReadableStream_ThrowsNotSupportedException()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var mockInputStream = new Mock<Stream>();
        mockInputStream.Setup(s => s.CanRead).Returns(false);
        var outputStream = new MemoryStream();

        // Act
        Func<Task> act = async () =>
        {
            await foreach (var _ in deidentifier.Deidentify(mockInputStream.Object, outputStream, CancellationToken.None)) { }
        };

        // Assert
        await act.Should().ThrowAsync<NotSupportedException>().WithMessage("*reading*");
    }

    [TestMethod]
    public async Task Deidentify_WithNonWritableStream_ThrowsNotSupportedException()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var inputStream = new MemoryStream();
        var mockOutputStream = new Mock<Stream>();
        mockOutputStream.Setup(s => s.CanWrite).Returns(false);

        // Act
        Func<Task> act = async () =>
        {
            await foreach (var _ in deidentifier.Deidentify(inputStream, mockOutputStream.Object, CancellationToken.None)) { }
        };

        // Assert
        await act.Should().ThrowAsync<NotSupportedException>().WithMessage("*writing*");
    }

    [TestMethod]
    public async Task Deidentify_WithEmptyStream_ReturnsNoErrors()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var inputStream = new MemoryStream();
        var outputStream = new MemoryStream();
        var mockReader = new Mock<IX12NReaderAdapter>();
        var mockWriter = new Mock<IX12NWriter>();

        _mockReaderBuilder.Setup(b => b.BuildReader(It.IsAny<Stream>(), It.IsAny<Func<ISA, GS, ST, TypeInfo>>(), It.IsAny<X12ReaderSettings>()))
            .Returns(mockReader.Object);
        _mockWriterBuilder.Setup(b => b.BuildWriter(It.IsAny<Stream>(), It.IsAny<X12WriterSettings?>()))
            .Returns(mockWriter.Object);
        _mockEdiItemReader.Setup(r => r.ReadNextItemAsync(It.IsAny<IX12NReaderAdapter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IEdiItem?, EdiFabric.Core.Model.Edi.ErrorContexts.ReaderErrorContext?, string?)?)null);

        // Act
        var errors = new List<SnipErrors>();
        await foreach (var error in deidentifier.Deidentify(inputStream, outputStream, CancellationToken.None))
        {
            errors.Add(error);
        }

        // Assert
        errors.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Deidentify_WithReaderException_YieldsSnipError()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var inputStream = new MemoryStream();
        var outputStream = new MemoryStream();
        var mockReader = new Mock<IX12NReaderAdapter>();
        var mockWriter = new Mock<IX12NWriter>();

        _mockReaderBuilder.Setup(b => b.BuildReader(It.IsAny<Stream>(), It.IsAny<Func<ISA, GS, ST, TypeInfo>>(), It.IsAny<X12ReaderSettings>()))
            .Returns(mockReader.Object);
        _mockWriterBuilder.Setup(b => b.BuildWriter(It.IsAny<Stream>(), It.IsAny<EdiFabric.Framework.Writers.X12WriterSettings?>()))
            .Returns(mockWriter.Object);

        // First call returns exception, second returns null to end loop
        _mockEdiItemReader.SetupSequence(r => r.ReadNextItemAsync(It.IsAny<IX12NReaderAdapter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IEdiItem?, EdiFabric.Core.Model.Edi.ErrorContexts.ReaderErrorContext?, string?))(null, null, "Test exception message"))
            .ReturnsAsync(((IEdiItem?, EdiFabric.Core.Model.Edi.ErrorContexts.ReaderErrorContext?, string?)?)null);

        // Act
        var errors = new List<SnipErrors>();
        await foreach (var error in deidentifier.Deidentify(inputStream, outputStream, CancellationToken.None))
        {
            errors.Add(error);
        }

        // Assert
        errors.Should().HaveCount(1);
        errors[0].ErrorMessages.Should().Contain("Test exception message");
        errors[0].SnipLevel.Should().Be(SnipLevel.One);
    }

    [TestMethod]
    public async Task Deidentify_WithValidItem_ProcessesThroughTransactionProcessor()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var inputStream = new MemoryStream();
        var outputStream = new MemoryStream();
        var mockReader = new Mock<IX12NReaderAdapter>();
        var mockWriter = new Mock<IX12NWriter>();
        var mockItem = new Mock<IEdiItem>();

        _mockReaderBuilder.Setup(b => b.BuildReader(It.IsAny<Stream>(), It.IsAny<Func<ISA, GS, ST, TypeInfo>>(), It.IsAny<X12ReaderSettings>()))
            .Returns(mockReader.Object);
        _mockWriterBuilder.Setup(b => b.BuildWriter(It.IsAny<Stream>(), It.IsAny<EdiFabric.Framework.Writers.X12WriterSettings?>()))
            .Returns(mockWriter.Object);

        // First call returns item, second returns null to end loop
        _mockEdiItemReader.SetupSequence(r => r.ReadNextItemAsync(It.IsAny<IX12NReaderAdapter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IEdiItem?, EdiFabric.Core.Model.Edi.ErrorContexts.ReaderErrorContext?, string?))(mockItem.Object, null, null))
            .ReturnsAsync(((IEdiItem?, EdiFabric.Core.Model.Edi.ErrorContexts.ReaderErrorContext?, string?)?)null);

        _mockTransactionProcessor.Setup(p => p.ProcessItemAsync(It.IsAny<IEdiItem>(), It.IsAny<IX12NWriter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SnipErrors?)null);

        // Act
        var errors = new List<SnipErrors>();
        await foreach (var error in deidentifier.Deidentify(inputStream, outputStream, CancellationToken.None))
        {
            errors.Add(error);
        }

        // Assert
        errors.Should().BeEmpty();
        _mockTransactionProcessor.Verify(p => p.ProcessItemAsync(mockItem.Object, mockWriter.Object, It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task Deidentify_WithProcessingError_YieldsSnipError()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var inputStream = new MemoryStream();
        var outputStream = new MemoryStream();
        var mockReader = new Mock<IX12NReaderAdapter>();
        var mockWriter = new Mock<IX12NWriter>();
        var mockItem = new Mock<IEdiItem>();
        var processingError = new SnipErrors(["Processing error"], SnipLevel.Two);

        _mockReaderBuilder.Setup(b => b.BuildReader(It.IsAny<Stream>(), It.IsAny<Func<ISA, GS, ST, TypeInfo>>(), It.IsAny<X12ReaderSettings>()))
            .Returns(mockReader.Object);
        _mockWriterBuilder.Setup(b => b.BuildWriter(It.IsAny<Stream>(), It.IsAny<EdiFabric.Framework.Writers.X12WriterSettings?>()))
            .Returns(mockWriter.Object);

        _mockEdiItemReader.SetupSequence(r => r.ReadNextItemAsync(It.IsAny<IX12NReaderAdapter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IEdiItem?, EdiFabric.Core.Model.Edi.ErrorContexts.ReaderErrorContext?, string?))(mockItem.Object, null, null))
            .ReturnsAsync(((IEdiItem?, EdiFabric.Core.Model.Edi.ErrorContexts.ReaderErrorContext?, string?)?)null);

        _mockTransactionProcessor.Setup(p => p.ProcessItemAsync(It.IsAny<IEdiItem>(), It.IsAny<IX12NWriter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(processingError);

        // Act
        var errors = new List<SnipErrors>();
        await foreach (var error in deidentifier.Deidentify(inputStream, outputStream, CancellationToken.None))
        {
            errors.Add(error);
        }

        // Assert
        errors.Should().HaveCount(1);
        errors[0].Should().Be(processingError);
    }

    [TestMethod]
    public async Task Deidentify_WithCancellationToken_ThrowsOperationCanceledException()
    {
        // Arrange
        var deidentifier = CreateDeidentifier();
        var inputStream = new MemoryStream();
        var outputStream = new MemoryStream();
        var mockReader = new Mock<IX12NReaderAdapter>();
        var mockWriter = new Mock<IX12NWriter>();
        var cts = new CancellationTokenSource();

        _mockReaderBuilder.Setup(b => b.BuildReader(It.IsAny<Stream>(), It.IsAny<Func<ISA, GS, ST, TypeInfo>>(), It.IsAny<X12ReaderSettings>()))
            .Returns(mockReader.Object);
        _mockWriterBuilder.Setup(b => b.BuildWriter(It.IsAny<Stream>(), It.IsAny<EdiFabric.Framework.Writers.X12WriterSettings?>()))
            .Returns(mockWriter.Object);

        _mockEdiItemReader.Setup(r => r.ReadNextItemAsync(It.IsAny<IX12NReaderAdapter>(), It.IsAny<CancellationToken>()))
            .Returns(async (IX12NReaderAdapter reader, CancellationToken ct) =>
            {
                await Task.Delay(100, ct);
                return (null, null, null);
            });

        cts.Cancel();

        // Act
        Func<Task> act = async () =>
        {
            await foreach (var _ in deidentifier.Deidentify(inputStream, outputStream, cts.Token)) { }
        };

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    #endregion

    #region TypeFactory Tests

    [TestMethod]
    public void TypeFactory_With837P_ReturnsTS837PType()
    {
        // Arrange
        var isa = new ISA();
        var gs = new GS { VersionAndRelease_8 = "005010X222A1" };
        var st = new ST { TransactionSetIdentifierCode_01 = "837" };

        // Act
        var result = EDIFileDeidentifier.TypeFactory(isa, gs, st);

        // Assert
        result.Should().Be(typeof(TS837P).GetTypeInfo());
    }

    [TestMethod]
    public void TypeFactory_With837I_ReturnsTS837IType()
    {
        // Arrange
        var isa = new ISA();
        var gs = new GS { VersionAndRelease_8 = "005010X223A2" };
        var st = new ST { TransactionSetIdentifierCode_01 = "837" };

        // Act
        var result = EDIFileDeidentifier.TypeFactory(isa, gs, st);

        // Assert
        result.Should().Be(typeof(TS837I).GetTypeInfo());
    }

    [TestMethod]
    public void TypeFactory_With837D_ReturnsTS837DType()
    {
        // Arrange
        var isa = new ISA();
        var gs = new GS { VersionAndRelease_8 = "005010X224A2" };
        var st = new ST { TransactionSetIdentifierCode_01 = "837" };

        // Act
        var result = EDIFileDeidentifier.TypeFactory(isa, gs, st);

        // Assert
        result.Should().Be(typeof(TS837D).GetTypeInfo());
    }

    [TestMethod]
    public void TypeFactory_With835_ReturnsTS835Type()
    {
        // Arrange
        var isa = new ISA();
        var gs = new GS { VersionAndRelease_8 = "005010X221A1" };
        var st = new ST { TransactionSetIdentifierCode_01 = "835" };

        // Act
        var result = EDIFileDeidentifier.TypeFactory(isa, gs, st);

        // Assert
        result.Should().Be(typeof(TS835).GetTypeInfo());
    }

    [TestMethod]
    public void TypeFactory_WithUnsupportedType_ThrowsUnsupportedTransactionTypeException()
    {
        // Arrange
        var isa = new ISA();
        var gs = new GS { VersionAndRelease_8 = "005010X999Z9" };
        var st = new ST { TransactionSetIdentifierCode_01 = "999", TransactionSetControlNumber_02 = "0001" };

        // Act
        Action act = () => EDIFileDeidentifier.TypeFactory(isa, gs, st);

        // Assert
        act.Should().Throw<UnsupportedTransactionTypeException>();
    }

    #endregion

    #region Helper Methods

    private EDIFileDeidentifier CreateDeidentifier()
    {
        return new EDIFileDeidentifier(
            _mockLogger.Object,            
            _mockWriterBuilder.Object,
            _mockReaderBuilder.Object,
            _mockEdiItemReader.Object,
            _mockTransactionProcessor.Object
        );
    }

    #endregion
}
