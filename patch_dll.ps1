# GameAssembly.dll Auto Patcher
# Automatically finds and patches MaxPlayers from 4 to 5

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia",
    [switch]$DryRun = $false
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Phasmophobia 5-Player DLL Patcher" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$dllPath = "$GamePath\GameAssembly.dll"
$backupPath = "$GamePath\GameAssembly.dll.backup"

# Check if DLL exists
if (-not (Test-Path $dllPath)) {
    Write-Host "[ERROR] GameAssembly.dll not found at: $dllPath" -ForegroundColor Red
    exit 1
}

Write-Host "[1/5] Loading GameAssembly.dll..." -ForegroundColor Yellow
$bytes = [System.IO.File]::ReadAllBytes($dllPath)
$fileSize = $bytes.Length
Write-Host "[OK] Loaded $($fileSize / 1MB) MB" -ForegroundColor Green

# Backup
if (-not (Test-Path $backupPath)) {
    Write-Host "[2/5] Creating backup..." -ForegroundColor Yellow
    Copy-Item $dllPath -Destination $backupPath
    Write-Host "[OK] Backup created: $backupPath" -ForegroundColor Green
} else {
    Write-Host "[2/5] Backup already exists" -ForegroundColor Green
}

Write-Host "[3/5] Searching for MaxPlayers assignment patterns..." -ForegroundColor Yellow

# Known CreateRoom location from Il2CppDumper
$createRoomOffset = 0x4239C00
$searchRadius = 10000  # Expand to 10KB search radius

# Patterns to search for (more comprehensive)
$patterns = @(
    @(0xC6, 0x41, 0x12, 0x04),  # mov byte ptr [rcx+12h], 4
    @(0xC6, 0x40, 0x12, 0x04),  # mov byte ptr [rax+12h], 4
    @(0xC6, 0x42, 0x12, 0x04),  # mov byte ptr [rdx+12h], 4
    @(0xC6, 0x43, 0x12, 0x04),  # mov byte ptr [rbx+12h], 4
    @(0xC6, 0x44, 0x24, 0x12, 0x04), # mov byte ptr [rsp+12h], 4
    @(0xC6, 0x45, 0x12, 0x04),  # mov byte ptr [rbp+12h], 4
    @(0xC6, 0x46, 0x12, 0x04),  # mov byte ptr [rsi+12h], 4
    @(0xC6, 0x47, 0x12, 0x04),  # mov byte ptr [rdi+12h], 4
    @(0x41, 0xC6, 0x40, 0x12, 0x04), # mov byte ptr [r8+12h], 4
    @(0x41, 0xC6, 0x41, 0x12, 0x04), # mov byte ptr [r9+12h], 4
    @(0xC6, 0x80, 0x12, 0x00, 0x00, 0x00, 0x04), # long form
    @(0xC6, 0x81, 0x12, 0x00, 0x00, 0x00, 0x04)  # long form
)

# Also search for just the offset pattern (less precise but broader)
$offsetPatterns = @(
    @(0x12, 0x04),  # offset 0x12, value 4
    @(0x00, 0x12, 0x04)  # padding, offset, value
)

$foundLocations = @()

# Search in the CreateRoom function area
$searchStart = [Math]::Max(0, $createRoomOffset - $searchRadius)
$searchEnd = [Math]::Min($bytes.Length, $createRoomOffset + $searchRadius)

Write-Host "[*] Searching from offset 0x$($searchStart.ToString('X')) to 0x$($searchEnd.ToString('X'))" -ForegroundColor Cyan

foreach ($pattern in $patterns) {
    for ($i = $searchStart; $i -lt ($searchEnd - $pattern.Length); $i++) {
        $match = $true
        for ($j = 0; $j -lt $pattern.Length; $j++) {
            if ($bytes[$i + $j] -ne $pattern[$j]) {
                $match = $false
                break
            }
        }

        if ($match) {
            $foundLocations += @{
                Offset = $i
                Pattern = $pattern
                ValueOffset = $i + $pattern.Length - 1  # Last byte is the value (4)
            }
            Write-Host "[FOUND] Pattern at offset 0x$($i.ToString('X')): $($pattern -join ' ')" -ForegroundColor Green
        }
    }
}

if ($foundLocations.Count -eq 0) {
    Write-Host "[*] Trying broader offset patterns..." -ForegroundColor Yellow

    foreach ($pattern in $offsetPatterns) {
        for ($i = $searchStart; $i -lt ($searchEnd - $pattern.Length); $i++) {
            $match = $true
            for ($j = 0; $j -lt $pattern.Length; $j++) {
                if ($bytes[$i + $j] -ne $pattern[$j]) {
                    $match = $false
                    break
                }
            }

            if ($match) {
                $foundLocations += @{
                    Offset = $i
                    Pattern = $pattern
                    ValueOffset = $i + $pattern.Length - 1
                }
                Write-Host "[FOUND] Offset pattern at 0x$($i.ToString('X')): $($pattern -join ' ')" -ForegroundColor Green
            }
        }
    }
}

if ($foundLocations.Count -eq 0) {
    Write-Host "" -ForegroundColor Yellow
    Write-Host "[WARNING] No exact patterns found!" -ForegroundColor Yellow
    Write-Host "" -ForegroundColor Yellow
    Write-Host "This might mean:" -ForegroundColor White
    Write-Host "1. The assignment uses a different instruction" -ForegroundColor White
    Write-Host "2. Need to use IDA Pro for manual analysis" -ForegroundColor White
    Write-Host "3. Game version has changed" -ForegroundColor White
    Write-Host "" -ForegroundColor White
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "- Use IDA Pro with the IDA_ANALYSIS_GUIDE.md" -ForegroundColor White
    Write-Host "- Or try memory patching approach" -ForegroundColor White
    exit 1
}

Write-Host "" -ForegroundColor Green
Write-Host "[4/5] Found $($foundLocations.Count) location(s) to patch!" -ForegroundColor Green
Write-Host "" -ForegroundColor Green

if ($DryRun) {
    Write-Host "[DRY RUN] Would patch these locations:" -ForegroundColor Yellow
    foreach ($loc in $foundLocations) {
        Write-Host "  Offset 0x$($loc.ValueOffset.ToString('X')): 0x04 → 0x05" -ForegroundColor Cyan
    }
    Write-Host "" -ForegroundColor Yellow
    Write-Host "Run without -DryRun to apply patches." -ForegroundColor Yellow
    exit 0
}

Write-Host "[5/5] Applying patches..." -ForegroundColor Yellow

$patchedCount = 0
foreach ($loc in $foundLocations) {
    $offset = $loc.ValueOffset
    $oldValue = $bytes[$offset]

    if ($oldValue -eq 4) {
        $bytes[$offset] = 5
        $patchedCount++
        Write-Host "[OK] Patched offset 0x$($offset.ToString('X')): 0x04 → 0x05" -ForegroundColor Green
    } else {
        Write-Host "[SKIP] Offset 0x$($offset.ToString('X')) is not 0x04 (found 0x$($oldValue.ToString('X')))" -ForegroundColor Yellow
    }
}

if ($patchedCount -gt 0) {
    Write-Host "" -ForegroundColor Green
    Write-Host "Writing patched file..." -ForegroundColor Yellow
    [System.IO.File]::WriteAllBytes($dllPath, $bytes)
    Write-Host "[OK] File saved!" -ForegroundColor Green

    Write-Host "" -ForegroundColor Cyan
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "SUCCESS!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "" -ForegroundColor White
    Write-Host "Patched $patchedCount location(s) in GameAssembly.dll" -ForegroundColor White
    Write-Host "" -ForegroundColor White
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Start the game" -ForegroundColor White
    Write-Host "2. Create a multiplayer room" -ForegroundColor White
    Write-Host "3. Try to have 5 players join" -ForegroundColor White
    Write-Host "" -ForegroundColor White
    Write-Host "If game doesn't start or crashes:" -ForegroundColor Yellow
    Write-Host "- Restore backup: Copy-Item '$backupPath' -Destination '$dllPath' -Force" -ForegroundColor White
    Write-Host "" -ForegroundColor White
} else {
    Write-Host "" -ForegroundColor Red
    Write-Host "[ERROR] No patches applied!" -ForegroundColor Red
}
