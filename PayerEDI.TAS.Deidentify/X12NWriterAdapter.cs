using EdiFabric.Core.Model.Edi;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Framework;
using EdiFabric.Framework.Writers;

namespace PayerEDI.TAS.Deidentify;

public interface IX12NWriter : IDisposable
{
    void Write(ISA isa, Separators? separators = null);
    void Write(GS gs, Separators? separators = null);
    void Write(TA1 ta1);
    void Write(EdiMessage ediMessage);
    Task WriteAsync(TA1 ta1);
    Task WriteAsync(EdiMessage ediMessage);
    Task WriteAsync(ISA interchangeHeader, Separators? separators = null);
    Task WriteAsync(GS groupHeader, Separators? separators = null);
}

internal class X12NWriterAdapter : IX12NWriter, IDisposable
{
    private X12Writer _writer;

    public X12NWriterAdapter(Stream stream, X12WriterSettings? settings = null)
    {
        _writer = new X12Writer(stream, settings);
    }

    public X12NWriterAdapter(string path, bool append, X12WriterSettings? settings = null)
    {
        _writer = new X12Writer(path, append, settings);
    }

    public void Dispose()
    {
        if (_writer == null)
            return;
        try
        {
            _writer.Dispose();
        }
        catch (ObjectDisposedException) { }
    }

    public void Write(ISA isa, Separators? separators = null)
    {
        _writer.Write(isa, separators);
    }

    public void Write(GS gs, Separators? separators = null)
    {
        _writer.Write(gs, separators);
    }

    public void Write(TA1 ta1)
    {
        _writer.Write(ta1);
    }

    public void Write(EdiMessage ediMessage)
    {
        _writer.Write(ediMessage);
    }

    public async Task WriteAsync(ISA interchangeHeader, Separators? separators = null)
    {
        await _writer.WriteAsync(interchangeHeader, separators);
    }

    public async Task WriteAsync(GS groupHeader, Separators? separators = null)
    {
        await _writer.WriteAsync(groupHeader, separators);
    }

    public async Task WriteAsync(TA1 ta1)
    {
        await _writer.WriteAsync(ta1);
    }

    public async Task WriteAsync(EdiMessage ediMessage)
    {
        await _writer.WriteAsync(ediMessage);
    }
}
