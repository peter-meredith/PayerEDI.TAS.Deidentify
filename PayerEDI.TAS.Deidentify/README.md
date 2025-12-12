# PayerEDI.TAS.Deidentify - Core Library

## Overview

The PayerEDI.TAS.Deidentify library provides comprehensive deidentification capabilities for healthcare EDI transaction sets (835, 837P, 837I, 837D) using the EdiFabric framework. It removes Protected Health Information (PHI) from X12N files while maintaining transaction integrity.

## Architecture

### Core Processing Flow

```
EDIFileDeidentifier (Entry Point)
    ↓
EdiItemReader (Reads EDI Items)
    ↓
TransactionProcessor (Routes Transactions)
    ↓
Transaction-Specific Deidentifiers (TS835, TS837P, TS837I, TS837D)
    ↓
DeidentifierHelper (PHI Removal Utilities)
```

-   [EDIFileDeidentifier.cs](EDIFileDeidentifier.cs)
-   [EdiItemReader.cs](EdiItemReader.cs)
-   [TransactionProcessor.cs](TransactionProcessor.cs)
-   [TS835Deidentifier.cs](TransactionDeidentifiers/TS835Deidentifier.cs)
-   [TS837PDeidentifier.cs](TransactionDeidentifiers/TS837PDeidentifier.cs)
-   [TS837IDeidentifier.cs](TransactionDeidentifiers/TS837IDeidentifier.cs)
-   [TS837DDeidentifier.cs](TransactionDeidentifiers/TS837DDeidentifier.cs)
-   [DeidentifierHelper.cs](Utilities/DeidentifierHelper.cs)

## Class Documentation (Top-Down)

### 1. Entry Point & Orchestration

#### [`EDIFileDeidentifier`](EDIFileDeidentifier.cs) ([`IEDIFileDeidentifier`](EDIFileDeidentifier.cs))

**Purpose**: Main entry point for the deidentification process. Orchestrates reading, processing, and writing EDI files.

**Key Responsibilities**:

-   Sets the EdiFabric license key
-   Creates EDI readers and writers via builders
-   Orchestrates the read-process-write loop
-   Handles cancellation tokens
-   Returns async enumerable of errors

**Dependencies**:

-   [`IX12NReaderBuilder`](X12NReaderBuilder.cs) - Creates EDI readers
-   [`IX12NWriterBuilder`](X12NWriterBuilder.cs) - Creates EDI writers
-   [`IEdiItemReader`](IEdiItemReader.cs) - Reads individual EDI items
-   [`ITransactionProcessor`](ITransactionProcessor.cs) - Processes and deidentifies transactions

**Method**: `Deidentify(Stream inputStream, Stream outputStream, CancellationToken cancellationToken)`

**⚠️ Modification Likelihood**: LOW - Core orchestration logic is stable

---

### 2. Reading & Routing Layer

#### [`EdiItemReader`](EdiItemReader.cs) ([`IEdiItemReader`](IEdiItemReader.cs))

**Purpose**: Reads individual items from an EDI stream and captures any errors during reading.

**Key Responsibilities**:

-   Reads next item from EDI reader
-   Captures unsupported transaction type exceptions
-   Returns item, error context, and exception messages

**Method**: `ReadNextItemAsync(`[`IX12NReaderAdapter`](X12NReaderAdapter.cs)` reader, CancellationToken cancellationToken)`

**⚠️ Modification Likelihood**: LOW - Simple wrapper around EdiFabric reader

---

#### [`TransactionProcessor`](TransactionProcessor.cs) ([`ITransactionProcessor`](ITransactionProcessor.cs))

**Purpose**: Routes different transaction types to their appropriate deidentifiers.

**Key Responsibilities**:

-   Identifies transaction type (TS837P, TS837I, TS837D, TS835)
-   Routes to appropriate deidentifier
-   Handles ISA and GS segments (passes through without modification)
-   Writes deidentified transactions to output

**Dependencies**:

-   [`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS837PWrapper`](Utilities/TS837PWrapper.cs)`>`
-   [`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS837IWrapper`](Utilities/TS837IWrapper.cs)`>`
-   [`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS837DWrapper`](Utilities/TS837DWrapper.cs)`>`
-   [`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS835Wrapper`](Utilities/TS835Wrapper.cs)`>`

**Method**: `ProcessItemAsync(IEdiItem item, `[`IX12NWriter`](X12NWriterAdapter.cs)` writer, CancellationToken cancellationToken)`

**⚠️ Modification Likelihood**: MEDIUM - Add logic here when supporting new transaction types

---

### 3. Transaction-Specific Deidentifiers (HIGH MODIFICATION AREA)

#### [`ITransactionDeidentifier<T_TransactionType>`](TransactionDeidentifiers/ITransactionDeidentifier.cs)

**Purpose**: Generic interface for all transaction deidentifiers.

**Method**: `Deidentifiy(T_TransactionType transaction)` → Returns [`SnipErrors`](SnipErrors.cs)`?`

---

#### [`TS837P_Deidentifier`](TransactionDeidentifiers/TS837PDeidentifier.cs) ([`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS837PWrapper`](Utilities/TS837PWrapper.cs)`>`)

**Purpose**: Deidentifies 837P Professional Claim transactions.

**Key Responsibilities**:

-   Validates transaction structure
-   Deidentifies billing provider information (Loop2000A)
-   Deidentifies subscriber information (Loop2000B)
-   Deidentifies patient information (Loop2000C)
-   Removes PHI from names, addresses, SSNs, contact info, claim numbers

**Configuration**: Uses [`TS837POptions`](Configuration/EDIDeidentificationOptions.cs) from [`EDIDeidentificationOptions`](Configuration/EDIDeidentificationOptions.cs)

**Processing Hierarchy**:

-   Loop2000A (Billing Provider Level)
    -   Loop2010AA (Billing Provider Name)
-   Loop2000B (Subscriber Level)
    -   Loop2010BA (Subscriber Name)
-   Loop2000C (Patient Level)
    -   Loop2010CA (Patient Name)
    -   Loop2300 (Claim Information)
    -   Loop2310 (Referring/Rendering Provider)
    -   Loop2320 (Other Subscriber Information)
    -   Loop2400 (Service Line)

**⚠️ Modification Likelihood**: HIGH - Modify when changing PHI removal rules for 837P

---

#### [`TS837I_Deidentifier`](TransactionDeidentifiers/TS837IDeidentifier.cs) ([`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS837IWrapper`](Utilities/TS837IWrapper.cs)`>`)

**Purpose**: Deidentifies 837I Institutional Claim transactions.

**Key Responsibilities**:

-   Validates transaction structure
-   Deidentifies subscriber information (Loop2000B)
-   Deidentifies patient information (Loop2000C)
-   Removes PHI from names, addresses, SSNs, contact info, claim numbers

**Configuration**: Uses [`TS837IOptions`](Configuration/EDIDeidentificationOptions.cs) from [`EDIDeidentificationOptions`](Configuration/EDIDeidentificationOptions.cs)

**Processing Hierarchy**:

-   Loop2000A (Billing Provider Level)
-   Loop2000B (Subscriber Level)
    -   Loop2010BA (Subscriber Name)
-   Loop2000C (Patient Level)
    -   Loop2010CA (Patient Name)
    -   Loop2300 (Claim Information)
    -   Loop2310 (Attending/Operating Provider)
    -   Loop2320 (Other Subscriber Information)
    -   Loop2400 (Service Line)

**⚠️ Modification Likelihood**: HIGH - Modify when changing PHI removal rules for 837I

---

#### [`TS837D_Deidentifier`](TransactionDeidentifiers/TS837DDeidentifier.cs) ([`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS837DWrapper`](Utilities/TS837DWrapper.cs)`>`)

**Purpose**: Deidentifies 837D Dental Claim transactions.

**Key Responsibilities**:

-   Validates transaction structure
-   Deidentifies billing provider information (Loop2000A)
-   Deidentifies subscriber information (Loop2000B)
-   Deidentifies patient information (Loop2000C)
-   Removes PHI from names, addresses, SSNs, contact info, claim numbers

**Configuration**: Uses [`TS837DOptions`](Configuration/EDIDeidentificationOptions.cs) from [`EDIDeidentificationOptions`](Configuration/EDIDeidentificationOptions.cs)

**Processing Hierarchy**:

-   Loop2000A (Billing Provider Level)
    -   Loop2010AA (Billing Provider Name)
-   Loop2000B (Subscriber Level)
    -   Loop2010BA (Subscriber Name)
-   Loop2000C (Patient Level)
    -   Loop2010CA (Patient Name)
    -   Loop2300 (Claim Information)
    -   Loop2310 (Referring/Rendering Provider)
    -   Loop2320 (Other Subscriber Information)
    -   Loop2400 (Service Line)

**⚠️ Modification Likelihood**: HIGH - Modify when changing PHI removal rules for 837D

---

#### [`TS835Deidentifier`](TransactionDeidentifiers/TS835Deidentifier.cs) ([`ITransactionDeidentifier`](TransactionDeidentifiers/ITransactionDeidentifier.cs)`<`[`TS835Wrapper`](Utilities/TS835Wrapper.cs)`>`)

**Purpose**: Deidentifies 835 Health Care Claim Payment/Advice transactions.

**Key Responsibilities**:

-   Validates transaction structure
-   Deidentifies patient and subscriber information
-   Removes PHI from payment, remittance, and claim adjustment data
-   Deidentifies names, SSNs, and identifiers

**Configuration**: Uses [`TS835Options`](Configuration/EDIDeidentificationOptions.cs) from [`EDIDeidentificationOptions`](Configuration/EDIDeidentificationOptions.cs)

**Processing Hierarchy**:

-   Loop2000 (Provider Summary)
    -   Loop2100 (Claim Payment Information)
        -   NM1 QC (Patient Name)
        -   NM1 IL (Insured/Subscriber Name)
        -   NM1 74 (Corrected Patient/Insured Name)
        -   NM1 TT (Other Subscriber Name)
        -   REF SY (Social Security Number)

**⚠️ Modification Likelihood**: HIGH - Modify when changing PHI removal rules for 835

---

### 4. Utility Classes

#### [`DeidentifierHelper`](Utilities/DeidentifierHelper.cs) ([`IDeidentifierHelper`](Utilities/DeidentifierHelper.cs))

**Purpose**: Centralized utility for performing common deidentification operations on EDI segments.

**Key Methods**:

-   `Deidentify(NM1? nm1, string firstName, string lastName, string identifier)` - Name segment
-   `Deidentify(N3? n3, string address1, string address2)` - Address segment
-   `Deidentify(N4? n4, string cityName)` - City/State/ZIP segment
-   `Deidentify(PER per, string contactName, string phoneNumber, string phoneExtension, string emailAddress)` - Contact segment
-   `Deidentify(NTE? nte, string billingNoteText)` - Note segment
-   `DeidentifyId(REF? refSy, string memberGroupPolicyNumber)` - Reference ID
-   `DeidentifyIdIfCouldBeSocialSecurityNumber(REF? refSy, string memberGroupPolicyNumber)` - SSN detection & replacement
-   `Deidentify(CLM clm)` - Claim segment with random control number generation
-   `DeidentifyK3(IEnumerable<K3>? k3s, string fixedFormatInformation)` - K3 segment

**Static Helpers**:

-   `ShouldReplace(string? value)` - Determines if value should be replaced
-   `CouldBeSocialSecurityNumber(string identifier)` - Detects potential SSNs (9 digits)

**⚠️ Modification Likelihood**: HIGH - Add new methods here when deidentifying new segment types

---

#### Wrapper Classes

**Purpose**: Provide strongly-typed access to transaction objects for deidentifiers.

-   [`TS837PWrapper`](Utilities/TS837PWrapper.cs) - Wraps `TS837P` transaction
-   [`TS837IWrapper`](Utilities/TS837IWrapper.cs) - Wraps `TS837I` transaction
-   [`TS837DWrapper`](Utilities/TS837DWrapper.cs) - Wraps `TS837D` transaction
-   [`TS835Wrapper`](Utilities/TS835Wrapper.cs) - Wraps `TS835` transaction

**⚠️ Modification Likelihood**: LOW - Only modify when adding convenience methods

---

### 5. Builder Classes (Infrastructure)

#### [`X12NReaderBuilder`](X12NReaderBuilder.cs) ([`IX12NReaderBuilder`](X12NReaderBuilder.cs))

**Purpose**: Factory for creating X12N reader adapters.

**Method**: `BuildReader(Stream stream, Func<ISA, GS, ST, TypeInfo> typeFactory, X12ReaderSettings? settings)`

**⚠️ Modification Likelihood**: LOW - Infrastructure component

---

#### [`X12NWriterBuilder`](X12NWriterBuilder.cs) ([`IX12NWriterBuilder`](X12NWriterBuilder.cs))

**Purpose**: Factory for creating X12N writer adapters.

**Method**: `BuildWriter(Stream stream, X12WriterSettings? settings)`

**⚠️ Modification Likelihood**: LOW - Infrastructure component

---

#### [`X12NReaderAdapter`](X12NReaderAdapter.cs) ([`IX12NReaderAdapter`](X12NReaderAdapter.cs))

**Purpose**: Adapter around EdiFabric's `X12Reader` for dependency injection and testability.

**⚠️ Modification Likelihood**: LOW - Thin wrapper

---

#### [`X12NWriterAdapter`](X12NWriterAdapter.cs) ([`IX12NWriter`](X12NWriterAdapter.cs))

**Purpose**: Adapter around EdiFabric's `X12Writer` for dependency injection and testability.

**⚠️ Modification Likelihood**: LOW - Thin wrapper

---

### 6. Configuration

#### [`EDIDeidentificationOptions`](Configuration/EDIDeidentificationOptions.cs)

**Purpose**: Root configuration object containing all deidentification settings.

**Properties**:

-   `EdiFabricKey` - License key for EdiFabric library
-   `TS835` - Configuration for 835 transactions ([`TS835Options`](Configuration/EDIDeidentificationOptions.cs))
-   `TS837P` - Configuration for 837P transactions ([`TS837POptions`](Configuration/EDIDeidentificationOptions.cs))
-   `TS837D` - Configuration for 837D transactions ([`TS837DOptions`](Configuration/EDIDeidentificationOptions.cs))
-   `TS837I` - Configuration for 837I transactions ([`TS837IOptions`](Configuration/EDIDeidentificationOptions.cs))

Each transaction-specific options class contains replacement values for:

-   Names (First, Last, Middle)
-   Identifiers (SSN, Member IDs)
-   Addresses (Street, City)
-   Contact Information (Phone, Email, Extensions)
-   Provider Information
-   Claim Numbers

**⚠️ Modification Likelihood**: MEDIUM - Add properties when deidentifying new fields

---

#### Transaction Options Classes

-   [`TS835Options`](Configuration/EDIDeidentificationOptions.cs) - 835 transaction replacement values
-   [`TS837POptions`](Configuration/EDIDeidentificationOptions.cs) - 837P transaction replacement values
-   [`TS837DOptions`](Configuration/EDIDeidentificationOptions.cs) - 837D transaction replacement values
-   [`TS837IOptions`](Configuration/EDIDeidentificationOptions.cs) - 837I transaction replacement values

**⚠️ Modification Likelihood**: MEDIUM - Add fields when expanding deidentification scope

---

### 7. Error Handling & Validation

#### [`SnipErrors`](SnipErrors.cs)

**Purpose**: Record class that captures deidentification errors.

**Properties**:

-   `ErrorMessages` - Collection of error message strings
-   [`SnipLevel`](SnipLevel.cs) - Severity level of the error
-   `STControlNumber` - Transaction set control number (optional)

**⚠️ Modification Likelihood**: LOW - Data class

---

#### [`SnipLevel`](SnipLevel.cs)

**Purpose**: Enum representing error severity levels (1-7).

**⚠️ Modification Likelihood**: LOW - Enum

---

#### [`UnsupportedTransactionTypeException`](UnsupportedTransactionTypeException.cs)

**Purpose**: Custom exception thrown when encountering unsupported transaction types.

**⚠️ Modification Likelihood**: LOW - Exception class

---

## Most Likely Modification Points

### 🔴 HIGH Priority (Frequent Changes)

1. **Transaction Deidentifiers** ([TS837PDeidentifier.cs](TransactionDeidentifiers/TS837PDeidentifier.cs), [TS837IDeidentifier.cs](TransactionDeidentifiers/TS837IDeidentifier.cs), [TS837DDeidentifier.cs](TransactionDeidentifiers/TS837DDeidentifier.cs), [TS835Deidentifier.cs](TransactionDeidentifiers/TS835Deidentifier.cs))

    - **When**: Adding/removing PHI fields to deidentify
    - **Why**: Business requirements change for what constitutes PHI
    - **Example**: Add deidentification for additional NM1 segments or new loop levels

2. **DeidentifierHelper** ([DeidentifierHelper.cs](Utilities/DeidentifierHelper.cs))

    - **When**: Adding new segment types to deidentify
    - **Why**: Supporting new EDI segments or field types
    - **Example**: Add method for deidentifying DTP (Date/Time) segments

3. **Configuration Options** ([EDIDeidentificationOptions.cs](Configuration/EDIDeidentificationOptions.cs), [TS837POptions.cs](Configuration/EDIDeidentificationOptions.cs), etc.)
    - **When**: Adding replacement values for new fields
    - **Why**: New PHI fields require configuration
    - **Example**: Add properties for provider NPI numbers

### 🟡 MEDIUM Priority (Occasional Changes)

4. **TransactionProcessor** ([TransactionProcessor.cs](TransactionProcessor.cs))

    - **When**: Adding support for new transaction types (e.g., 270, 271, 276, 277)
    - **Why**: Expanding scope beyond current 835/837 transactions
    - **Example**: Add routing for TS270 eligibility inquiries

5. **EDIFileDeidentifier** ([EDIFileDeidentifier.cs](EDIFileDeidentifier.cs))
    - **When**: Changing overall processing flow or adding global error handling
    - **Why**: Architecture changes or cross-cutting concerns
    - **Example**: Add transaction-level logging or metrics

### 🟢 LOW Priority (Rare Changes)

6. **EdiItemReader** ([EdiItemReader.cs](EdiItemReader.cs))

    - **When**: Changing error handling strategy
    - **Why**: Usually stable wrapper

7. **Builder/Adapter Classes** ([X12NReaderBuilder.cs](X12NReaderBuilder.cs), [X12NWriterBuilder.cs](X12NWriterBuilder.cs), etc.)

    - **When**: Upgrading EdiFabric library with breaking changes
    - **Why**: Infrastructure components

8. **Wrapper Classes** ([TS837PWrapper.cs](Utilities/TS837PWrapper.cs), etc.)
    - **When**: Adding convenience methods
    - **Why**: Abstraction layer changes

## Common Modification Scenarios

### Adding a New Field to Deidentify

1. Add a replacement value to the configuration (e.g., [TS837POptions.cs](Configuration/EDIDeidentificationOptions.cs))
2. Add a deidentification call in the respective transaction deidentifier (e.g., [TS837PDeidentifier.cs](TransactionDeidentifiers/TS837PDeidentifier.cs))
3. Update `appsettings.json` with the replacement value
4. Add unit tests

### Adding deidentification for a New Segment Type

1. Add new method to [DeidentifierHelper.cs](Utilities/DeidentifierHelper.cs)
2. Call the method from the respective transaction deidentifier
3. Add unit test for the new helper method

### Supporting a New Transaction Type (e.g., 270 Eligibility)

1. Create a wrapper class (e.g., `TS270Wrapper.cs`)
2. Create an options class (e.g., `TS270Options.cs`)
3. Create the deidentifier (e.g., `TS270Deidentifier.cs`)
4. Register the deidentifier in DI container
5. Add routing logic to [TransactionProcessor.cs](TransactionProcessor.cs)
6. Add unit tests

### Changing Deidentification Logic

1. Locate the transaction deidentifier class
2. Navigate to the appropriate Loop method (e.g., `DeidentifyLoop2000B`)
3. Modify the `_dh.Deidentify(...)` calls
4. Update unit tests to reflect new behavior

## Testing Strategy

Each class has corresponding tests in `PayerEDI.TAS.Deidentify.Tests`:

-   `EDIFileDeidentifierTests.cs`
-   `TransactionProcessorTests.cs`
-   `DeidentifierHelperTests.cs`
-   `TS837PDeidentifierTests.cs`
-   `TS837IDeidentifierTests.cs`
-   `TS837DDeidentifierTests.cs`
-   `TS835DeidentifierTests.cs`
-   `EdiItemReaderTests.cs`

When modifying code, ensure corresponding tests are updated or added.

## Dependencies

### External

-   **EdiFabric** (10.7.5) - X12 EDI framework
-   **EdiFabric.Templates.Hipaa** (2.7.6) - HIPAA transaction templates
-   **Microsoft.Extensions.Logging** (9.0.0) - Logging abstractions

## Project Structure

```
PayerEDI.TAS.Deidentify/
├── Configuration/           (Configuration classes)
│   └── EDIDeidentificationOptions.cs
├── TransactionDeidentifiers/   (Transaction-specific logic) ⚠️ HIGH CHANGE
│   ├── ITransactionDeidentifier.cs
│   ├── TS835Deidentifier.cs
│   ├── TS837DDeidentifier.cs
│   ├── TS837IDeidentifier.cs
│   └── TS837PDeidentifier.cs
├── Utilities/              (Shared helpers) ⚠️ HIGH CHANGE
│   ├── DeidentifierHelper.cs
│   ├── TS835Wrapper.cs
│   ├── TS837DWrapper.cs
│   ├── TS837IWrapper.cs
│   └── TS837PWrapper.cs
├── EDIFileDeidentifier.cs  (Main entry point)
├── TransactionProcessor.cs (Router) ⚠️ MEDIUM CHANGE
├── EdiItemReader.cs        (Reader wrapper)
├── X12NReaderBuilder.cs    (Factory)
├── X12NWriterBuilder.cs    (Factory)
├── X12NReaderAdapter.cs    (Adapter)
├── X12NWriterAdapter.cs    (Adapter)
├── SnipErrors.cs          (Error model)
├── SnipLevel.cs           (Error severity)
└── UnsupportedTransactionTypeException.cs
```

## Quick Reference

| Task                      | Primary Class             | Supporting Classes                         |
| ------------------------- | ------------------------- | ------------------------------------------ |
| Add new PHI field         | Transaction Deidentifiers | DeidentifierHelper, Options                |
| Add new segment type      | DeidentifierHelper        | Transaction Deidentifiers                  |
| Add new transaction type  | TransactionProcessor      | New Deidentifier, New Wrapper, New Options |
| Change replacement values | Options classes           | appsettings.json                           |
| Modify processing flow    | EDIFileDeidentifier       | -                                          |

---

**Last Updated**: December 12, 2025
