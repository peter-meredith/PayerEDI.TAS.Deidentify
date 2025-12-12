using System.Reflection;
using System.Runtime.CompilerServices;
using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.Utilities;
using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Framework.Readers;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify;

public interface IEDIFileDeidentifier
{
    IAsyncEnumerable<SnipErrors> Deidentify(
        Stream inputStream,
        Stream outputStream,
        CancellationToken cancellationToken
    );
}

public class EDIFileDeidentifier : IEDIFileDeidentifier
{
    private readonly ILogger<EDIFileDeidentifier> _logger;    
    private readonly IX12NWriterBuilder _x12NWriterBuilder;
    private readonly IX12NReaderBuilder _x12NReaderBuilder;
    private readonly IEdiItemReader _ediItemReader;
    private readonly ITransactionProcessor _transactionProcessor;

    /// <summary>
    /// A class for removing PHI in x12n files
    /// </summary>
    /// <param name="logger">Logger for recording deidentification operations.</param>
    /// <param name="options">Configuration options for EDI deidentification.</param>
    /// <param name="x12NWriterBuilder">A builder for the X12NWriterAdapter class.</param>
    /// <param name="x12NReaderBuilder">A builder for the X12NReaderAdapter class.</param>
    /// <param name="ediItemReader">Service for reading EDI items from a stream.</param>
    /// <param name="transactionProcessor">Service for processing and deidentifying transactions.</param>
    public EDIFileDeidentifier(
        ILogger<EDIFileDeidentifier> logger,
        IOptions<EDIDeidentificationOptions> options,
        IX12NWriterBuilder x12NWriterBuilder,
        IX12NReaderBuilder x12NReaderBuilder,
        IEdiItemReader ediItemReader,
        ITransactionProcessor transactionProcessor
    ) : this (logger, x12NWriterBuilder, x12NReaderBuilder, ediItemReader, transactionProcessor)
    {
        ArgumentNullException.ThrowIfNull(options?.Value);
        if (string.IsNullOrWhiteSpace(options?.Value.EdiFabricKey))
            throw new ArgumentException("EdiFabricKey is missing in the settings");
        EdiFabric.SerialKey.Set(options.Value.EdiFabricKey);
    }
        
    public EDIFileDeidentifier(
        ILogger<EDIFileDeidentifier> logger,
        IX12NWriterBuilder x12NWriterBuilder,
        IX12NReaderBuilder x12NReaderBuilder,
        IEdiItemReader ediItemReader,
        ITransactionProcessor transactionProcessor
    ) 
    {
        ArgumentNullException.ThrowIfNull(x12NWriterBuilder);
        ArgumentNullException.ThrowIfNull(x12NReaderBuilder);
        ArgumentNullException.ThrowIfNull(ediItemReader);
        ArgumentNullException.ThrowIfNull(transactionProcessor);
                
        _logger = logger;
        _x12NWriterBuilder = x12NWriterBuilder;
        _x12NReaderBuilder = x12NReaderBuilder;
        _ediItemReader = ediItemReader;
        _transactionProcessor = transactionProcessor;
    }

    public async IAsyncEnumerable<SnipErrors> Deidentify(
        Stream inputStream,
        Stream outputStream,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(inputStream);
        if (!inputStream.CanRead)
            throw new NotSupportedException("Input stream does not support reading");
        if (!outputStream.CanWrite)
            throw new NotSupportedException("Output stream does not support writing");

        using var ediReader = _x12NReaderBuilder.BuildReader(
            inputStream,
            TypeFactory,
            new X12ReaderSettings { ContinueOnError = true }
        );

        using var ediWriter = _x12NWriterBuilder.BuildWriter(outputStream, null);

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var result = await _ediItemReader.ReadNextItemAsync(ediReader, cancellationToken);
            
            if (result is null)
                break;

            var (item, readerErrorContext, exceptionMessage) = result.Value;

            if (exceptionMessage is not null)
                yield return new SnipErrors([exceptionMessage], SnipLevel.One);

            if (readerErrorContext is not null)
                yield return new SnipErrors(
                    readerErrorContext.MessageErrorContext.Flatten(),
                    SnipLevel.One
                );

            if (item is not null && readerErrorContext is null)
            {
                var errors = await _transactionProcessor.ProcessItemAsync(item, ediWriter, cancellationToken);
                if (errors is not null)
                    yield return errors;
            }
        }
    }

    public static TypeInfo TypeFactory(ISA isa, GS gs, ST st)
    {
        if (st.TransactionSetIdentifierCode_01 == "837" && gs.VersionAndRelease_8 == "005010X222A1")
            return typeof(TS837P).GetTypeInfo();

        if (st.TransactionSetIdentifierCode_01 == "837" && gs.VersionAndRelease_8 == "005010X223A2")
            return typeof(TS837I).GetTypeInfo();

        if (st.TransactionSetIdentifierCode_01 == "837" && gs.VersionAndRelease_8 == "005010X224A2")
            return typeof(TS837D).GetTypeInfo();

        if (st.TransactionSetIdentifierCode_01 == "835" && gs.VersionAndRelease_8 == "005010X221A1")
            return typeof(TS835).GetTypeInfo();

        throw new UnsupportedTransactionTypeException($"Unsupported transaction type in st control number ${st.TransactionSetControlNumber_02}");
    }
}
