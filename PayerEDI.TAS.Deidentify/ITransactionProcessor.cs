using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Core.Model.Edi;

namespace PayerEDI.TAS.Deidentify;

/// <summary>
/// Service for processing and deidentifying EDI transactions.
/// </summary>
public interface ITransactionProcessor
{
    /// <summary>
    /// Processes an EDI item by deidentifying transactions and writing to the output.
    /// </summary>
    /// <param name="item">The EDI item to process.</param>
    /// <param name="writer">The writer for outputting processed items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A SnipErrors object if errors occurred during processing, otherwise null.</returns>
    Task<SnipErrors?> ProcessItemAsync(
        IEdiItem item,
        IX12NWriter writer,
        CancellationToken cancellationToken = default
    );
}
