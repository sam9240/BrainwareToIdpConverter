# Brainware to IDP Converter

Command-line tool that converts Brainware SDP project files into IDP JSON configuration files.

## Overview

This tool enables migration of existing Brainware projects to the IDP (Intelligent Document Processing) platform by:
- Flattening Brainware's multi-level class hierarchy to IDP's 2-level format
- Resolving field inheritance from parent classes
- Generating valid IDP JSON configuration with deterministic IDs

## Usage

```bash
BrainwareToIdpConverter.exe <input.sdp> <output.json> [--verbose]
```

### Arguments

- `<input.sdp>` - Path to Brainware .sdp project file
- `<output.json>` - Path to output IDP JSON config file
- `--verbose` - (Optional) Enable detailed logging

### Exit Codes

- `0` - Success
- `1` - File not found
- `2` - Conversion error
- `3` - Invalid arguments

## What It Does

1. Loads Brainware SDP project file via COM interop
2. Flattens class hierarchy to 2 levels (IDP requirement)
3. Resolves field inheritance from parent classes
4. Generates IDP-compatible JSON configuration with:
   - Document class definitions
   - Field definitions per class
   - Deterministic IDs (same input = same output)
   - Sensible defaults for thresholds and settings

## Class Hierarchy Flattening

The tool transforms Brainware's multi-level hierarchy to IDP's 2-level format:

- **Root classes (level 0):** Preserved as-is
- **Level 1 classes:** Preserved as-is
- **Level 2+ classes:** Flattened to "Parent_Child_GrandChild" format

### Example

**Brainware Hierarchy:**
```
Invoice
├── Supplier_Invoice
│   └── PO_Invoice
│       └── Emergency_PO_Invoice
```

**IDP Output:**
```
Invoice
├── Supplier_Invoice
├── Supplier_Invoice_PO_Invoice
└── Supplier_Invoice_PO_Invoice_Emergency_PO_Invoice
```

## Field Inheritance

Each class receives all fields from its ancestors:

- `Invoice` fields: [Number, Date, Total]
- `Supplier_Invoice` inherits: [Number, Date, Total, SupplierName]
- `Supplier_Invoice_PO_Invoice` inherits: [Number, Date, Total, SupplierName, PONumber]

Child field definitions override parent definitions with the same name.

## Examples

### Basic Conversion

```bash
BrainwareToIdpConverter.exe C:\Projects\Invoice.sdp C:\Output\invoice-config.json
```

Output:
```
[INFO] Input:  C:\Projects\Invoice.sdp
[INFO] Output: C:\Output\invoice-config.json
[INFO] Loading SDP project...
[INFO] Converting to IDP configuration...
[INFO] Writing output file...
[SUCCESS] Conversion completed successfully!
[INFO] Classes: 15
[INFO] Fields:  87
[INFO] Output:  C:\Output\invoice-config.json
```

### Verbose Mode

```bash
BrainwareToIdpConverter.exe sample.sdp output.json --verbose
```

Output includes:
```
[VERBOSE] Loading SDP file: sample.sdp
[VERBOSE] Found 10 total classes in SDP
[VERBOSE] Class Invoice has 3 fields
[VERBOSE] Added root class: Invoice
[VERBOSE] Added level 1 class: Supplier_Invoice
[VERBOSE] Added flattened class: Supplier_Invoice_PO_Invoice
...
```

## Requirements

- **Operating System:** Windows
- **.NET Framework:** 4.8 (required for COM interop support)
- **Dependencies:**
  - Brainware SDK (SCBCdrPROJLib) must be installed
  - System.Text.Json (built-in)
- **Input:** Valid Brainware .sdp project file

## Limitations

- **Scripts not converted:** WinWrap Basic scripts are not converted in Phase A (planned for Phase B)
- **Fixed defaults:** Uses default thresholds and settings (not configurable yet)
- **No learnset import:** Training documents not imported (future enhancement)
- **Windows-only:** COM dependency requires Windows OS

## Architecture

### Components

```
Program.cs                  # CLI entry point
├── Models/
│   ├── IdpConfigModels.cs     # IDP JSON schema
│   └── BrainwareClassNode.cs  # Hierarchy tree node
├── Converters/
│   ├── ClassHierarchyConverter.cs  # Flatten tree
│   ├── FieldConverter.cs           # Resolve inheritance
│   └── IdpConfigBuilder.cs         # Orchestrate pipeline
└── Utilities/
    ├── DeterministicIdGenerator.cs # UUID generation
    ├── SdpProjectWrapper.cs        # SDP file access
    └── Logger.cs                   # Console logging
```

### Conversion Pipeline

```
Load SDP → Build Tree → Flatten Hierarchy → Resolve Fields → Generate JSON
```

## Development

### Building from Source

```bash
cd C:\Hackathon\BrainwareToIdpConverter
dotnet build
```

### Running Tests

```bash
# Test with sample SDP file
dotnet run -- C:\Samples\Invoice.sdp test-output.json --verbose

# Verify JSON is valid
# Open test-output.json in JSON validator or IDP platform
```

### Adding Phase B (Script Conversion)

To add WinWrap Basic script conversion:

1. Create `Converters\ScriptConverter.cs` implementing `IConverter`
2. Add to `IdpConfigBuilder.cs` constructor:
   ```csharp
   converters.Add(new ScriptConverter());
   ```
3. Implement script parsing and mapping logic

## Future Enhancements

- **Phase B:** WinWrap Basic script conversion to IDP validation scripts
- **AI-assisted conversion:** Use Claude API for complex script translation
- **Learnset import:** Import training documents from Brainware
- **Configuration file:** Support custom field type mappings
- **Batch processing:** Convert multiple SDP files at once

## Troubleshooting

### "SDP file not found"
- Verify the input path is correct
- Ensure you have read permissions on the file

### "Failed to load SDP file"
- Ensure Brainware SDK is installed and registered
- Check that the .sdp file is not corrupted
- Try opening the file in Brainware Distiller to verify

### "Conversion failed"
- Run with `--verbose` flag for detailed error messages
- Check that the SDP file contains valid class hierarchy
- Ensure sufficient disk space for output file

### COM Interop Issues
- Verify SCBCdrPROJLib is registered: `regsvr32 <path-to-dll>`
- Run as Administrator if permission issues occur
- Check Windows Event Viewer for COM errors

## License

Internal tool for Hyland/Tungsten use.

## Support

For issues or questions, contact the development team or file an issue in the project repository.
