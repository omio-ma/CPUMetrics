#Requires -RunAsAdministrator

<#
.SYNOPSIS
    Installs CPUMetrics command-line tool
.DESCRIPTION
    Installs CPUMetrics to C:\Program Files\CPUMetrics and adds it to system PATH
#>

param(
    [string]$InstallPath = "$env:ProgramFiles\CPUMetrics"
)

$ErrorActionPreference = "Stop"

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "  CPUMetrics Installer" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""

# Check if build is needed
Write-Host "[1/6] Checking prerequisites..." -ForegroundColor Yellow
$publishPath = Join-Path $PSScriptRoot "publish"
$exePath = Join-Path $publishPath "CPUMetrics.exe"
$buildScriptPath = Join-Path $PSScriptRoot "build.ps1"

if (-not (Test-Path $publishPath) -or -not (Test-Path $exePath)) {
    Write-Host "      Build artifacts not found, running build script..." -ForegroundColor Gray

    if (-not (Test-Path $buildScriptPath)) {
        Write-Host "ERROR: Build script not found at $buildScriptPath" -ForegroundColor Red
        exit 1
    }

    Write-Host ""
    & $buildScriptPath -Clean

    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Host "ERROR: Build failed. Please fix build errors and try again." -ForegroundColor Red
        exit 1
    }

    Write-Host ""
    Write-Host "[1/6] Build completed successfully" -ForegroundColor Green
    Write-Host ""
}

if (-not (Test-Path $exePath)) {
    Write-Host "ERROR: CPUMetrics.exe not found in publish folder even after build" -ForegroundColor Red
    exit 1
}

Write-Host "      Prerequisites OK" -ForegroundColor Green
Write-Host ""

# Create installation directory
Write-Host "[2/6] Creating installation directory..." -ForegroundColor Yellow
if (Test-Path $InstallPath) {
    Write-Host "      Directory already exists, cleaning up..." -ForegroundColor Gray
    Remove-Item -Path $InstallPath -Recurse -Force
}

New-Item -ItemType Directory -Path $InstallPath -Force | Out-Null
Write-Host "      Created: $InstallPath" -ForegroundColor Green
Write-Host ""

# Copy files
Write-Host "[3/6] Copying application files..." -ForegroundColor Yellow
Copy-Item -Path "$publishPath\*" -Destination $InstallPath -Recurse -Force
Write-Host "      Files copied successfully" -ForegroundColor Green
Write-Host ""

# Add to PATH
Write-Host "[4/6] Adding to system PATH..." -ForegroundColor Yellow
$currentPath = [Environment]::GetEnvironmentVariable("Path", [EnvironmentVariableTarget]::Machine)

if ($currentPath -notlike "*$InstallPath*") {
    $newPath = $currentPath + ";$InstallPath"
    [Environment]::SetEnvironmentVariable("Path", $newPath, [EnvironmentVariableTarget]::Machine)
    Write-Host "      Added to system PATH" -ForegroundColor Green
} else {
    Write-Host "      Already in system PATH" -ForegroundColor Gray
}
Write-Host ""

# Create uninstaller
Write-Host "[5/6] Creating uninstaller..." -ForegroundColor Yellow
$uninstallScript = @"
#Requires -RunAsAdministrator

`$ErrorActionPreference = "Stop"

Write-Host "Uninstalling CPUMetrics..." -ForegroundColor Yellow

# Remove from PATH
`$installPath = "$InstallPath"
`$currentPath = [Environment]::GetEnvironmentVariable("Path", [EnvironmentVariableTarget]::Machine)

if (`$currentPath -like "*`$installPath*") {
    `$newPath = `$currentPath -replace [regex]::Escape(";`$installPath"), ""
    `$newPath = `$newPath -replace [regex]::Escape("`$installPath;"), ""
    [Environment]::SetEnvironmentVariable("Path", `$newPath, [EnvironmentVariableTarget]::Machine)
    Write-Host "Removed from system PATH" -ForegroundColor Green
}

# Remove installation directory
if (Test-Path `$installPath) {
    Remove-Item -Path `$installPath -Recurse -Force
    Write-Host "Removed installation directory" -ForegroundColor Green
}

Write-Host ""
Write-Host "CPUMetrics has been uninstalled successfully!" -ForegroundColor Green
Write-Host "You may need to restart your terminal for PATH changes to take effect." -ForegroundColor Cyan
"@

Set-Content -Path (Join-Path $InstallPath "uninstall.ps1") -Value $uninstallScript
Write-Host "      Uninstaller created" -ForegroundColor Green
Write-Host ""

# Run tests to verify installation
Write-Host "[6/6] Verifying installation..." -ForegroundColor Yellow
try {
    $testOutput = & $exePath 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "      Installation verified successfully" -ForegroundColor Green
    } else {
        Write-Host "      Warning: Test run returned exit code $LASTEXITCODE" -ForegroundColor Yellow
    }
} catch {
    Write-Host "      Warning: Could not verify installation: $($_.Exception.Message)" -ForegroundColor Yellow
}
Write-Host ""

# Success message
Write-Host "==================================" -ForegroundColor Green
Write-Host "  Installation Complete!" -ForegroundColor Green
Write-Host "==================================" -ForegroundColor Green
Write-Host ""
Write-Host "CPUMetrics has been installed to:" -ForegroundColor White
Write-Host "  $InstallPath" -ForegroundColor Cyan
Write-Host ""
Write-Host "To use CPUMetrics:" -ForegroundColor White
Write-Host "  1. Open a NEW PowerShell/Command Prompt window" -ForegroundColor Gray
Write-Host "  2. Run: CPUMetrics" -ForegroundColor Cyan
Write-Host ""
Write-Host "To uninstall, run (as Administrator):" -ForegroundColor White
Write-Host "  $InstallPath\uninstall.ps1" -ForegroundColor Cyan
Write-Host ""
