# Fast DLL Patcher - Optimized version
# Patches known offsets directly

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Fast DLL Patcher (Direct Offset)" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$dllPath = "$GamePath\GameAssembly.dll"
$backupPath = "$GamePath\GameAssembly.dll.backup"

# Known offsets from previous scan
$offsets = @(0x8FD249, 0x8FDE49, 0x8FFF03, 0x9047E9, 0x14232E9, 0x14255A9, 0x22E7559, 0x22EA7BC, 0x8FC068, 0x902F64)

Write-Host "[1/3] Loading DLL..." -ForegroundColor Yellow
$bytes = [System.IO.File]::ReadAllBytes($dllPath)
Write-Host "[OK] Loaded" -ForegroundColor Green

if (-not (Test-Path $backupPath)) {
    Write-Host "[2/3] Creating backup..." -ForegroundColor Yellow
    Copy-Item $dllPath -Destination $backupPath
    Write-Host "[OK] Backup created" -ForegroundColor Green
} else {
    Write-Host "[2/3] Backup exists" -ForegroundColor Green
}

Write-Host "[3/3] Patching..." -ForegroundColor Yellow

$patchedCount = 0
foreach ($offset in $offsets) {
    if ($bytes[$offset] -eq 4) {
        $bytes[$offset] = 5
        $patchedCount++
        Write-Host "[OK] 0x$($offset.ToString('X')): 04 → 05" -ForegroundColor Green
    } else {
        Write-Host "[SKIP] 0x$($offset.ToString('X')): already patched or wrong value" -ForegroundColor Yellow
    }
}

Write-Host "" -ForegroundColor White
Write-Host "Saving..." -ForegroundColor Yellow
[System.IO.File]::WriteAllBytes($dllPath, $bytes)

Write-Host "" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "SUCCESS!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "" -ForegroundColor White
Write-Host "Patched $patchedCount locations" -ForegroundColor White
Write-Host "" -ForegroundColor White
Write-Host "Now start the game and test!" -ForegroundColor Cyan
Write-Host "" -ForegroundColor White
Write-Host "To restore:" -ForegroundColor Yellow
Write-Host "Copy-Item '$backupPath' -Destination '$dllPath' -Force" -ForegroundColor Gray
