# Deployment Instructions

## Prerequisites

1. Windows OS
2. .NET Framework 4.8
3. Brainware SDK installed and registered (SCBCdrPROJLib)

## Installation

1. Extract `BrainwareToIdpConverter-v1.0.zip` to desired location (e.g., `C:\Tools\BrainwareToIdpConverter`)
2. Verify prerequisites are met:
   - Verify .NET Framework 4.8 is installed (check via Control Panel > Programs > Turn Windows features on or off > .NET Framework 4.8)
   - Verify Brainware SDK is registered
3. Run test conversion to verify setup

## Usage

```bash
BrainwareToIdpConverter.exe <input.sdp> <output.json> [--verbose]
```

### Arguments

- `<input.sdp>` - Path to Brainware SDP project file
- `<output.json>` - Path to output IDP JSON config file
- `--verbose` or `-v` - Enable detailed logging (optional)

### Examples

```bash
# Basic conversion
BrainwareToIdpConverter.exe C:\Projects\Invoice.sdp C:\Output\invoice-config.json

# Verbose mode for troubleshooting
BrainwareToIdpConverter.exe sample.sdp output.json --verbose
```

## Exit Codes

- `0` - Success
- `1` - File not found
- `2` - Conversion error
- `3` - Invalid arguments

## Verification

After installation, test the tool:

```bash
# Display usage (should show help message)
BrainwareToIdpConverter.exe

# Test with a sample SDP file
BrainwareToIdpConverter.exe path\to\test.sdp test-output.json --verbose
```

Expected output:
```
[INFO] Input:  path\to\test.sdp
[INFO] Output: test-output.json
[INFO] Loading SDP project...
[INFO] Converting to IDP configuration...
[INFO] Writing output file...
[SUCCESS] Conversion completed successfully!
```

## Troubleshooting

### "The application requires .NET Runtime"
- Install .NET Framework 4.8 Runtime from: https://dotnet.microsoft.com/download/dotnet-framework/net48
- .NET Framework 4.8 is required for full COM interop support with the Brainware SDK

### "SDP file not found"
- Verify the input path is correct
- Ensure you have read permissions on the file
- Use absolute paths to avoid ambiguity

### "Failed to load SDP file" or COM Errors
- Ensure Brainware SDK is installed and registered
- Verify SCBCdrPROJLib is registered: `regsvr32 <path-to-dll>`
- Run as Administrator if permission issues occur
- Check Windows Event Viewer for COM errors

### "Conversion failed"
- Run with `--verbose` flag for detailed error messages
- Check that the SDP file contains valid class hierarchy
- Ensure sufficient disk space for output file
- Verify the SDP file isn't corrupted (try opening in Brainware Distiller)

## Technical Details

- **Framework**: .NET Framework 4.8
- **Platform**: Windows x64
- **Dependencies**: Brainware SDK (SCBCdrPROJLib), System.Text.Json
- **Deployment Type**: Framework-dependent (requires .NET Runtime)

## Support

For detailed usage instructions, examples, and architecture information, see **README.md**.

For issues or questions, contact the development team or file an issue in the project repository.
