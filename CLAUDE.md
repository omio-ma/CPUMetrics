# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

CPUMetrics is a .NET 10.0 Windows console application that monitors and reports CPU and memory usage. It uses Windows Performance Counters to gather real-time system metrics and is designed to be used as a PowerShell command-line tool.

## Development Commands

**Run during development:**
```bash
dotnet run --project CPUMetrics/CPUMetrics.csproj
```

**Build for development:**
```bash
dotnet build CPUMetrics.sln
```

**Restore dependencies:**
```bash
dotnet restore CPUMetrics.sln
```

## Building for Distribution

**Use the build script (recommended):**
```powershell
.\build.ps1
```

**Manual publish command:**
```powershell
dotnet publish CPUMetrics/CPUMetrics.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

This creates a self-contained single-file executable in the `publish` folder that doesn't require .NET runtime to be installed on the target machine.

## Installation

**End-user installation:**
```powershell
.\install.ps1  # Run as Administrator
```

This installs CPUMetrics to `C:\Program Files\CPUMetrics` and adds it to system PATH.

**Uninstallation:**
```powershell
C:\Program Files\CPUMetrics\uninstall.ps1  # Run as Administrator
```

## Project Structure

- **CPUMetrics.sln** - Visual Studio solution file
- **CPUMetrics/CPUMetrics.csproj** - Main project file (console app targeting net10.0)
- **CPUMetrics/Program.cs** - Application entry point with CPU/memory monitoring logic
- **build.ps1** - Automated build script for creating distributable package
- **install.ps1** - Installation script for end users
- **publish/** - Output directory for built executable (created by build.ps1)
- **README.md** - User-facing documentation
- **INSTALL.txt** - Installation instructions for distribution

## Key Dependencies

- **System.Diagnostics.PerformanceCounter** (v9.0.0) - For accessing Windows Performance Counters

## Platform Notes

- This application is Windows-specific due to its use of Performance Counters
- The Dockerfile configuration exists but the app won't function on Linux
- Target platform: win-x64
