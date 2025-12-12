using System.Reflection;
using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Framework.Readers;

namespace PayerEDI.TAS.Deidentify;

public interface IX12NReaderAdapter : IDisposable
{
    IEdiItem Item { get; }
    ValueTask<bool> ReadAsync();
}

internal class X12NReaderAdapter : IX12NReaderAdapter, IDisposable
{
    private X12Reader _reader;
    public IEdiItem Item
    {
        get { return _reader.Item; }
    }

    public X12NReaderAdapter(
        Stream stream,
        Func<ISA, GS, ST, TypeInfo> typeFactory,
        X12ReaderSettings? settings = null
    )
    {
        _reader = new X12Reader(stream, typeFactory, settings);
    }

    public void Dispose()
    {
        if (_reader == null)
            return;
        try
        {
            _reader.Dispose();
        }
        catch (ObjectDisposedException) { }
    }

    public async ValueTask<bool> ReadAsync()
    {
        return await _reader.ReadAsync();
    }
}
