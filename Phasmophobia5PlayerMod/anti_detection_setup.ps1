# BepInEx Anti-Detection Setup Script
# This script renames BepInEx files to evade game detection

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia"
)

Write-Host "BepInEx Anti-Detection Setup" -ForegroundColor Cyan
Write-Host "=============================" -ForegroundColor Cyan
Write-Host ""

# Check if game is running
$gameProcess = Get-Process -Name "Phasmophobia" -ErrorAction SilentlyContinue
if ($gameProcess) {
    Write-Host "ERROR: Game is running. Please close it first." -ForegroundColor Red
    exit 1
}

# Backup original files
$backupDir = "$GamePath\BepInEx_backup_$(Get-Date -Format 'yyyyMMdd_HHmmss')"
if (Test-Path "$GamePath\BepInEx") {
    Write-Host "Creating backup..." -ForegroundColor Yellow
    Copy-Item "$GamePath\BepInEx" -Destination $backupDir -Recurse
    Write-Host "Backup created: $backupDir" -ForegroundColor Green
}

# Strategy 1: Try renaming the folder
Write-Host ""
Write-Host "Trying Strategy 1: Rename BepInEx folder..." -ForegroundColor Yellow

if (Test-Path "$GamePath\BepInEx") {
    Rename-Item "$GamePath\BepInEx" -NewName "FrameworkCore" -ErrorAction SilentlyContinue
    Write-Host "Renamed: BepInEx -> FrameworkCore" -ForegroundColor Green
}

# Update doorstop config to point to new path
if (Test-Path "$GamePath\doorstop_config.ini") {
    $config = Get-Content "$GamePath\doorstop_config.ini"
    $config = $config -replace "BepInEx", "FrameworkCore"
    Set-Content "$GamePath\doorstop_config.ini" -Value $config
    Write-Host "Updated doorstop_config.ini" -ForegroundColor Green
}

Write-Host ""
Write-Host "Setup complete!" -ForegroundColor Green
Write-Host ""
Write-Host "If game still crashes, try Strategy 2 (manual injection)" -ForegroundColor Yellow
Write-Host ""
