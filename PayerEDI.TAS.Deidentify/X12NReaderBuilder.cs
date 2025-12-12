using System.Reflection;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Framework.Readers;

namespace PayerEDI.TAS.Deidentify;

public interface IX12NReaderBuilder
{
    IX12NReaderAdapter BuildReader(Stream stream, Func<ISA, GS, ST, TypeInfo> typeFactory, X12ReaderSettings? settings);
}

public class X12NReaderBuilder() : IX12NReaderBuilder
{
    public IX12NReaderAdapter BuildReader(Stream stream, Func<ISA, GS, ST, TypeInfo> typeFactory, X12ReaderSettings? settings)
    {
        return new X12NReaderAdapter(stream, typeFactory, settings);
    }
}