using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.ErrorContexts;
using EdiFabric.Core.Model.Edi.X12;
using FluentAssertions;
using Moq;

namespace PayerEDI.TAS.Deidentify.Tests;

[TestClass]
public class EdiItemReaderTests
{
    private EdiItemReader _reader = null!;
    private Mock<IX12NReaderAdapter> _mockReaderAdapter = null!;

    [TestInitialize]
    public void Setup()
    {
        _reader = new EdiItemReader();
        _mockReaderAdapter = new Mock<IX12NReaderAdapter>();
    }

    #region ReadNextItemAsync - Argument Validation Tests

    [TestMethod]
    public async Task ReadNextItemAsync_WithNullReader_ShouldThrowArgumentNullException()
    {
        // Act
        Func<Task> act = async () => await _reader.ReadNextItemAsync(null!);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("reader");
    }

    #endregion

    #region ReadNextItemAsync - Successful Read Tests

    [TestMethod]
    public async Task ReadNextItemAsync_WithSuccessfulRead_ShouldReturnItemAndNulls()
    {
        // Arrange
        var expectedItem = new ISA();
        _mockReaderAdapter.Setup(r => r.ReadAsync()).ReturnsAsync(true);
        _mockReaderAdapter.Setup(r => r.Item).Returns(expectedItem);

        // Act
        var result = await _reader.ReadNextItemAsync(_mockReaderAdapter.Object);

        // Assert
        result.Should().NotBeNull();
        result!.Value.item.Should().BeSameAs(expectedItem);
        result.Value.errorContext.Should().BeNull();
        result.Value.exceptionMessage.Should().BeNull();
    }

    [TestMethod]
    public async Task ReadNextItemAsync_WithGSItem_ShouldReturnItem()
    {
        // Arrange
        var expectedItem = new GS();
        _mockReaderAdapter.Setup(r => r.ReadAsync()).ReturnsAsync(true);
        _mockReaderAdapter.Setup(r => r.Item).Returns(expectedItem);

        // Act
        var result = await _reader.ReadNextItemAsync(_mockReaderAdapter.Object);

        // Assert
        result.Should().NotBeNull();
        result!.Value.item.Should().BeSameAs(expectedItem);
        result.Value.errorContext.Should().BeNull();
        result.Value.exceptionMessage.Should().BeNull();
    }

    #endregion

    #region ReadNextItemAsync - End of Stream Tests

    [TestMethod]
    public async Task ReadNextItemAsync_WhenNoMoreData_ShouldReturnNull()
    {
        // Arrange
        _mockReaderAdapter.Setup(r => r.ReadAsync()).ReturnsAsync(false);

        // Act
        var result = await _reader.ReadNextItemAsync(_mockReaderAdapter.Object);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region ReadNextItemAsync - UnsupportedTransactionTypeException Tests

    [TestMethod]
    public async Task ReadNextItemAsync_WithUnsupportedTransactionTypeException_ShouldCatchAndReturnMessage()
    {
        // Arrange
        var exceptionMessage = "Unsupported transaction type in st control number 12345";
        _mockReaderAdapter
            .Setup(r => r.ReadAsync())
            .ThrowsAsync(new UnsupportedTransactionTypeException(exceptionMessage));

        // Act
        var result = await _reader.ReadNextItemAsync(_mockReaderAdapter.Object);

        // Assert
        result.Should().NotBeNull();
        result!.Value.item.Should().BeNull();
        result.Value.errorContext.Should().BeNull();
        result.Value.exceptionMessage.Should().Be(exceptionMessage);
    }

    [TestMethod]
    public async Task ReadNextItemAsync_WithUnsupportedTransactionTypeException_ShouldNotThrow()
    {
        // Arrange
        _mockReaderAdapter
            .Setup(r => r.ReadAsync())
            .ThrowsAsync(new UnsupportedTransactionTypeException("Test error"));

        // Act
        Func<Task> act = async () => await _reader.ReadNextItemAsync(_mockReaderAdapter.Object);

        // Assert
        await act.Should().NotThrowAsync();
    }

    #endregion

    #region ReadNextItemAsync - CancellationToken Tests

    [TestMethod]
    public async Task ReadNextItemAsync_WithCancellationToken_ShouldPassThroughWithoutError()
    {
        // Arrange
        var expectedItem = new ISA();
        var cts = new CancellationTokenSource();
        _mockReaderAdapter.Setup(r => r.ReadAsync()).ReturnsAsync(true);
        _mockReaderAdapter.Setup(r => r.Item).Returns(expectedItem);

        // Act
        var result = await _reader.ReadNextItemAsync(_mockReaderAdapter.Object, cts.Token);

        // Assert
        result.Should().NotBeNull();
        result!.Value.item.Should().BeSameAs(expectedItem);
    }

    #endregion

    #region ReadNextItemAsync - Mixed Scenarios Tests

    [TestMethod]
    public async Task ReadNextItemAsync_WhenReadFailsAndExceptionOccurs_ShouldReturnExceptionMessage()
    {
        // Arrange
        var exceptionMessage = "Critical error";
        _mockReaderAdapter
            .Setup(r => r.ReadAsync())
            .ThrowsAsync(new UnsupportedTransactionTypeException(exceptionMessage));

        // Act
        var result = await _reader.ReadNextItemAsync(_mockReaderAdapter.Object);

        // Assert
        result.Should().NotBeNull();
        result!.Value.exceptionMessage.Should().Be(exceptionMessage);
        result.Value.item.Should().BeNull();
        result.Value.errorContext.Should().BeNull();
    }

    [TestMethod]
    public async Task ReadNextItemAsync_WithNonErrorContextItem_ShouldReturnItemWithNullErrorContext()
    {
        // Arrange
        var expectedItem = new GS();
        _mockReaderAdapter.Setup(r => r.ReadAsync()).ReturnsAsync(true);
        _mockReaderAdapter.Setup(r => r.Item).Returns(expectedItem);

        // Act
        var result = await _reader.ReadNextItemAsync(_mockReaderAdapter.Object);

        // Assert
        result.Should().NotBeNull();
        result!.Value.item.Should().BeSameAs(expectedItem);
        result.Value.errorContext.Should().BeNull();
    }

    #endregion
}
