using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

public class TS837IGenerator : TransactionGenerator
{
    public TS837I GenerateTransaction(string controlNumber)
    {
        return new TS837I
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
            ImplementationConventionPreference_03 = "005010X223A2"
        };
    }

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

    private static All_NM1_837I_6 CreateAllNM1()
    {
        return new All_NM1_837I_6
        {
            Loop1000A = CreateLoop1000A(),
            Loop1000B = CreateLoop1000B()
        };
    }

    private static Loop_1000A_837I CreateLoop1000A()
    {
        return new Loop_1000A_837I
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

    private static Loop_1000B_837I CreateLoop1000B()
    {
        return new Loop_1000B_837I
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

    private static Loop_2000A_837I Create2000ALoop()
    {
        return new Loop_2000A_837I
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
                ProviderTaxonomyCode_03 = Constants.SAFE_TEXT
            },
            AllNM1 = new All_NM1_837I
            {
                Loop2010AA = CreateLoop2010AA()
            },
            Loop2000B = [Create2000BLoop()]
        };
    }

    private static Loop_2010AA_837I CreateLoop2010AA()
    {
        return new Loop_2010AA_837I
        {
            NM1_BillingProviderName = CreateNonPersonNM1<NM1_BillingProviderName_3>("85", "XX"),            
            N3_BillingProviderAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_BillingProviderCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT),
            REF_BillingProviderTaxIdentification = new REF_BillingProviderTaxIdentification_2
            {
                ReferenceIdentificationQualifier_01 = "EI",
                MemberGrouporPolicyNumber_02 = Constants.SAFE_TEXT
            }
        };
    }

    private static Loop_2000B_837I Create2000BLoop()
    {
        return new Loop_2000B_837I
        {
            HL_SubscriberHierarchicalLevel = new HL_SubscriberHierarchicalLevel
            {
                HierarchicalIDNumber_01 = "2",
                HierarchicalParentIDNumber_02 = "1",
                HierarchicalLevelCode_03 = "22",
                HierarchicalChildCode_04 = "1"
            },
            SBR_SubscriberInformation = new SBR_SubscriberInformation_2
            {
                PayerResponsibilitySequenceNumberCode_01 = "P",
                InsuredGrouporPolicyNumber_03 = Constants.SAFE_TEXT,
                ClaimFilingIndicatorCode_09 = "CI"
            },
            AllNM1 = new All_NM1_837I_2
            {
                Loop2010BA = CreateLoop2010BA(),
                Loop2010BB = CreateLoop2010BB()
            },
            Loop2000C = [Create2000CLoop()]
        };
    }

    private static Loop_2010BA_837I CreateLoop2010BA()
    {
        return new Loop_2010BA_837I
        {
            NM1_SubscriberName = CreatePersonNM1<NM1_SubscriberName_5>("IL", "MI"),
            N3_SubscriberAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_SubscriberCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(),
            DMG_SubscriberDemographicInformation = CreateDMG<DMG_PatientDemographicInformation>(),
            AllREF = new All_REF_837I_2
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
            }
        };
    }

    private static Loop_2010BB_837I CreateLoop2010BB()
    {
        return new Loop_2010BB_837I
        {
            NM1_PayerName = CreateNonPersonNM1<NM1_OtherPayerName>("PR", "PI"),
            N3_PayerAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_PayerCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT)
        };
    }

    private static Loop_2000C_837I Create2000CLoop()
    {
        return new Loop_2000C_837I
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

    private static Loop_2010CA_837I CreateLoop2010CA()
    {
        return new Loop_2010CA_837I
        {
            NM1_PatientName = CreatePersonNM1WithNoIdentifier<NM1_PatientName_3>("QC"),
            N3_PatientAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_PatientCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(),
            DMG_PatientDemographicInformation = CreateDMG<DMG_PatientDemographicInformation>(),
            AllREF = new All_REF_837I_6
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

    private static Loop_2300_837I Create2300Loop()
    {
        return new Loop_2300_837I
        {
            CLM_ClaimInformation = new CLM_ClaimInformation_2
            {
                PatientControlNumber_01 = "26463774",
                TotalClaimChargeAmount_02 = "1000",
                HealthCareServiceLocationInformation_05 = new C023_HealthCareServiceLocationInformation_3
                {
                    FacilityTypeCode_01 = "11",
                    FacilityCodeQualifier_02 = "A",
                    ClaimFrequencyTypeCode_03 = "1"
                },
                ProviderorSupplierSignatureIndicator_06 = "Y",
                AssignmentorPlanParticipationCode_07 = "A",
                BenefitsAssignmentCertificationIndicator_08 = "Y",
                ReleaseofInformationCode_09 = "Y"
            },
            AllDTP = new All_DTP_837I
            {
                DTP_StatementDates = new DTP_StatementDates
                {
                    DateTimeQualifier_01 = "434",
                    DateTimePeriodFormatQualifier_02 = "RD8",
                    DateTimePeriod_03 = "20061001-20061003"
                }
            },
            CL1_InstitutionalClaimCode = new CL1_InstitutionalClaimCode
            {
                AdmissionTypeCode_01 = "1",
                AdmissionSourceCode_02 = "7",
                PatientStatusCode_03 = "01"
            },
            K3_FileInformation = CreateK3(),
            AllNTE = new All_NTE_837I
            {
                NTE_ClaimNote =
                [
                    new NTE_ClaimNote
                    {
                        NoteReferenceCode_01 = "ADD",
                        BillingNoteText_02 = Constants.UNSAFE_TEXT
                    }
                ]
            },
            AllHI = new All_HI_837I
            {
                HI_PrincipalDiagnosis = new HI_PrincipalDiagnosis
                {
                    HealthCareCodeInformation_01 = new C022_HealthCareCodeInformation_8
                    {
                        CodeListQualifierCode_01 = "ABK",
                        IndustryCode_02 = "J189"
                    }
                },
                HI_AdmittingDiagnosis = new HI_AdmittingDiagnosis
                {
                    HealthCareCodeInformation_01 = new C022_HealthCareCodeInformation_11
                    {
                        CodeListQualifierCode_01 = "ABJ",
                        IndustryCode_02 = "J189"
                    }
                }
            },

            Loop2320 = [Create2320Loop()],
            Loop2400 = [CreateServiceLine1(), CreateServiceLine2()]
        };
    }

    private static Loop_2400_837I CreateServiceLine1()
    {
        return new Loop_2400_837I
        {
            LX_ServiceLineNumber = new LX_HeaderNumber
            {
                AssignedNumber_01 = "1"
            },
            SV2_InstitutionalServiceLine = new SV2_InstitutionalServiceLine
            {
                ServiceLineRevenueCode_01 = "0450",
                CompositeMedicalProcedureIdentifier_02 = new C003_CompositeMedicalProcedureIdentifier_8
                {
                    ProductorServiceIDQualifier_01 = "HC",
                    ProcedureCode_02 = "85025"
                },
                LineItemChargeAmount_03 = "500",
                UnitorBasisforMeasurementCode_04 = "UN",
                ServiceUnitCount_05 = "1"
            },
            DTP_Date_ServiceDate = new DTP_ClaimLevelServiceDate
            {
                DateTimeQualifier_01 = "472",
                DateTimePeriodFormatQualifier_02 = "D8",
                DateTimePeriod_03 = "20061001"
            },
            NTE_ThirdPartyOrganizationNotes = new NTE_ThirdPartyOrganizationNotes
            {
                NoteReferenceCode_01 = "TPO",
                BillingNoteText_02 = Constants.UNSAFE_TEXT
            }
        };
    }

    private static Loop_2400_837I CreateServiceLine2()
    {
        return new Loop_2400_837I
        {
            LX_ServiceLineNumber = new LX_HeaderNumber
            {
                AssignedNumber_01 = "2"
            },
            SV2_InstitutionalServiceLine = new SV2_InstitutionalServiceLine
            {
                ServiceLineRevenueCode_01 = "0360",
                CompositeMedicalProcedureIdentifier_02 = new C003_CompositeMedicalProcedureIdentifier_8
                {
                    ProductorServiceIDQualifier_01 = "HC",
                    ProcedureCode_02 = "99231"
                },
                LineItemChargeAmount_03 = "500",
                UnitorBasisforMeasurementCode_04 = "UN",
                ServiceUnitCount_05 = "3"
            },
            DTP_Date_ServiceDate = new DTP_ClaimLevelServiceDate
            {
                DateTimeQualifier_01 = "472",
                DateTimePeriodFormatQualifier_02 = "RD8",
                DateTimePeriod_03 = "20061001-20061003"
            },
            NTE_ThirdPartyOrganizationNotes = new NTE_ThirdPartyOrganizationNotes
            {
                NoteReferenceCode_01 = "TPO",
                BillingNoteText_02 = Constants.UNSAFE_TEXT
            }
        };
    }

    private static Loop_2320_837I Create2320Loop()
    {
        return new Loop_2320_837I
        {
            SBR_OtherSubscriberInformation = new SBR_OtherSubscriberInformation_2
            {
                PayerResponsibilitySequenceNumberCode_01 = "S",
                IndividualRelationshipCode_02 = "18"
            },
            OI_OtherInsuranceCoverageInformation = new OI_OtherInsuranceCoverageInformation_2
            {
                BenefitsAssignmentCertificationIndicator_03 = "Y",
                ReleaseofInformationCode_06 = "Y"
            },
            AllNM1 = new All_NM1_837I_4
            {
                Loop2330A = CreateLoop2330A(),
                Loop2330B = CreateLoop2330B()
            }
        };
    }

    private static Loop_2330A_837I CreateLoop2330A()
    {
        return new Loop_2330A_837I
        {
            NM1_OtherSubscriberName = CreatePersonNM1<NM1_OtherSubscriberName>("IL"),
            N3_OtherSubscriberAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(),
            N4_OtherSubscriberCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(),
            REF_OtherSubscriberSecondaryInformation =
            [
                new REF_OtherSubscriberSecondaryIdentification
                {
                    ReferenceIdentificationQualifier_01 = "SY",
                    MemberGrouporPolicyNumber_02 = Constants.UNSAFE_TEXT
                }
            ]
        };
    }

    private static Loop_2330B_837I CreateLoop2330B()
    {
        return new Loop_2330B_837I
        {
            NM1_OtherPayerName = CreateNonPersonNM1<NM1_OtherPayerName>("PR", "PI"),
            N3_OtherPayerAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_OtherPayerCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT)
        };
    }
}