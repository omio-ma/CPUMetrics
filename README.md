# CPUMetrics

A lightweight command-line tool for monitoring CPU and memory usage on Windows systems.

## Features

- Real-time CPU usage percentage
- Memory usage statistics (used, available, total)
- Clean, formatted output
- Self-contained executable (no .NET runtime required)

## Installation

### Quick Install (Recommended)

1. Open PowerShell as Administrator
2. Navigate to the CPUMetrics directory
3. Run the installer:
   ```powershell
   .\install.ps1
   ```
4. Open a new PowerShell window and run:
   ```powershell
   CPUMetrics
   ```

### Manual Installation

1. Copy the contents of the `publish` folder to your preferred location
2. Add that location to your system PATH environment variable

## Usage

Simply run the command from any PowerShell or Command Prompt:

```powershell
CPUMetrics
```

**Sample Output:**
```
=== System Resource Usage ===
CPU Usage: 3.72%
Memory Used: 17.36 GB / 31.92 GB
Memory Usage: 54.39%
Available Memory: 14.56 GB
```

## Uninstallation

### If installed via install.ps1:

Run as Administrator:
```powershell
C:\Program Files\CPUMetrics\uninstall.ps1
```

### Manual uninstallation:

1. Remove the installation directory
2. Remove the directory from your system PATH

## System Requirements

- Windows OS (Windows 10/11, Windows Server 2016+)
- Administrator privileges for installation

## Building from Source

### Prerequisites

- .NET 10.0 SDK or later

### Build Steps

1. Clone or download the repository
2. Run the publish command:
   ```powershell
   dotnet publish CPUMetrics/CPUMetrics.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
   ```
3. The compiled executable will be in the `publish` folder

## License

This project is provided as-is for monitoring system resources.

## Troubleshooting

**"CPUMetrics is not recognized as a command"**
- Make sure you opened a NEW terminal window after installation
- Verify the installation directory is in your PATH: `$env:Path -split ';'`

**"Access Denied" error**
- Ensure you run the installer as Administrator
- Check that you have permissions to modify system PATH

**CPU usage shows -1 or errors**
- Ensure you're running on Windows (Performance Counters are Windows-specific)
- Try running as Administrator
