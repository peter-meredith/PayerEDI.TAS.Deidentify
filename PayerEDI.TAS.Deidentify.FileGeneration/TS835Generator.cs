using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;

namespace PayerEDI.TAS.Deidentify.FileGeneration;

/// <summary>
/// Generates TS835 (Health Care Claim Payment/Advice) transactions for testing and validation.
/// Creates transactions with control segments, organizational loops (1000A and 1000B), 
/// and all required segments and elements.
/// </summary>
public class TS835Generator : TransactionGenerator
{
    /// <summary>
    /// Generates a complete TS835 transaction with the specified control number.
    /// </summary>
    /// <param name="controlNumber">The transaction set control number</param>
    /// <returns>A fully populated TS835 transaction</returns>
    public TS835 GenerateTransaction(string controlNumber)
    {
        return new TS835
        {
            ST = CreateST(controlNumber),
            BPR_FinancialInformation = CreateBPR(),
            TRN_ReassociationTraceNumber = CreateTRN(),
            AllN1 = new All_N1_835
            {
                Loop1000A = CreateLoop1000A(),
                Loop1000B = CreateLoop1000B()
            },
            Loop2000 = [CreateLoop2000()]
        };
    }

    /// <summary>
    /// Creates the ST (Transaction Set Header) segment for the 835 transaction.
    /// </summary>
    /// <param name="controlNumber">The transaction set control number</param>
    /// <returns>Populated ST segment</returns>
    private static ST CreateST(string controlNumber)
    {
        return new ST
        {
            TransactionSetIdentifierCode_01 = "835",
            TransactionSetControlNumber_02 = controlNumber.PadLeft(9, '0'),
            ImplementationConventionPreference_03 = "005010X221A1"
        };
    }

    /// <summary>
    /// Creates the BPR (Financial Information) segment containing payment details.
    /// </summary>
    /// <returns>Populated BPR segment</returns>
    private static BPR_FinancialInformation_2 CreateBPR()
    {
        return new BPR_FinancialInformation_2
        {
            TransactionHandlingCode_01 = "I",
            TotalPremiumPaymentAmount_02 = "800.00",
            CreditorDebitFlagCode_03 = "C",
            PaymentMethodCode_04 = "CHK",
            PaymentFormatCode_05 = null,
            DepositoryFinancialInstitutionDFIIdentificationNumberQualifier_06 = "01",
            OriginatingDepositoryFinancialInstitutionDFIIdentifier_07 = Constants.SAFE_TEXT,
            AccountNumberQualifier_08 = "DA",
            SenderBankAccountNumber_09 = Constants.SAFE_TEXT,
            PayerIdentifier_10 = FixLength(Constants.SAFE_TEXT, 10),
            OriginatingCompanySupplementalCode_11 = null,
            DepositoryFinancialInstitutionDFIIdentificationNumberQualifier_12 = "01",
            ReceivingDepositoryFinancialInstitutionDFIIdentifier_13 = Constants.SAFE_TEXT,
            AccountNumberQualifier_14 = "DA",
            ReceiverBankAccountNumber_15 = Constants.SAFE_TEXT,
            CheckIssueorEFTEffectiveDate_16 = DateTime.Now.ToString("yyyyMMdd"),
            BusinessFunctionCode_17 = null,
            DFIIDNumberQualifier_18 = null,
            DFIIdentificationNumber_19 = null,
            AccountNumberQualifier_20 = null,
            AccountNumber_21 = null
        };
    }

    /// <summary>
    /// Creates the TRN (Reassociation Trace Number) segment.
    /// </summary>
    /// <returns>Populated TRN segment</returns>
    private static TRN_DependentTraceNumber CreateTRN()
    {
        return new TRN_DependentTraceNumber
        {
            TraceTypeCode_01 = "1",
            CurrentTransactionTraceNumber_02 = Constants.SAFE_TEXT,
            OriginatingCompanyIdentifier_03 = FixLength(Constants.SAFE_TEXT, 10),
            ReferenceIdentification_04 = null
        };
    }

    private static string? FixLength(string value, int length)
    {
        if (string.IsNullOrEmpty(value))
            return null;
        return value.Length < length
            ? value.PadLeft(length, ' ') 
            : value[..length];
            
    }

    /// <summary>
    /// Creates Loop 1000A containing payer identification and contact information.
    /// </summary>
    /// <returns>Populated Loop_1000A_835</returns>
    private static Loop_1000A_835 CreateLoop1000A()
    {
        return new Loop_1000A_835
        {
            N1_PayerIdentification = new N1_PayerIdentification
            {
                EntityIdentifierCode_01 = "PR",
                PremiumPayerName_02 = Constants.SAFE_TEXT,
                IdentificationCodeQualifier_03 = "XV",
                IntermediaryBankIdentifier_04 = Constants.SAFE_TEXT,
                EntityRelationshipCode_05 = null,
                EntityIdentifierCode_06 = null
            },
            N3_PayerAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_PayerCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT),
            REF_AdditionalPayerIdentification =
            [
                new REF_AdditionalPayerIdentification
                {
                    ReferenceIdentificationQualifier_01 = "2U",
                    MemberGrouporPolicyNumber_02 = Constants.SAFE_TEXT,
                    Description_03 = null,
                    ReferenceIdentifier_04 = null
                }
            ],
            AllPER = new All_PER_835
            {
                PER_PayerBusinessContactInformation = new PER_PayerBusinessContactInformation
                {
                    ContactFunctionCode_01 = "CX",
                    ResponseContactName_02 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_03 = "TE",
                    ResponseContactCommunicationNumber_04 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_05 = "EX",
                    ResponseContactCommunicationNumber_06 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_07 = null,
                    ResponseContactCommunicationNumber_08 = null,
                    ContactInquiryReference_09 = null
                },
                PER_PayerTechnicalContactInformation =
                [
                    new PER_PayerTechnicalContactInformation
                    {
                        ContactFunctionCode_01 = "BL",
                        ResponseContactName_02 = Constants.SAFE_TEXT,
                        CommunicationNumberQualifier_03 = "TE",
                        ResponseContactCommunicationNumber_04 = Constants.SAFE_TEXT,
                        CommunicationNumberQualifier_05 = "EM",
                        ResponseContactCommunicationNumber_06 = Constants.SAFE_TEXT,
                        CommunicationNumberQualifier_07 = null,
                        ResponseContactCommunicationNumber_08 = null,
                        ContactInquiryReference_09 = null
                    }
                ],
                PER_PayerWEBSite = new PER_PayerWEBSite
                {
                    ContactFunctionCode_01 = "IC",
                    ResponseContactName_02 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_03 = "UR",
                    ResponseContactCommunicationNumber_04 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_05 = null,
                    ResponseContactCommunicationNumber_06 = null,
                    CommunicationNumberQualifier_07 = null,
                    ResponseContactCommunicationNumber_08 = null,
                    ContactInquiryReference_09 = null
                }
            }
        };
    }

    /// <summary>
    /// Creates Loop 1000B containing payee identification and contact information.
    /// </summary>
    /// <returns>Populated Loop_1000B_835</returns>
    private static Loop_1000B_835 CreateLoop1000B()
    {
        return new Loop_1000B_835
        {
            N1_PayeeIdentification = new N1_PayeeIdentification
            {
                EntityIdentifierCode_01 = "PE",
                PremiumPayerName_02 = Constants.SAFE_TEXT,
                IdentificationCodeQualifier_03 = "XX",
                IntermediaryBankIdentifier_04 = Constants.SAFE_TEXT,
                EntityRelationshipCode_05 = null,
                EntityIdentifierCode_06 = null
            },
            N3_PayeeAddress = CreateN3<N3_AdditionalPatientInformationContactAddress>(Constants.SAFE_TEXT, Constants.SAFE_TEXT),
            N4_PayeeCity_State_ZIPCode = CreateN4<N4_AdditionalPatientInformationContactCity>(Constants.SAFE_TEXT),
            REF_PayeeAdditionalIdentification =
            [
                new REF_PayeeAdditionalIdentification
                {
                    ReferenceIdentificationQualifier_01 = "PQ",
                    MemberGrouporPolicyNumber_02 = Constants.SAFE_TEXT,
                    Description_03 = null,
                    ReferenceIdentifier_04 = null
                }
            ],
            RDM_RemittanceDeliveryMethod = new RDM_RemittanceDeliveryMethod
            {
                RemittanceDeliveryMethodCode_01 = "EM",
                PremiumReceiversLastorOrganizationName_02 = Constants.SAFE_TEXT,
                PremiumReceiversCommunicationNumber_03 = Constants.SAFE_TEXT,
                ReferenceIdentifier_04 = null,
                ReferenceIdentifier_05 = null
            }
        };
    }

    /// <summary>
    /// Creates Loop 2000 containing provider summary information and claim payment loops.
    /// </summary>
    /// <returns>Populated Loop_2000_835</returns>
    private static Loop_2000_835 CreateLoop2000()
    {
        return new Loop_2000_835
        {
            LX_HeaderNumber = new LX_HeaderNumber
            {
                AssignedNumber_01 = "1"
            },
            TS3_ProviderSummaryInformation = new TS3_ProviderSummaryInformation
            {
                ProviderIdentifier_01 = Constants.SAFE_TEXT,
                FacilityTypeCode_02 = "11",
                FiscalPeriodDate_03 = DateTime.Now.ToString("yyyyMMdd"),
                TotalClaimCount_04 = "1",
                TotalClaimChargeAmount_05 = "1000.00",
                MonetaryAmount_06 = null,
                MonetaryAmount_07 = null,
                MonetaryAmount_08 = null,
                MonetaryAmount_09 = null,
                MonetaryAmount_10 = null,
                MonetaryAmount_11 = null,
                MonetaryAmount_12 = null,
                TotalMSPPayerAmount_13 = null,
                MonetaryAmount_14 = null,
                TotalNonLabChargeAmount_15 = null,
                MonetaryAmount_16 = null,
                TotalHCPCSReportedChargeAmount_17 = null,
                TotalHCPCSPayableAmount_18 = null,
                MonetaryAmount_19 = null,
                TotalProfessionalComponentAmount_20 = null,
                TotalMSPPatientLiabilityMetAmount_21 = null,
                TotalPatientReimbursementAmount_22 = null,
                TotalPIPClaimCount_23 = null,
                TotalPIPAdjustmentAmount_24 = null
            },
            TS2_ProviderSupplementalSummaryInformation = null,
            Loop2100 = [CreateLoop2100()]
        };
    }

    /// <summary>
    /// Creates Loop 2100 containing claim payment information and service line loops.
    /// </summary>
    /// <returns>Populated Loop_2100_835</returns>
    private static Loop_2100_835 CreateLoop2100()
    {
        return new Loop_2100_835
        {
            CLP_ClaimPaymentInformation = new CLP_ClaimPaymentInformation
            {
                PatientControlNumber_01 = Constants.SAFE_TEXT,
                ClaimStatusCode_02 = "1",
                TotalClaimChargeAmount_03 = "1000.00",
                ClaimPaymentAmount_04 = "800.00",
                PatientResponsibilityAmount_05 = "100.00",
                ClaimFilingIndicatorCode_06 = "12",
                PayerClaimControlNumber_07 = Constants.SAFE_TEXT,
                FacilityTypeCode_08 = null,
                ClaimFrequencyCode_09 = null,
                PatientStatusCode_10 = null,
                DiagnosisRelatedGroupDRGCode_11 = null,
                DiagnosisRelatedGroupDRGWeight_12 = null,
                DischargeFraction_13 = null,
                YesNoConditionorResponseCode_14 = null
            },
            
            AllNM1 = new All_NM1_835
            {
                NM1_PatientName = CreatePersonNM1<NM1_PatientName_2>("QC", "MI"),
                NM1_InsuredName = CreatePersonNM1<NM1_InsuredName>("IL", "MI"),
                NM1_CorrectedPatient_InsuredName = null,
                NM1_ServiceProviderName = CreatePersonNM1WithNoIdentifier<NM1_ServiceProviderName_3>("74"),
                NM1_CrossoverCarrierName = null,
                NM1_CorrectedPriorityPayerName = null,
                NM1_OtherSubscriberName = CreateNonPersonNM1<NM1_OtherSubscriberName_2>("GB", "MI"),
            },
            MIA_InpatientAdjudicationInformation = null,
            MOA_OutpatientAdjudicationInformation = null,
            AllREF = new All_REF_835
            {
                REF_OtherClaimRelatedIdentification = 
                [                    
                    new REF_OtherClaimRelatedIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "SY",
                        MemberGrouporPolicyNumber_02 = Constants.UNSAFE_TEXT,
                        Description_03 = null,
                        ReferenceIdentifier_04 = null
                    }
                ],
                REF_RenderingProviderIdentification = null
            },
            AllDTM = new All_DTM_835
            {
                DTM_StatementFromorToDate = 
                [
                    new DTM_StatementFromorToDate
                    {
                        DateTimeQualifier_01 = "232",
                        Date_02 = DateTime.Now.ToString("yyyyMMdd"),
                        Time_03 = null,
                        TimeCode_04 = null,
                        DateTimePeriodFormatQualifier_05 = null,
                        DateTimePeriod_06 = null
                    }
                ],
                DTM_CoverageExpirationDate = null,
                DTM_ClaimReceivedDate = null
            },
            PER_ClaimContactInformation = 
            [
                new PER_ClaimContactInformation
                {
                    ContactFunctionCode_01 = "CX",
                    ResponseContactName_02 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_03 = "TE",
                    ResponseContactCommunicationNumber_04 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_05 = "EX",
                    ResponseContactCommunicationNumber_06 = Constants.SAFE_TEXT,
                    CommunicationNumberQualifier_07 = null,
                    ResponseContactCommunicationNumber_08 = null,
                    ContactInquiryReference_09 = null
                }
            ],
            AMT_ClaimSupplementalInformation = 
            [
                new AMT_ClaimSupplementalInformation
                {
                    AmountQualifierCode_01 = "AU",
                    TotalClaimChargeAmount_02 = "100.00",
                    CreditDebitFlagCode_03 = null
                }
            ],
            Loop2110 = [CreateLoop2110()]
        };
    }

    /// <summary>
    /// Creates Loop 2110 containing service line payment information.
    /// </summary>
    /// <returns>Populated Loop_2110_835</returns>
    private static Loop_2110_835 CreateLoop2110()
    {
        return new Loop_2110_835
        {
            SVC_ServicePaymentInformation = new SVC_ServicePaymentInformation
            {
                CompositeMedicalProcedureIdentifier_01 = new C003_CompositeMedicalProcedureIdentifier_16
                {
                    ProductorServiceIDQualifier_01 = "HC",
                    ProcedureCode_02 = "99213",
                    ProcedureModifier_03 = null,
                    ProcedureModifier_04 = null,
                    ProcedureModifier_05 = null,
                    ProcedureModifier_06 = null,
                    Description_07 = null,
                    ProductServiceID_08 = null
                },
                LineItemChargeAmount_02 = "1000.00",
                MonetaryAmount_03 = "800.00",
                RevenueCode_04 = null,
                Quantity_05 = "1",
                CompositeMedicalProcedureIdentifier_06 = null,
                UnitsofServiceCount_07 = null
            },
            DTM_ServiceDate = 
            [
                new DTM_ServiceDate
                {
                    DateTimeQualifier_01 = "472",
                    Date_02 = DateTime.Now.ToString("yyyyMMdd"),
                    Time_03 = null,
                    TimeCode_04 = null,
                    DateTimePeriodFormatQualifier_05 = null,
                    DateTimePeriod_06 = null
                }
            ],
            CAS_ServiceAdjustment =
            [
                new CAS_ClaimsAdjustment
                {
                    ClaimAdjustmentGroupCode_01 = "CO",
                    AdjustmentReasonCode_02 = "45",
                    AdjustmentAmount_03 = "100.00"
                },
                new CAS_ClaimsAdjustment
                {
                    ClaimAdjustmentGroupCode_01 = "PR",
                    AdjustmentReasonCode_02 = "1",
                    AdjustmentAmount_03 = "100.00"
                }
            ],
            AllREF = new All_REF_835_2
            {
                REF_ServiceIdentification = 
                [
                    new REF_ServiceIdentification
                    {
                        ReferenceIdentificationQualifier_01 = "6R",
                        MemberGrouporPolicyNumber_02 = Constants.SAFE_TEXT,
                        Description_03 = null,
                        ReferenceIdentifier_04 = null
                    }
                ],
                REF_LineItemControlNumber = null,
                REF_RenderingProviderInformation = null,
                REF_HealthCarePolicyIdentification = null
            },
            AMT_ServiceSupplementalAmount = 
            [
                new AMT_ServiceSupplementalAmount
                {
                    AmountQualifierCode_01 = "B6",
                    TotalClaimChargeAmount_02 = "100.00",
                    CreditDebitFlagCode_03 = null
                }
            ],
            LQ_HealthCareRemarkCodes = 
            [
                new LQ_HealthCareRemarkCodes
                {
                    CodeListQualifierCode_01 = "HE",
                    FormIdentifier_02 = "N89"
                }
            ]
        };
    }       
}
