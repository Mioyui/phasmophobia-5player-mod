# Remove MaxPlayers Validation Patch
# This patch removes the 3 validation checks
# Allowing non-patched players to join 5-player rooms

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Remove Validation Patch" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "This patch removes client-side MaxPlayers validation" -ForegroundColor Yellow
Write-Host "Allowing non-patched players to join 5-player rooms" -ForegroundColor Yellow
Write-Host "" -ForegroundColor White

$dllPath = "$GamePath\GameAssembly.dll"
$backupPath = "$GamePath\GameAssembly.dll.backup"

# Validation offsets (decimal)
$validationOffsets = @(69472650, 69472667, 69444217)

# Convert to hex for display
$validationOffsetsHex = $validationOffsets | ForEach-Object { "0x$($_.ToString('X'))" }

Write-Host "[INFO] Will patch validation checks at:" -ForegroundColor Cyan
foreach ($hex in $validationOffsetsHex) {
    Write-Host "  - $hex" -ForegroundColor White
}
Write-Host "" -ForegroundColor White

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

Write-Host "[3/3] Analyzing and patching validation checks..." -ForegroundColor Yellow
Write-Host "" -ForegroundColor White

$patchedCount = 0

foreach ($offset in $validationOffsets) {
    # Read the instruction at this offset
    $context = $bytes[($offset-3)..($offset+10)] | ForEach-Object { $_.ToString('X2') }
    Write-Host "[*] Offset 0x$($offset.ToString('X'))" -ForegroundColor Cyan
    Write-Host "    Context: $($context -join ' ')" -ForegroundColor Gray

    # Check what instruction this is
    $opcode = $bytes[$offset]

    if ($opcode -eq 0x80) {
        # cmp byte ptr [reg+12h], 04
        # Change 04 to 05
        if ($bytes[$offset + 3] -eq 0x04) {
            Write-Host "    Type: cmp byte ptr [reg+12h], 4" -ForegroundColor White
            Write-Host "    Action: Change 4 → 5" -ForegroundColor Yellow
            $bytes[$offset + 3] = 0x05
            $patchedCount++
            Write-Host "    [OK] Patched!" -ForegroundColor Green
        }
    }
    elseif ($opcode -eq 0x83) {
        # cmp reg, 04
        # Change 04 to 05
        if ($bytes[$offset + 2] -eq 0x04) {
            Write-Host "    Type: cmp reg, 4" -ForegroundColor White
            Write-Host "    Action: Change 4 → 5" -ForegroundColor Yellow
            $bytes[$offset + 2] = 0x05
            $patchedCount++
            Write-Host "    [OK] Patched!" -ForegroundColor Green
        }
    }
    elseif ($opcode -eq 0x3C) {
        # cmp al, 04
        # Change 04 to 05
        if ($bytes[$offset + 1] -eq 0x04) {
            Write-Host "    Type: cmp al, 4" -ForegroundColor White
            Write-Host "    Action: Change 4 → 5" -ForegroundColor Yellow
            $bytes[$offset + 1] = 0x05
            $patchedCount++
            Write-Host "    [OK] Patched!" -ForegroundColor Green
        }
    }
    else {
        Write-Host "    [SKIP] Unknown instruction type (0x$($opcode.ToString('X2')))" -ForegroundColor Yellow
    }

    Write-Host "" -ForegroundColor White
}

if ($patchedCount -gt 0) {
    Write-Host "Saving patched DLL..." -ForegroundColor Yellow
    [System.IO.File]::WriteAllBytes($dllPath, $bytes)

    Write-Host "" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "SUCCESS!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "" -ForegroundColor White
    Write-Host "Patched $patchedCount validation check(s)" -ForegroundColor White
    Write-Host "" -ForegroundColor White
    Write-Host "What this means:" -ForegroundColor Cyan
    Write-Host "✅ Host: Must use this patch + MaxPlayers patch" -ForegroundColor White
    Write-Host "✅ Players: Only need this validation removal patch" -ForegroundColor White
    Write-Host "   (Or maybe no patch at all - test it!)" -ForegroundColor Gray
    Write-Host "" -ForegroundColor White
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Test if players can join without any patch" -ForegroundColor White
    Write-Host "2. If not, give them this validation removal patch" -ForegroundColor White
}
else {
    Write-Host "[WARNING] No validations were patched!" -ForegroundColor Yellow
    Write-Host "The instructions might not be what we expected." -ForegroundColor Yellow
}
