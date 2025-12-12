using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

public class TS837PGenerator : TransactionGenerator
{
    public TS837P GenerateTransaction(string controlNumber)
    {
        return new TS837P
        {
            ST = CreateST(controlNumber),
            BHT_BeginningOfHierarchicalTransaction = CreateBHT(),
            AllNM1 = CreateAllNM1(),
            Loop2000A = [Create2000ALoop()]
        };
    }

    private static ST CreateST(string controlNumber)
    {
        return new ST
        {            
            TransactionSetIdentifierCode_01 = "837",
            TransactionSetControlNumber_02 = controlNumber.PadLeft(9, '0'),
            ImplementationConventionPreference_03 = "005010X222A1"
        };
    }

    private static BHT_BeginningOfHierarchicalTransaction_8 CreateBHT()
    {
        return new BHT_BeginningOfHierarchicalTransaction_8
        {
            HierarchicalStructureCode_01 = "0019",
            TransactionSetPurposeCode_02 = "00",
            SubmitterTransactionIdentifier_03 = "244579",
            TransactionSetCreationDate_04 = "20061015",
            TransactionSetCreationTime_05 = "1023",
            TransactionTypeCode_06 = "CH"
        };
    }

    private static All_NM1_837P_6 CreateAllNM1()
    {
        return new All_NM1_837P_6
        {
            Loop1000A = CreateLoop1000A(),
            Loop1000B = CreateLoop1000B()                
        };
    }

    private static Loop_1000A_837P CreateLoop1000A()
    {
        return new Loop_1000A_837P
        {
            NM1_SubmitterName = new NM1_InformationReceiverName_4
            {
                EntityIdentifierCode_01 = "41",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = "PREMIER BILLING SERVICE",
                IdentificationCodeQualifier_08 = "46",
                ResponseContactIdentifier_09 = "TGJ23"
            },

            PER_SubmitterEDIContactInformation =
            [
                new PER_BillingProviderContactInformation
                {
                    ContactFunctionCode_01 = "IC",
                    ResponseContactName_02 = "JERRY",
                    CommunicationNumberQualifier_03 = "TE",
                    ResponseContactCommunicationNumber_04 = "3055552222",
                    CommunicationNumberQualifier_05 = "EX",
                    ResponseContactCommunicationNumber_06 = "231"                    
                }                                    
            ]
        };
    }

    private static Loop_1000B_837P CreateLoop1000B()
    {
        return new Loop_1000B_837P
        {
            NM1_ReceiverName = new NM1_ReceiverName
            {
                EntityIdentifierCode_01 = "40",
                EntityTypeQualifier_02 = "2",
                ResponseContactLastorOrganizationName_03 = "KEY INSURANCE COMPANY",
                IdentificationCodeQualifier_08 = "46",
                ResponseContactIdentifier_09 = "66783JJT"
            }
        };
    }

    private static Loop_2000A_837P Create2000ALoop()
    {
        return new Loop_2000A_837P
        {
            HL_BillingProviderHierarchicalLevel = new HL_BillingProviderHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "1",
                HierarchicalLevelCode_03 = "20",
                HierarchicalChildCode_04 = "1"
            },

            PRV_BillingProviderSpecialtyInformation = new PRV_BillingProviderSpecialtyInformation
            {
                ProviderCode_01 = "BI",
                ReferenceIdentificationQualifier_02 = "PXC",
                ProviderTaxonomyCode_03 = "203BF0100Y"
            },

            AllNM1 = new All_NM1_837P
            {
                Loop2010AA = CreateLoop2010AA(),
                Loop2010AB = CreateLoop2010AB()
            },

            Loop2000B = [Create2000BLoop()]
        };
    }

    private static Loop_2010AA_837P CreateLoop2010AA()
    {
        return new Loop_2010AA_837P
        {
            NM1_BillingProviderName = CreateNonPersonNM1<NM1_BillingProviderName_2>("85", "XX"),
            N3_BillingProviderAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_BillingProviderCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT),

            AllREF = new All_REF_837P_8
            {
                REF_BillingProviderTaxIdentification = new REF_BillingProviderTaxIdentification
                {
                    ReferenceIdentificationQualifier_01 = "SY",
                    MemberGrouporPolicyNumber_02 = Constants.UNSAFE_ID
                }
            }
        };
    }

    private static Loop_2010AB_837P CreateLoop2010AB()
    {
        return new Loop_2010AB_837P
        {
            NM1_Pay_AddressName = CreateNonPersonNM1WithNoName<NM1_Pay>("87"),
            N3_Pay_ToAddress_ADDRESS = CreateN3<N3_AdditionalPatientInformationContactAddress>(address1: Constants.SAFE_TEXT, address2: Constants.SAFE_TEXT),
            N4_Pay_AddressCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT),
        };
    }

    private static Loop_2000B_837P Create2000BLoop()
    {
        return new Loop_2000B_837P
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
                InsuredGrouporPolicyNumber_03 = "2222-SJ",
                ClaimFilingIndicatorCode_09 = "CI"
            },

            AllNM1 = new All_NM1_837P_2
            {
                Loop2010BA = CreateLoop2010BA(),
                Loop2010BB = CreateLoop2010BB()
            },

            Loop2000C = [Create2000CLoop()]
        };
    }

    private static Loop_2010BA_837P CreateLoop2010BA() => new Loop_2010BA_837P
    {
        NM1_SubscriberName = CreatePersonNM1<NM1_SubscriberName_5>("IL", "MI"),
        N3_SubscriberAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
        N4_SubscriberCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(
                Constants.UNSAFE_TEXT
            ),
        DMG_SubscriberDemographicInformation = CreateDMG<DMG_PatientDemographicInformation>(),
        AllREF = new All_REF_837P_4
        {
            REF_PropertyandCasualtyClaimNumber = new REF_PropertyandCasualtyClaimNumber
            {
                ReferenceIdentificationQualifier_01 = "Y4",
                MemberGrouporPolicyNumber_02 = Constants.UNSAFE_TEXT
            },
            REF_SubscriberSecondaryIdentification = new REF_OtherSubscriberSecondaryIdentification
            {
                ReferenceIdentificationQualifier_01 = "SY",
                MemberGrouporPolicyNumber_02 = Constants.UNSAFE_TEXT
            }
        },
        PER_PropertyandCasualtySubscriberContactInformation = new PER_PropertyandCasualtyPatientContactInformation
        {
            ContactFunctionCode_01 = "IC",
            CommunicationNumberQualifier_03 = "TE",
            ResponseContactCommunicationNumber_04 = Constants.UNSAFE_TEXT,
            CommunicationNumberQualifier_05 = "EX",
            ResponseContactCommunicationNumber_06 = Constants.UNSAFE_TEXT,
        }
    };

    private static Loop_2010BB_837P CreateLoop2010BB()
    {
        return new Loop_2010BB_837P
        {
            NM1_PayerName = CreateNonPersonNM1<NM1_OtherPayerName>("PR", "PI"),

            AllREF = new All_REF_837P_5
            {
                REF_BillingProviderSecondaryIdentification =
                [
                    new REF_BillingProviderSecondaryIdentification
                {
                    ReferenceIdentificationQualifier_01 = "G2",
                    MemberGrouporPolicyNumber_02 = "KA6663"
                }
                ]
            }
        };
    }

    private static Loop_2000C_837P Create2000CLoop()
    {
        return new Loop_2000C_837P
        {
            HL_PatientHierarchicalLevel = new HL_DependentLevel
            {
                HierarchicalIDNumber_01 = "3",
                HierarchicalParentIDNumber_02 = "2",
                HierarchicalLevelCode_03 = "23",
                HierarchicalChildCode_04 = "0"
            },

            PAT_PatientInformation = new PAT_PatientInformation
            {
                IndividualRelationshipCode_01 = "19"
            },

            Loop2010CA = CreateLoop2010CA(),

            Loop2300 = Create2300Loop()
        };
    }

    private static Loop_2010CA_837P CreateLoop2010CA()
    {
        return new Loop_2010CA_837P
        {
            NM1_PatientName = CreatePersonNM1WithNoIdentifier<NM1_PatientName_3>("QC"),
            N3_PatientAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_PatientCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(),
            DMG_PatientDemographicInformation = CreateDMG<DMG_PatientDemographicInformation>(),
            AllREF = new All_REF_837P_7
            {
                REF_PropertyandCasualtyClaimNumber = new REF_PropertyandCasualtyClaimNumber
                {
                    ReferenceIdentificationQualifier_01 = "Y4",
                    MemberGrouporPolicyNumber_02 = Constants.UNSAFE_TEXT
                },
                REF_PropertyandCasualtyPatientIdentifier = new REF_PropertyandCasualtyPatientIdentifier
                {
                    ReferenceIdentificationQualifier_01 = "SY",
                    MemberGrouporPolicyNumber_02 = Constants.UNSAFE_TEXT
                }
            }
        };
    }

    private static List<Loop_2300_837P> Create2300Loop()
    {
        return
        [
            new Loop_2300_837P
        {
            CLM_ClaimInformation = new CLM_ClaimInformation_3
            {
                PatientControlNumber_01 = "26463774",
                TotalClaimChargeAmount_02 = "100",
                HealthCareServiceLocationInformation_05 = new C023_HealthCareServiceLocationInformation_2
                {
                    FacilityTypeCode_01 = "11",
                    FacilityCodeQualifier_02 = "B",
                    ClaimFrequencyTypeCode_03 = "1"
                },
                ProviderorSupplierSignatureIndicator_06 = "Y",
                AssignmentorPlanParticipationCode_07 = "A",
                BenefitsAssignmentCertificationIndicator_08 = "Y",
                ReleaseofInformationCode_09 = "I"
            },

            AllREF = new All_REF_837P_6
            {
                REF_ClaimIdentifierForTransmissionIntermediaries = new REF_ClaimIdentificationNumberForClearinghousesAndOtherTransmissionIntermediaries
                {
                    ReferenceIdentificationQualifier_01 = "D9",
                    MemberGrouporPolicyNumber_02 = Constants.SAFE_TEXT
                }
            },

            AllHI = new All_HI_837P
            {
                HI_HealthCareDiagnosisCode = new HI_DependentHealthCareDiagnosisCode_2
                {
                    HealthCareCodeInformation_01 = new C022_HealthCareCodeInformation_8
                    {
                        CodeListQualifierCode_01 = "BK",
                        IndustryCode_02 = "0340"
                    },
                    HealthCareCodeInformation_02 = new C022_HealthCareCodeInformation_4
                    {
                        CodeListQualifierCode_01 = "BF",
                        IndustryCode_02 = "V7389"
                    }
                }
            },
            NTE_ClaimNote = new NTE_ClaimNote_2{
                NoteReferenceCode_01 = "TPO",
                BillingNoteText_02 = Constants.UNSAFE_TEXT
            },
            K3_FileInformation = CreateK3(),
            Loop2320 = Create2320(),
            Loop2400 = CreateServiceLines()
        }
        ];
    }

    private static List<Loop_2320_837P> Create2320()
    {
        return new List<Loop_2320_837P>{
            new Loop_2320_837P{
                SBR_OtherSubscriberInformation = new SBR_OtherSubscriberInformation{
                    PayerResponsibilitySequenceNumberCode_01 = "S",
                    IndividualRelationshipCode_02 = "18"
                },
                OI_OtherInsuranceCoverageInformation = new OI_OtherInsuranceCoverageInformation_2 {
                    BenefitsAssignmentCertificationIndicator_03 = "Y",
                    ReleaseofInformationCode_06 = "Y"
                },
                AllNM1 = new All_NM1_837P_4{
                    Loop2330A = new Loop_2330A_837P{
                        NM1_OtherSubscriberName = CreatePersonNM1<NM1_OtherSubscriberName>("IL"),
                        N3_OtherSubscriberAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
                        N4_OtherSubscriberCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(),
                        REF_OtherSubscriberSecondaryIdentification = new REF_OtherSubscriberSecondaryIdentification{
                        ReferenceIdentificationQualifier_01 = "SY",
                        MemberGrouporPolicyNumber_02 = Constants.UNSAFE_TEXT}
                    },
                    Loop2330B = new Loop_2330B_837P{
                        NM1_OtherPayerName = CreateNonPersonNM1<NM1_OtherPayerName>("PR", "PI")
                    }
                }

            }
        };
    }

    private static List<Loop_2400_837P> CreateServiceLines()
    {
        return
        [
            CreateServiceLine(
                controlNumber: "1",
                procedureCode: "99213",
                chargeAmount: "40",
                quantity: "1",
                diagnosisCodePointer: "1",
                serviceDate: "20061003"),
            CreateServiceLine(
                controlNumber: "2",
                procedureCode: "87070",
                chargeAmount: "15",
                quantity: "1",
                diagnosisCodePointer: "1",
                serviceDate: "20061003"),
            CreateServiceLine(
                controlNumber: "3",
                procedureCode: "99214",
                chargeAmount: "35",
                quantity: "1",
                diagnosisCodePointer: "2",
                serviceDate: "20061010"),
            CreateServiceLine(
                controlNumber: "4",
                procedureCode: "86663",
                chargeAmount: "10",
                quantity: "1",
                diagnosisCodePointer: "2",
                serviceDate: "20061010")            
        ];
    }

    private static Loop_2400_837P CreateServiceLine(
        string controlNumber,
        string procedureCode,
        string chargeAmount,
        string quantity,
        string diagnosisCodePointer,
        string serviceDate)
    {
        return new Loop_2400_837P
        {
            LX_ServiceLineNumber = new LX_HeaderNumber
            {
                AssignedNumber_01 = controlNumber
            },

            SV1_ProfessionalService = new SV1_ProfessionalService
            {
                CompositeMedicalProcedureIdentifier_01 = new C003_CompositeMedicalProcedureIdentifier_12
                {
                    ProductorServiceIDQualifier_01 = "HC",
                    ProcedureCode_02 = procedureCode
                },
                LineItemChargeAmount_02 = chargeAmount,
                UnitorBasisforMeasurementCode_03 = "UN",
                ServiceUnitCount_04 = quantity,
                CompositeDiagnosisCodePointer_07 = new C004_CompositeDiagnosisCodePointer
                {
                    DiagnosisCodePointer_01 = diagnosisCodePointer
                }
            },

            AllDTP = new All_DTP_837P
            {
                DTP_Date_ServiceDate = new DTP_ClaimLevelServiceDate
                {
                    DateTimeQualifier_01 = "472",
                    DateTimePeriodFormatQualifier_02 = "D8",
                    DateTimePeriod_03 = serviceDate
                }
            },
            K3_FileInformation = CreateK3(),
            AllNTE = new All_NTE_837P
            {
                NTE_LineNote = new NTE_LineNote
                {
                    NoteReferenceCode_01 = "ADD",
                    BillingNoteText_02 = Constants.UNSAFE_TEXT
                },
                NTE_ThirdPartyOrganizationNotes = new NTE_ThirdPartyOrganizationNotes
                {
                    NoteReferenceCode_01 = "TPO",
                    BillingNoteText_02 = Constants.UNSAFE_TEXT
                }
            },
            AllNM1 = new All_NM1_837P_5{
                Loop2420G = Create2420GLoop(),
                Loop2420H = Create2420HLoop()
            }
        };
    }
    
    private static Loop_2420G_837P Create2420GLoop()
    {
        return new Loop_2420G_837P
        {
            NM1_AmbulancePick_Location = CreateNonPersonNM1WithNoName<NM1_AmbulancePick>("PW"),
            N3_AmbulancePick_LocationAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_AmbulancePick_LocationCity_State_ZipCode = CreateN4<N4_AdditionalPatientInformationContactCity>(city: Constants.SAFE_TEXT)
        };
    }

    private static Loop_2420H_837P Create2420HLoop()
    {
        return new Loop_2420H_837P
        {
            NM1_AmbulanceDrop_Location = CreateNonPersonNM1WithNoName<NM1_AmbulanceDrop>("45"),
            N3_AmbulanceDrop_LocationAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(
                address1: Constants.SAFE_TEXT,
                address2: Constants.SAFE_TEXT),
            N4_AmbulanceDrop_LocationCity_State_ZipCode = CreateN4<N4_AdditionalPatientInformationContactCity>()
        };
    }    
}