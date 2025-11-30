<#
.SYNOPSIS
    Builds CPUMetrics as a distributable package
.DESCRIPTION
    Publishes CPUMetrics as a self-contained Windows executable
#>

param(
    [switch]$Clean,
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "  CPUMetrics Build Script" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""

$projectPath = Join-Path $PSScriptRoot "CPUMetrics\CPUMetrics.csproj"
$publishPath = Join-Path $PSScriptRoot "publish"

# Clean if requested
if ($Clean -and (Test-Path $publishPath)) {
    Write-Host "Cleaning previous build..." -ForegroundColor Yellow
    Remove-Item -Path $publishPath -Recurse -Force
    Write-Host "  Cleaned" -ForegroundColor Green
    Write-Host ""
}

# Build
Write-Host "Building CPUMetrics..." -ForegroundColor Yellow
Write-Host "  Configuration: $Configuration" -ForegroundColor Gray
Write-Host "  Target: win-x64 (self-contained)" -ForegroundColor Gray
Write-Host ""

try {
    dotnet publish $projectPath `
        -c $Configuration `
        -r win-x64 `
        --self-contained true `
        -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:DebugType=None `
        -p:DebugSymbols=false `
        -o $publishPath

    if ($LASTEXITCODE -ne 0) {
        throw "Build failed with exit code $LASTEXITCODE"
    }
}
catch {
    Write-Host ""
    Write-Host "BUILD FAILED!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "==================================" -ForegroundColor Green
Write-Host "  Build Successful!" -ForegroundColor Green
Write-Host "==================================" -ForegroundColor Green
Write-Host ""
Write-Host "Published to: $publishPath" -ForegroundColor Cyan
Write-Host ""

# Show file size
$exePath = Join-Path $publishPath "CPUMetrics.exe"
if (Test-Path $exePath) {
    $fileSize = (Get-Item $exePath).Length / 1MB
    Write-Host "Executable size: $([math]::Round($fileSize, 2)) MB" -ForegroundColor White
    Write-Host ""
}

Write-Host "Next steps:" -ForegroundColor White
Write-Host "  1. Run install.ps1 as Administrator to install" -ForegroundColor Gray
Write-Host "  2. Or distribute the 'publish' folder to users" -ForegroundColor Gray
Write-Host ""
