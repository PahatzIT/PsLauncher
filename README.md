# PsLauncher

**Silent PowerShell Script Launcher (No CLI)**

PsLauncher is a lightweight Windows application designed to execute PowerShell scripts silently without displaying a console window.

It acts as a wrapper around `powershell.exe` and forwards the script's exit code directly to the calling process. This makes it suitable for automation environments such as Windows Task Scheduler, RMM platforms and deployment systems.

## Features

- Silent PowerShell script execution
- No visible console window or CLI
- Pass-through of PowerShell exit codes
- Support for command-line arguments
- Waits for script execution to complete
- No PowerShell profile loading
- Execution policy bypass
- Self-contained single-file executable
- No separate .NET Runtime installation required

## Requirements

- Windows 10 / Windows 11
- .NET 8 SDK (for building only)

The published executable is self-contained and does not require a separately installed .NET Runtime.

## Usage

```powershell
PsLauncher.exe "C:\Scripts\Install.ps1"
```

### Passing arguments

Arguments can be passed to the PowerShell script:

```powershell
PsLauncher.exe "C:\Scripts\Install.ps1" -Mode Install -Silent
```

PsLauncher forwards the arguments to the PowerShell script.

## Exit Codes

PsLauncher returns the exit code provided by the executed PowerShell script.

Example PowerShell script:

```powershell
try {
    # Your automation

    exit 0
}
catch {
    exit 1
}
```

### Examples

| Exit Code | Description |
|---:|---|
| 0 | Success |
| 1 | General error |
| 2 | Script file not found (PsLauncher) |
| 3 | Failed to start PowerShell process |
| 4 | Internal PsLauncher error |
| 3010 | Success, reboot required |
| 1641 | Success, reboot initiated |

PowerShell exit codes are forwarded unchanged.

## Build

Clone the repository:

```powershell
git clone <repository-url>
cd PsLauncher
```

Run the build script:

```powershell
.\build.bat
```

The build script automatically:

1. Checks for the .NET SDK.
2. Cleans the previous Release build.
3. Publishes the application.
4. Generates a self-contained executable.

### Manual build

```powershell
dotnet publish PsLauncher.csproj -c Release -r win-x64 --self-contained true
```

### Output

```text
bin/
└── Release/
    └── net8.0-windows/
        └── win-x64/
            └── publish/
                └── PsLauncher.exe
```

## Project Configuration

| Property | Value |
|---|---|
| Application | PsLauncher |
| Framework | .NET 8 |
| Language | C# |
| Platform | Windows x64 |
| Output Type | WinExe |
| Deployment | Self-contained |
| Publishing | Single-file |
| Console | Hidden |
| Application Icon | PsLauncher.ico |

## Use Cases

PsLauncher can be used in:

- Windows Task Scheduler
- NinjaOne RMM automation
- Software deployment scripts
- PowerShell-based system configuration
- Windows maintenance tasks
- Automated installation and update workflows

## License

PsLauncher is proprietary software owned by PahatzIT.

All rights reserved. Unauthorized redistribution, modification,
or commercial distribution is prohibited.

See the [LICENSE](LICENSE) file for details.
