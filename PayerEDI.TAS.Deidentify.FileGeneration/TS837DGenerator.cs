using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

/// <summary>
/// Generator for 837 Dental (837D) claim transactions.
/// Creates synthetic dental claim data for testing and validation purposes.
/// </summary>
public class TS837DGenerator : TransactionGenerator
{
    /// <summary>
    /// Generates a complete 837D transaction with all required segments and loops.
    /// </summary>
    /// <param name="controlNumber">The transaction set control number.</param>
    /// <returns>A fully populated TS837D transaction object.</returns>
    public TS837D GenerateTransaction(string controlNumber)
    {
        return new TS837D
        {
            ST = CreateST(controlNumber),
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1(),
            Loop2000A = [Create2000ALoop()]
        };
    }

    /// <summary>
    /// Creates the Transaction Set Header segment.
    /// </summary>
    private static ST CreateST(string controlNumber)
    {
        return new ST
        {
            TransactionSetIdentifierCode_01 = "837",
            TransactionSetControlNumber_02 = controlNumber.PadLeft(9, '0'),
            ImplementationConventionPreference_03 = "005010X224A2"
        };
    }

    /// <summary>
    /// Creates the Beginning of Hierarchical Transaction segment.
    /// Contains transaction metadata including purpose, date, and time.
    /// </summary>
    private static BHT_BeginningOfHierarchicalTransaction_8 CreateBHT()
    {
        return new BHT_BeginningOfHierarchicalTransaction_8
        {
            HierarchicalStructureCode_01 = "0019",
            TransactionSetPurposeCode_02 = "00",
            SubmitterTransactionIdentifier_03 = "244579",
            TransactionSetCreationDate_04 = DateTime.Now.ToString("yyyyMMdd"),
            TransactionSetCreationTime_05 = DateTime.Now.ToString("HHmm"),
            TransactionTypeCode_06 = "CH"
        };
    }

    /// <summary>
    /// Creates the submitter and receiver name loops (1000A and 1000B).
    /// Contains EDI trading partner information.
    /// </summary>
    private static All_NM1_837D_6 CreateAllNM1()
    {
        return new All_NM1_837D_6
        {
            Loop1000A = CreateLoop1000A(),
            Loop1000B = CreateLoop1000B()
        };
    }

    // Loop 1000A - Submitter Name
    // Contains information about the entity submitting the claim
    private static Loop_1000A_837D CreateLoop1000A()
    {
        return new Loop_1000A_837D
        {
            NM1_SubmitterName = new NM1_InformationReceiverName_4
            {
                EntityIdentifierCode_01 = "41",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = Constants.SAFE_TEXT,
                IdentificationCodeQualifier_08 = "46",
                ResponseContactIdentifier_09 = Constants.SAFE_TEXT
            },
            PER_SubmitterEDIContactInformation =
            [
                new PER_BillingProviderContactInformation
                {
                    ContactFunctionCode_01 = "IC",
                    ResponseContactName_02 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_03 = "TE",
                    ResponseContactCommunicationNumber_04 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_05 = "EX",
                    ResponseContactCommunicationNumber_06 = Constants.SAFE_TEXT
                }
            ]
        };
    }

    // Loop 1000B - Receiver Name
    // Contains information about the payer receiving the claim
    private static Loop_1000B_837D CreateLoop1000B()
    {
        return new Loop_1000B_837D
        {
            NM1_ReceiverName = new NM1_ReceiverName
            {
                EntityIdentifierCode_01 = "40",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = Constants.SAFE_TEXT,
                IdentificationCodeQualifier_08 = "46",
                ResponseContactIdentifier_09 = Constants.SAFE_TEXT
            }
        };
    }

    // Loop 2000A - Billing Provider Hierarchical Level
    // Top level of the hierarchy containing billing provider information
    private static Loop_2000A_837D Create2000ALoop()
    {
        return new Loop_2000A_837D
        {
            HL_BillingProviderHierarchicalLevel = new HL_BillingProviderHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "1",
                HierarchicalLevelCode_03 = "20",
                HierarchicalChildCode_04 = "1"
            },
            AllNM1 = new All_NM1_837D
            {
                Loop2010AA = CreateLoop2010AA()
            },
            Loop2000B = [Create2000BLoop()]
        };
    }

    // Loop 2010AA - Billing Provider Name
    // Contains billing provider demographics and identification
    private static Loop_2010AA_837D CreateLoop2010AA()
    {
        return new Loop_2010AA_837D
        {
            NM1_BillingProviderName = CreateNonPersonNM1<NM1_BillingProviderName_2>("85", "XX"),
            N3_BillingProviderAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_BillingProviderCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT),
            AllREF = new All_REF_837D_8
            {
                REF_BillingProviderTaxIdentification = CreateRef<REF_BillingProviderTaxIdentification>()
            }
        };
    }

    // Loop 2000B - Subscriber Hierarchical Level
    // Second level of hierarchy containing subscriber/insured information
    private static Loop_2000B_837D Create2000BLoop()
    {
        return new Loop_2000B_837D
        {
            HL_SubscriberHierarchicalLevel = new HL_SubscriberHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "2",
                HierarchicalParentIDNumber_02 = "1",
                HierarchicalLevelCode_03 = "22",
                HierarchicalChildCode_04 = "1"
            },
            SBR_SubscriberInformation = new SBR_SubscriberInformation
            {
                PayerResponsibilitySequenceNumberCode_01 = "P",
                InsuredGrouporPolicyNumber_03 = Constants.SAFE_TEXT,
                ClaimFilingIndicatorCode_09 = "12"
            },
            AllNM1 = new All_NM1_837D_2
            {
                Loop2010BA = CreateLoop2010BA(),
                Loop2010BB = CreateLoop2010BB()
            },
            Loop2000C = [Create2000CLoop()]
        };
    }

    // Loop 2010BA - Subscriber Name
    // Contains subscriber demographics and insurance information
    private static Loop_2010BA_837D CreateLoop2010BA()
    {
        return new Loop_2010BA_837D
        {
            NM1_SubscriberName = CreatePersonNM1<NM1_SubscriberName_5>("IL", "MI"),
            N3_SubscriberAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_SubscriberCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(),
            DMG_SubscriberDemographicInformation = CreateDMG<DMG_PatientDemographicInformation>()
        };
    }

    // Loop 2010BB - Payer Name
    // Contains primary payer information
    private static Loop_2010BB_837D CreateLoop2010BB()
    {
        return new Loop_2010BB_837D
        {            
            NM1_PayerName = CreateNonPersonNM1<NM1_OtherPayerName>("PR", "PI"),
            N3_PayerAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_PayerCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT)
        };
    }

    // Loop 2000C - Patient Hierarchical Level
    // Third level of hierarchy containing patient information (if different from subscriber)
    private static Loop_2000C_837D Create2000CLoop()
    {
        return new Loop_2000C_837D
        {
            HL_PatientHierarchicalLevel = new HL_DependentLevel
            {
                HierarchicalIDNumber_01 = "3",
                HierarchicalParentIDNumber_02 = "2",
                HierarchicalLevelCode_03 = "23",
                HierarchicalChildCode_04 = "0"
            },
            PAT_PatientInformation = new PAT_PatientInformation_2
            {
                IndividualRelationshipCode_01 = "19"
            },
            Loop2010CA = CreateLoop2010CA(),
            Loop2300 = [Create2300Loop()]
        };
    }

    // Loop 2010CA - Patient Name
    // Contains patient demographics and identification
    private static Loop_2010CA_837D CreateLoop2010CA()
    {
        return new Loop_2010CA_837D
        {
            NM1_PatientName = CreatePersonNM1WithNoIdentifier<NM1_PatientName_3>("QC"),
            N3_PatientAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_PatientCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(),
            DMG_PatientDemographicInformation = CreateDMG<DMG_PatientDemographicInformation>()
        };
    }

    // Loop 2300 - Claim Information
    // Contains claim-level information including diagnosis, dates, and amounts
    private static Loop_2300_837D Create2300Loop()
    {
        return new Loop_2300_837D
        {
            CLM_ClaimInformation = new CLM_ClaimInformation
            {
                PatientControlNumber_01 = "26463774",
                TotalClaimChargeAmount_02 = "150.00",
                HealthCareServiceLocationInformation_05 = new C023_HealthCareServiceLocationInformation_2
                {
                    FacilityTypeCode_01 = "11",
                    FacilityCodeQualifier_02 = "B",
                    ClaimFrequencyTypeCode_03 = "1"
                },
                ProviderorSupplierSignatureIndicator_06 = "Y",
                AssignmentorPlanParticipationCode_07 = "A",
                BenefitsAssignmentCertificationIndicator_08 = "Y",
                ReleaseofInformationCode_09 = "Y"
            },
            K3_FileInformation = CreateK3(),
            NTE_ClaimNote = new List<NTE_BillingNote>{ 
                new() {
                    NoteReferenceCode_01 = "ADD",
                    BillingNoteText_02 = Constants.UNSAFE_TEXT
                }
             },
            Loop2320 = [Create2320Loop()],
            Loop2400 = [CreateServiceLine1(), CreateServiceLine2()]
        };
    }

    // Loop 2320 - Other Subscriber Information
    // Contains secondary insurance information if applicable
    private static Loop_2320_837D Create2320Loop()
    {
        return new Loop_2320_837D
        {
            SBR_OtherSubscriberInformation = new SBR_OtherSubscriberInformation
            {
                PayerResponsibilitySequenceNumberCode_01 = "S",
                IndividualRelationshipCode_02 = "18",
                InsuredGrouporPolicyNumber_03 = Constants.SAFE_TEXT,
                ClaimFilingIndicatorCode_09 = "12"
            },            
            OI_OtherInsuranceCoverageInformation = new OI_OtherInsuranceCoverageInformation
            {
                BenefitsAssignmentCertificationIndicator_03 = "Y",
                ReleaseofInformationCode_06 = "Y"
            },
            AllNM1 = new All_NM1_837D_4
            {
                Loop2330A = CreateLoop2330A(),
                Loop2330B = CreateLoop2330B()
            }
        };
    }

    // Loop 2330A - Other Subscriber Name
    // Contains information about the other insurance subscriber
    private static Loop_2330A_837D CreateLoop2330A()
    {
        return new Loop_2330A_837D
        {
            NM1_OtherSubscriberName = CreatePersonNM1<NM1_OtherSubscriberName>("IL", "MI"),
            N3_OtherSubscriberAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_OtherSubscriberCity_State_ZipCode = CreateN4<N4_AdditionalPatientInformationContactCity>()
        };
    }

    // Loop 2330B - Other Payer Name
    // Contains information about the secondary payer
    private static Loop_2330B_837D CreateLoop2330B()
    {
        return new Loop_2330B_837D
        {
            NM1_OtherPayerName = CreateNonPersonNM1<NM1_OtherPayerName>("PR", "PI"),
            N3_OtherPayerAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_OtherPayerCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT)
        };
    }

    // Loop 2400 - Service Line Number
    // First service line - Contains detailed information about dental procedures
    private static Loop_2400_837D CreateServiceLine1()
    {
        return new Loop_2400_837D
        {
            LX_ServiceLineNumber = new LX_HeaderNumber
            {
                AssignedNumber_01 = "1"
            },
            SV3_DentalService = new SV3_DentalService
            {
                CompositeMedicalProcedureIdentifier_01 = new C003_CompositeMedicalProcedureIdentifier_11
                {
                    ProductorServiceIDQualifier_01 = "AD",
                    ProcedureCode_02 = "D0120"
                },
                LineItemChargeAmount_02 = "75.00"
            },            
        };
    }

    // Loop 2400 - Service Line Number
    // Second service line - Different dental procedure
    private static Loop_2400_837D CreateServiceLine2()
    {
        return new Loop_2400_837D
        {
            LX_ServiceLineNumber = new LX_HeaderNumber
            {
                AssignedNumber_01 = "2"
            },
            SV3_DentalService = new SV3_DentalService
            {
                CompositeMedicalProcedureIdentifier_01 = new C003_CompositeMedicalProcedureIdentifier_11
                {
                    ProductorServiceIDQualifier_01 = "AD",
                    ProcedureCode_02 = "D2391"
                },
                LineItemChargeAmount_02 = "75.00"
            }
        };
    }
}
