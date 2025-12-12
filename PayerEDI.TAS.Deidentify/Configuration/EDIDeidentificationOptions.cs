using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace PayerEDI.TAS.Deidentify.Configuration;

public class EDIDeidentificationOptions
{
    public string EdiFabricKey { get; set; } = string.Empty;

    [Required]
    [ValidateObjectMembers]
    public TS835Options TS835 { get; set; } = new();

    [Required]
    [ValidateObjectMembers]
    public TS837POptions TS837P { get; set; } = new();

    [Required]
    [ValidateObjectMembers]
    public TS837DOptions TS837D { get; set; } = new();

    [Required]
    [ValidateObjectMembers]
    public TS837IOptions TS837I { get; set; } = new();
}

public class TS835Options
{
    [Required]
    [MinLength(1)]
    public string NM1_PatientFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_CorrectedPatientInsuredFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_CorrectedPatientInsuredLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_CorrectedPatientInsuredIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_SocialSecurityNumber { get; set; } = string.Empty;
}

public class TS837POptions
{
    [Required]
    [MinLength(1)]
    public string REF_SY_BillingProviderSocialSecurityNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_SubscriberAddressLine1 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_PatientAddressLine1 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_SubscriberAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_PatientAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_OtherSubscriberAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_AmbulanceAddressLine1 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_AmbulanceAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_SubscriberCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_PatientCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_OtherSubscriberCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_AmbulanceCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_SubscriberContactName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_SubscriberEmailAddress { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_SubscriberPhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_SubscriberPhoneExtension { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_PatientContactName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_PatientEmailAddress { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_PatientPhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string PER_PatientPhoneExtension { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NTE_BillingNoteText { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_SubscriberSocialSecurityNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_SubscriberPropertyandCasualtyClaimNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_PatientPropertyandCasualtyIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_PatientPropertyandCasualtyClaimNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_OtherSubscriberSocialSecurityNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string K3_FixedFormatInformation { get; set; } = string.Empty;
}

public class TS837DOptions
{
    [Required]
    [MinLength(1)]
    public string REF_SY_BillingProviderSocialSecurityNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_SubscriberAddressLine1 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_PatientAddressLine1 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_SubscriberAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_PatientAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_OtherSubscriberAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_SubscriberCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_PatientCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_OtherSubscriberCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NTE_BillingNoteText { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_SubscriberSocialSecurityNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_SubscriberPropertyandCasualtyClaimNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_PatientPropertyandCasualtyIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_PatientPropertyandCasualtyClaimNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string K3_FixedFormatInformation { get; set; } = string.Empty;
}

public class TS837IOptions
{
    [Required]
    [MinLength(1)]
    public string NM1_PatientFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_SubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_PatientIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberFirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberLastName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NM1_OtherSubscriberIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_SubscriberAddressLine1 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_PatientAddressLine1 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_SubscriberAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_PatientAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N3_OtherSubscriberAddressLine2 { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_SubscriberCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_PatientCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string N4_OtherSubscriberCityName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string NTE_BillingNoteText { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_SubscriberSocialSecurityNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_SubscriberPropertyandCasualtyClaimNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_PatientPropertyandCasualtyIdentifier { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_PatientPropertyandCasualtyClaimNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string REF_OtherSubscriberSocialSecurityNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string K3_FixedFormatInformation { get; set; } = string.Empty;
}
