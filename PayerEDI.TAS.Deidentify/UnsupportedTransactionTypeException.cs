using System;

namespace PayerEDI.TAS.Deidentify;

public class UnsupportedTransactionTypeException : System.Exception
{
    public UnsupportedTransactionTypeException() { }

    public UnsupportedTransactionTypeException(string message)
        : base(message) { }

    public UnsupportedTransactionTypeException(string message, System.Exception inner)
        : base(message, inner) { }
}
