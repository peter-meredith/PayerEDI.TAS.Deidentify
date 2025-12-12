using System;

namespace PayerEDI.TAS.Deidentify.Utilities;

public record TS837PWrapper(EdiFabric.Templates.Hipaa5010.TS837P Transaction) { }
