using System.Diagnostics;
using PayerEDI.TAS.Deidentify.Configuration;
using PayerEDI.TAS.Deidentify.FileGeneration.Configuration;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Framework.Writers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

public interface IFileGenerator
{
    ValueTask GenerateFile(Stream outputStream, X12NTransactionType transactionType);
}

public class FileGenerator : IFileGenerator
{
    private readonly ILogger<FileGenerator> _logger;
    private static Random _random = new Random();
    private readonly FileGenerationOptions _fileGenerationOptions;

    public FileGenerator(
        ILogger<FileGenerator> logger,
        IOptions<EDIDeidentificationOptions> options,
        IOptions<FileGenerationOptions> fileGenerationOptions
    )
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(fileGenerationOptions);
        if (string.IsNullOrWhiteSpace(options.Value.EdiFabricKey))
            throw new ArgumentException("EdiFabricKey is not set");
        _logger = logger;
        EdiFabric.SerialKey.Set(options.Value.EdiFabricKey);
        _fileGenerationOptions = fileGenerationOptions.Value;
    }

    public async ValueTask GenerateFile(Stream outputStream, X12NTransactionType transactionType)
    {
        ArgumentNullException.ThrowIfNull(outputStream);
        if (!outputStream.CanWrite)
            throw new NotSupportedException("Output stream cannot be written to");
        using var writer = new X12Writer(outputStream);

        await writer.WriteAsync(BuildIsa("1"));
        if (transactionType == X12NTransactionType.ProfessionalClaim)
            await GenerateProfessionalClaim(writer);
        if (transactionType == X12NTransactionType.InstitutionalClaim)
            await GenerateInstitutionalClaim(writer);
        if (transactionType == X12NTransactionType.DentalClaim)
            await GenerateDentalClaim(writer);
        if (transactionType == X12NTransactionType.Remittance)
            await GenerateRemittance(writer);
    }

    public async ValueTask GenerateInstitutionalClaim(X12Writer writer)
    {
        writer.Write(
            BuildGs(
                funtionalIdentifierCode: "HC",
                controlNumber: "1",
                senderId: "SENDER1",
                receiverId: "RECEIVER1",
                version: "005010X223A2"
            )
        );
        var generator = new TS837IGenerator();
        var transactionCount = GetRandomTransactionCount();
        for (int i = 0; i < transactionCount; i++)
            await writer.WriteAsync(generator.GenerateTransaction(i.ToString()));
    }

    private async ValueTask GenerateProfessionalClaim(X12Writer writer)
    {
        writer.Write(
            BuildGs(
                funtionalIdentifierCode: "HC",
                controlNumber: "1",
                senderId: "SENDER1",
                receiverId: "RECEIVER1",
                version: "005010X222A1"
            )
        );
        var generator = new TS837PGenerator();
        var transactionCount = GetRandomTransactionCount();
        for (int i = 0; i < transactionCount; i++)
            await writer.WriteAsync(generator.GenerateTransaction(i.ToString()));
    }

    private async ValueTask GenerateDentalClaim(X12Writer writer)
    {
        writer.Write(
            BuildGs(
                funtionalIdentifierCode: "HC",
                controlNumber: "1",
                senderId: "SENDER1",
                receiverId: "RECEIVER1",
                version: "005010X224A2"
            )
        );
        var generator = new TS837DGenerator();
        var transactionCount = GetRandomTransactionCount();
        for (int i = 0; i < transactionCount; i++)
        {
            try
            {
                var transaction = generator.GenerateTransaction(i.ToString());
                await writer.WriteAsync(transaction);
            }
            catch (Exception)
            {
                Debugger.Break();
            }
        }
    }

    private int GetRandomTransactionCount()
    {
        return _random.Next(
            _fileGenerationOptions.MinNumberOfTransactionsPerFile,
            _fileGenerationOptions.MaxNumberOfTransactionsPerFile
        );
    }

    private async ValueTask GenerateRemittance(X12Writer writer)
    {
        writer.Write(
            BuildGs(
                funtionalIdentifierCode: "HP",
                controlNumber: "1",
                senderId: "SENDER1",
                receiverId: "RECEIVER1",
                version: "005010X221A1"
            )
        );
        var generator = new TS835Generator();
        var transactionCount = GetRandomTransactionCount();
        for (int i = 0; i < transactionCount; i++)
            await writer.WriteAsync(generator.GenerateTransaction(i.ToString()));
    }

    public static ISA BuildIsa(
        string controlNumber,
        string senderId = "SENDER1",
        string senderQ = "14",
        string receiverId = "RECEIVER1",
        string receiverQ = "16",
        string ackRequested = "1",
        string testIndicator = "T"
    )
    {
        return new ISA
        {
            AuthorizationInformationQualifier_1 = "00",
            AuthorizationInformation_2 = "".PadRight(10),
            SecurityInformationQualifier_3 = "00",
            SecurityInformation_4 = "".PadRight(10),
            SenderIDQualifier_5 = senderQ,
            InterchangeSenderID_6 = senderId.PadRight(15),
            ReceiverIDQualifier_7 = receiverQ,
            InterchangeReceiverID_8 = receiverId.PadRight(15),
            InterchangeDate_9 = DateTime.Now.Date.ToString("yyMMdd"),
            InterchangeTime_10 = DateTime.Now.TimeOfDay.ToString("hhmm"),
            InterchangeControlStandardsIdentifier_11 = "U",
            InterchangeControlVersionNumber_12 = "00204",
            InterchangeControlNumber_13 = controlNumber.PadLeft(9, '0'),
            AcknowledgementRequested_14 = ackRequested,
            UsageIndicator_15 = testIndicator,
        };
    }

    public static GS BuildGs(
        string funtionalIdentifierCode,
        string controlNumber,
        string senderId = "SENDER1",
        string receiverId = "RECEIVER1",
        string version = "004010"
    )
    {
        return new GS
        {
            CodeIdentifyingInformationType_1 = funtionalIdentifierCode,
            SenderIDCode_2 = senderId,
            ReceiverIDCode_3 = receiverId,
            Date_4 = DateTime.Now.Date.ToString("yyyyMMdd"),
            Time_5 = DateTime.Now.TimeOfDay.ToString("hhmm"),
            GroupControlNumber_6 = controlNumber.PadLeft(9, '0'),
            TransactionTypeCode_7 = "X",
            VersionAndRelease_8 = version
        };
    }
}
