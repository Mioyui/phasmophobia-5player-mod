# Quick Build Script for Phasmophobia 5 Player Mod
# Usage: Run in PowerShell: .\build.ps1

param(
    [string]$Configuration = "Release"
)

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "Phasmophobia 5 Player Mod - Build Script" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Check .NET SDK
Write-Host "[1/4] Checking .NET SDK..." -ForegroundColor Yellow
try {
    $sdks = dotnet --list-sdks 2>&1
    if ($sdks -match "not found|command not found") {
        throw ".NET SDK not installed"
    }
    Write-Host "OK - .NET SDK installed" -ForegroundColor Green
    Write-Host $sdks
} catch {
    Write-Host "ERROR: .NET SDK not found" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please install .NET 8.0 SDK from:" -ForegroundColor Yellow
    Write-Host "https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Cyan
    Write-Host ""
    exit 1
}

# Step 2: Restore packages
Write-Host ""
Write-Host "[2/4] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Restore failed" -ForegroundColor Red
    exit 1
}
Write-Host "OK - Packages restored" -ForegroundColor Green

# Step 3: Build project
Write-Host ""
Write-Host "[3/4] Building project ($Configuration)..." -ForegroundColor Yellow
dotnet build -c $Configuration --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "OK - Build successful" -ForegroundColor Green

# Step 4: Verify output
Write-Host ""
Write-Host "[4/4] Verifying output..." -ForegroundColor Yellow
$dllPath = "bin\$Configuration\net6.0\Phasmophobia5PlayerMod.dll"
if (-not (Test-Path $dllPath)) {
    Write-Host "ERROR: Output not found: $dllPath" -ForegroundColor Red
    exit 1
}

$fileSize = (Get-Item $dllPath).Length
Write-Host "OK - Output: $dllPath" -ForegroundColor Green
Write-Host "   Size: $fileSize bytes" -ForegroundColor White

# Check installation location
$targetPath = "D:\steam\steamapps\common\Phasmophobia\BepInEx\plugins\Phasmophobia5PlayerMod.dll"
if (Test-Path $targetPath) {
    Write-Host "OK - Auto-copied to game directory" -ForegroundColor Green
    Write-Host "   Location: $targetPath" -ForegroundColor White
} else {
    Write-Host "WARNING - Auto-copy may have failed" -ForegroundColor Yellow
    Write-Host "Please manually copy:" -ForegroundColor Yellow
    Write-Host "  From: $dllPath" -ForegroundColor White
    Write-Host "  To: $targetPath" -ForegroundColor White
}

Write-Host ""
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "Build Complete!" -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Launch Phasmophobia" -ForegroundColor White
Write-Host "2. Check BepInEx console window to confirm mod is loaded" -ForegroundColor White
Write-Host "3. View log: D:\steam\steamapps\common\Phasmophobia\BepInEx\LogOutput.log" -ForegroundColor White
Write-Host ""
