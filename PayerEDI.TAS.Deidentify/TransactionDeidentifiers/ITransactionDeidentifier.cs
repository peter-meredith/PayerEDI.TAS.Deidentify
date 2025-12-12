using System;

namespace PayerEDI.TAS.Deidentify.TransactionDeidentifiers;

public interface ITransactionDeidentifier<T_TransactionType>
{
    public abstract Task<SnipErrors?> Deidentifiy(T_TransactionType transaction);
}
