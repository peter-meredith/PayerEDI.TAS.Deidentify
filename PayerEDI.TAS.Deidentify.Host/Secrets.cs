using System;

namespace PayerEDI.TAS.Deidentify.Host;

/// <summary>
/// I stored my EdiFabricKey in a user secrets file, but it could be
/// stored in a appsettings.json file without requiring code changes
/// </summary>
public class Secrets
{
    public Secrets() { }

    public string EdiFabricKey { get; init; } = string.Empty;
}
