using PayerEDI.TAS.Deidentify.TransactionDeidentifiers;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify;

/// <summary>
/// Service for processing and deidentifying EDI transactions.
/// </summary>
public class TransactionProcessor : ITransactionProcessor
{
    private readonly ITransactionDeidentifier<TS837PWrapper> _ts837P_Deidentifier;
    private readonly ITransactionDeidentifier<TS837IWrapper> _ts837I_Deidentifier;
    private readonly ITransactionDeidentifier<TS837DWrapper> _ts837D_Deidentifier;
    private readonly ITransactionDeidentifier<TS835Wrapper> _ts835_Deidentifier;

    /// <summary>
    /// Initializes a new instance of the TransactionProcessor class.
    /// </summary>
    /// <param name="ts837P_Deidentifier">Deidentifier for 837P professional claim transactions.</param>
    /// <param name="ts837I_Deidentifier">Deidentifier for 837I institutional claim transactions.</param>
    /// <param name="ts837D_Deidentifier">Deidentifier for 837D dental claim transactions.</param>
    /// <param name="ts835_Deidentifier">Deidentifier for 835 health care claim payment/advice transactions.</param>
    public TransactionProcessor(
        ITransactionDeidentifier<TS837PWrapper> ts837P_Deidentifier,
        ITransactionDeidentifier<TS837IWrapper> ts837I_Deidentifier,
        ITransactionDeidentifier<TS837DWrapper> ts837D_Deidentifier,
        ITransactionDeidentifier<TS835Wrapper> ts835_Deidentifier
    )
    {
        ArgumentNullException.ThrowIfNull(ts837P_Deidentifier);
        ArgumentNullException.ThrowIfNull(ts837I_Deidentifier);
        ArgumentNullException.ThrowIfNull(ts837D_Deidentifier);
        ArgumentNullException.ThrowIfNull(ts835_Deidentifier);

        _ts837P_Deidentifier = ts837P_Deidentifier;
        _ts837I_Deidentifier = ts837I_Deidentifier;
        _ts837D_Deidentifier = ts837D_Deidentifier;
        _ts835_Deidentifier = ts835_Deidentifier;
    }

    /// <summary>
    /// Processes an EDI item by deidentifying transactions and writing to the output.
    /// </summary>
    /// <param name="item">The EDI item to process.</param>
    /// <param name="writer">The writer for outputting processed items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A SnipErrors object if errors occurred during processing, otherwise null.</returns>
    public async Task<SnipErrors?> ProcessItemAsync(
        IEdiItem item,
        IX12NWriter writer,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(writer);

        if (item is ISA isa)
        {
            await writer.WriteAsync(isa);
            return null;
        }

        if (item is GS gs)
        {
            await writer.WriteAsync(gs);
            return null;
        }

        SnipErrors? errors = null;

        if (item is TS837P ts837P)
        {
            errors = await _ts837P_Deidentifier.Deidentifiy(new TS837PWrapper(ts837P));
            if (errors is null)
                await writer.WriteAsync(ts837P);
        }
        else if (item is TS837I ts837I)
        {
            errors = await _ts837I_Deidentifier.Deidentifiy(new TS837IWrapper(ts837I));
            if (errors is null)
                await writer.WriteAsync(ts837I);
        }
        else if (item is TS837D ts837D)
        {
            errors = await _ts837D_Deidentifier.Deidentifiy(new TS837DWrapper(ts837D));
            if (errors is null)
                await writer.WriteAsync(ts837D);
        }
        else if (item is TS835 ts835)
        {
            errors = await _ts835_Deidentifier.Deidentifiy(new TS835Wrapper(ts835));
            if (errors is null)
                await writer.WriteAsync(ts835);
        }

        return errors;
    }
}
