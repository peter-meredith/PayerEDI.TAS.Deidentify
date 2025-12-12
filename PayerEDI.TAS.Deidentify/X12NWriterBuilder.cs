using EdiFabric.Framework.Writers;

namespace PayerEDI.TAS.Deidentify;

public interface IX12NWriterBuilder
{
    IX12NWriter BuildWriter(Stream stream, X12WriterSettings? settings);
}

public class X12NWriterBuilder : IX12NWriterBuilder
{
    public IX12NWriter BuildWriter(Stream stream, X12WriterSettings? settings = null)
    {
        return new X12NWriterAdapter(stream, settings);
    }
}
