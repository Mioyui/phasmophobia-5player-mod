# Phasmophobia 5-Player Mod Installation Script
# Run this script in PowerShell with administrator privileges

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia",
    [string]$ToolsPath = "D:\web\Phasmophobia\tools"
)

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "Phasmophobia 5-Player Mod Installer" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Check .NET 6.0 Runtime
Write-Host "[1/6] Checking .NET 6.0 Runtime..." -ForegroundColor Yellow
try {
    $dotnetVersion = & dotnet --list-runtimes 2>&1 | Select-String "Microsoft.NETCore.App 6"
    if (-not $dotnetVersion) {
        Write-Host "ERROR: .NET 6.0 Runtime not found" -ForegroundColor Red
        Write-Host "Please download and install from:" -ForegroundColor Red
        Write-Host "https://dotnet.microsoft.com/download/dotnet/6.0" -ForegroundColor Cyan
        Write-Host "Select 'Desktop Runtime' Windows x64 version" -ForegroundColor Cyan
        exit 1
    }
    Write-Host "OK - .NET 6.0 is installed" -ForegroundColor Green
} catch {
    Write-Host "ERROR: Cannot execute dotnet command" -ForegroundColor Red
    Write-Host "Please install .NET 6.0 Desktop Runtime first" -ForegroundColor Red
    exit 1
}

# Step 2: Check game directory
Write-Host ""
Write-Host "[2/6] Checking game directory..." -ForegroundColor Yellow
if (-not (Test-Path $GamePath)) {
    Write-Host "ERROR: Game directory not found: $GamePath" -ForegroundColor Red
    exit 1
}
if (-not (Test-Path "$GamePath\GameAssembly.dll")) {
    Write-Host "ERROR: GameAssembly.dll not found in game directory" -ForegroundColor Red
    exit 1
}
Write-Host "OK - Game directory is valid" -ForegroundColor Green

# Step 3: Backup game files
Write-Host ""
Write-Host "[3/6] Backing up game files..." -ForegroundColor Yellow
$backupDir = "$GamePath\backup_" + (Get-Date -Format "yyyyMMdd_HHmmss")
New-Item -ItemType Directory -Path $backupDir -Force | Out-Null
Copy-Item "$GamePath\GameAssembly.dll" -Destination $backupDir
Copy-Item "$GamePath\Phasmophobia.exe" -Destination $backupDir
Write-Host "OK - Backup saved to: $backupDir" -ForegroundColor Green

# Step 4: Install BepInEx
Write-Host ""
Write-Host "[4/6] Installing BepInEx IL2CPP..." -ForegroundColor Yellow
$bepInExZip = "$ToolsPath\BepInEx.zip"

if (-not (Test-Path $bepInExZip)) {
    Write-Host "ERROR: BepInEx.zip not found at: $bepInExZip" -ForegroundColor Red
    exit 1
}

try {
    Write-Host "Extracting BepInEx to game directory..." -ForegroundColor Cyan
    Start-Sleep -Seconds 2
    Expand-Archive -Path $bepInExZip -DestinationPath $GamePath -Force
    Write-Host "OK - BepInEx installed successfully" -ForegroundColor Green
} catch {
    Write-Host "ERROR: Failed to extract BepInEx: $_" -ForegroundColor Red
    Write-Host "Please manually extract $bepInExZip to game directory" -ForegroundColor Yellow
    exit 1
}

# Step 5: Run Il2CppDumper
Write-Host ""
Write-Host "[5/6] Extracting game assemblies..." -ForegroundColor Yellow
$dumpOutput = "$ToolsPath\dump_output"
New-Item -ItemType Directory -Path $dumpOutput -Force | Out-Null

$dumperExe = "$ToolsPath\Il2CppDumper\Il2CppDumper.exe"
$gameAssembly = "$GamePath\GameAssembly.dll"
$metadata = "$GamePath\Phasmophobia_Data\il2cpp_data\Metadata\global-metadata.dat"

if (-not (Test-Path $dumperExe)) {
    Write-Host "ERROR: Il2CppDumper.exe not found" -ForegroundColor Red
    exit 1
}

Write-Host "Running Il2CppDumper (this may take several minutes)..." -ForegroundColor Cyan
try {
    & $dumperExe $gameAssembly $metadata $dumpOutput | Out-Host

    if (Test-Path "$dumpOutput\dump.cs") {
        Write-Host "OK - Assembly extraction successful" -ForegroundColor Green
    } else {
        Write-Host "WARNING: Assembly extraction may have failed" -ForegroundColor Yellow
        Write-Host "Check the output above for errors" -ForegroundColor Yellow
    }
} catch {
    Write-Host "ERROR: Il2CppDumper failed: $_" -ForegroundColor Red
}

# Step 6: Installation complete
Write-Host ""
Write-Host "[6/6] Installation complete" -ForegroundColor Yellow
Write-Host ""
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "Installation Successful!" -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Launch Phasmophobia to initialize BepInEx" -ForegroundColor White
Write-Host "2. Check the log: $GamePath\BepInEx\LogOutput.log" -ForegroundColor White
Write-Host "3. Wait for mod plugin development to complete" -ForegroundColor White
Write-Host "4. Mod will be placed in: $GamePath\BepInEx\plugins\" -ForegroundColor White
Write-Host ""
Write-Host "Extracted assembly files:" -ForegroundColor Yellow
Write-Host "  - DummyDll: $dumpOutput\DummyDll\" -ForegroundColor White
Write-Host "  - Pseudocode: $dumpOutput\dump.cs" -ForegroundColor White
Write-Host ""
Write-Host "Backup location: $backupDir" -ForegroundColor Yellow
Write-Host ""
Write-Host "To rollback changes, delete these from game directory:" -ForegroundColor Yellow
Write-Host "  - BepInEx folder" -ForegroundColor White
Write-Host "  - doorstop_config.ini" -ForegroundColor White
Write-Host "  - winhttp.dll" -ForegroundColor White
Write-Host ""
