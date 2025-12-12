using System;

namespace PayerEDI.TAS.Deidentify.Host;

public class EDIDeidentificationHostOptions
{
    public string? DirectoryToReadFileWithPHIFrom { get; set; }
    public string? DirectoryToWriteDeidentifiedFilesTo { get; set; }
    public bool ShouldDeidentifyFiles { get; set; } = true;
    public bool ShouldDeleteOutputDirectoryBeforeDeidentifying { get; set; } = true;
}
