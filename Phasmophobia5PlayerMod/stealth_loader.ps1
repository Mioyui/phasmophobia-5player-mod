# BepInEx Stealth Loader
# Bypasses game detection by delayed injection

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia"
)

Write-Host "BepInEx Stealth Loader - Starting..." -ForegroundColor Cyan

# Step 1: Remove detection triggers from game directory
Write-Host "[1/4] Hiding BepInEx from game directory..." -ForegroundColor Yellow

# Move BepInEx out of game directory
$hiddenPath = "D:\steam\steamapps\common\Phasmophobia_BepInEx_Hidden"
if (Test-Path "$GamePath\BepInEx") {
    if (-not (Test-Path $hiddenPath)) {
        Move-Item "$GamePath\BepInEx" -Destination $hiddenPath
        Write-Host "Moved BepInEx to: $hiddenPath" -ForegroundColor Green
    }
}

# Rename/remove doorstop files
if (Test-Path "$GamePath\winhttp.dll") {
    Rename-Item "$GamePath\winhttp.dll" -NewName "winhttp.dll.disabled"
}
if (Test-Path "$GamePath\doorstop_config.ini") {
    Rename-Item "$GamePath\doorstop_config.ini" -NewName "doorstop_config.ini.disabled"
}

Write-Host "BepInEx hidden from detection" -ForegroundColor Green

# Step 2: Start game normally
Write-Host ""
Write-Host "[2/4] Starting game (will bypass detection)..." -ForegroundColor Yellow
Start-Process -FilePath "$GamePath\Phasmophobia.exe"

Write-Host "Game started. Waiting for initialization..." -ForegroundColor Green
Start-Sleep -Seconds 15

# Step 3: Inject BepInEx after game starts
Write-Host ""
Write-Host "[3/4] Injecting BepInEx into running process..." -ForegroundColor Yellow

# This requires a .NET DLL injector
# Download: https://github.com/kuiper90/Process_Injector

$injectorPath = "$PSScriptRoot\Process_Injector.exe"
if (Test-Path $injectorPath) {
    $bepinexDll = "$hiddenPath\core\BepInEx.Unity.IL2CPP.dll"
    & $injectorPath -p "Phasmophobia" -i $bepinexDll
    Write-Host "BepInEx injected!" -ForegroundColor Green
} else {
    Write-Host "ERROR: Injector not found!" -ForegroundColor Red
    Write-Host "Download from: https://github.com/kuiper90/Process_Injector" -ForegroundColor Yellow
    Write-Host "Place Process_Injector.exe in: $PSScriptRoot" -ForegroundColor Yellow
}

# Step 4: Inject our mod
Write-Host ""
Write-Host "[4/4] Injecting 5-Player Mod..." -ForegroundColor Yellow
$modDll = "D:\web\Phasmophobia\Phasmophobia5PlayerMod\bin\Release\net6.0\Phasmophobia5PlayerMod.dll"
if (Test-Path $injectorPath -and (Test-Path $modDll)) {
    Start-Sleep -Seconds 3
    & $injectorPath -p "Phasmophobia" -i $modDll
    Write-Host "Mod injected successfully!" -ForegroundColor Green
} else {
    Write-Host "Mod DLL not found or injector missing" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "================================" -ForegroundColor Cyan
Write-Host "Injection complete!" -ForegroundColor Green
Write-Host "================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "The game is now running with BepInEx hidden from detection." -ForegroundColor White
Write-Host "Check if you can create a 5-player room." -ForegroundColor White
Write-Host ""
