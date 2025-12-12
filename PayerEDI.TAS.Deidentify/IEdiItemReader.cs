using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.ErrorContexts;

namespace PayerEDI.TAS.Deidentify;

/// <summary>
/// Service for reading EDI items from a stream.
/// </summary>
public interface IEdiItemReader
{
    /// <summary>
    /// Reads the next item from the EDI reader.
    /// </summary>
    /// <param name="reader">The EDI reader.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A tuple containing the item read and any errors encountered, or null if no more items.</returns>
    Task<(
        IEdiItem? item,
        ReaderErrorContext? errorContext,
        string? exceptionMessage
    )?> ReadNextItemAsync(IX12NReaderAdapter reader, CancellationToken cancellationToken = default);
}
