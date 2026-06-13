# GameAssembly.dll Global Search Patcher
# Searches entire DLL for MaxPlayers patterns

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia",
    [switch]$DryRun = $false
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Phasmophobia 5-Player Global Patcher" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$dllPath = "$GamePath\GameAssembly.dll"
$backupPath = "$GamePath\GameAssembly.dll.backup"

if (-not (Test-Path $dllPath)) {
    Write-Host "[ERROR] GameAssembly.dll not found!" -ForegroundColor Red
    exit 1
}

Write-Host "[1/4] Loading DLL..." -ForegroundColor Yellow
$bytes = [System.IO.File]::ReadAllBytes($dllPath)
Write-Host "[OK] Loaded $([Math]::Round($bytes.Length / 1MB, 2)) MB" -ForegroundColor Green

if (-not (Test-Path $backupPath)) {
    Write-Host "[2/4] Creating backup..." -ForegroundColor Yellow
    Copy-Item $dllPath -Destination $backupPath
    Write-Host "[OK] Backup created" -ForegroundColor Green
} else {
    Write-Host "[2/4] Backup exists" -ForegroundColor Green
}

Write-Host "[3/4] Global pattern search (this will take 1-2 minutes)..." -ForegroundColor Yellow

$patterns = @(
    @(0xC6, 0x41, 0x12, 0x04),
    @(0xC6, 0x40, 0x12, 0x04),
    @(0xC6, 0x42, 0x12, 0x04),
    @(0xC6, 0x43, 0x12, 0x04),
    @(0xC6, 0x45, 0x12, 0x04),
    @(0xC6, 0x46, 0x12, 0x04),
    @(0xC6, 0x47, 0x12, 0x04),
    @(0x41, 0xC6, 0x40, 0x12, 0x04),
    @(0x41, 0xC6, 0x41, 0x12, 0x04)
)

$foundLocations = @()
$searchStart = 0x1000
$searchEnd = [Math]::Min($bytes.Length, 0x6000000)  # 100MB

foreach ($pattern in $patterns) {
    $patternStr = ($pattern | ForEach-Object { $_.ToString('X2') }) -join ' '
    Write-Host "[*] Searching: $patternStr" -ForegroundColor Gray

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
            Write-Host "[FOUND] 0x$($i.ToString('X')) - Pattern: $patternStr" -ForegroundColor Green
        }
    }
}

Write-Host "" -ForegroundColor White
Write-Host "[RESULT] Found $($foundLocations.Count) location(s)" -ForegroundColor Cyan

if ($foundLocations.Count -eq 0) {
    Write-Host "" -ForegroundColor Yellow
    Write-Host "[CONCLUSION] No standard patterns found." -ForegroundColor Yellow
    Write-Host "" -ForegroundColor White
    Write-Host "This means MaxPlayers assignment uses non-standard code." -ForegroundColor White
    Write-Host "You need to use IDA Pro to find the exact instruction." -ForegroundColor White
    Write-Host "" -ForegroundColor Cyan
    Write-Host "See IDA_ANALYSIS_GUIDE.md for detailed instructions." -ForegroundColor Cyan
    exit 1
}

if ($DryRun) {
    Write-Host "" -ForegroundColor Yellow
    Write-Host "[DRY RUN] Would patch:" -ForegroundColor Yellow
    foreach ($loc in $foundLocations) {
        Write-Host "  0x$($loc.ValueOffset.ToString('X')): 04 → 05" -ForegroundColor Cyan
    }
    Write-Host "" -ForegroundColor White
    Write-Host "Run without -DryRun to apply." -ForegroundColor White
    exit 0
}

Write-Host "[4/4] Applying patches..." -ForegroundColor Yellow
$patchedCount = 0

foreach ($loc in $foundLocations) {
    if ($bytes[$loc.ValueOffset] -eq 4) {
        $bytes[$loc.ValueOffset] = 5
        $patchedCount++
        Write-Host "[OK] Patched 0x$($loc.ValueOffset.ToString('X'))" -ForegroundColor Green
    }
}

if ($patchedCount -gt 0) {
    [System.IO.File]::WriteAllBytes($dllPath, $bytes)
    Write-Host "" -ForegroundColor Green
    Write-Host "SUCCESS! Patched $patchedCount location(s)" -ForegroundColor Green
    Write-Host "" -ForegroundColor White
    Write-Host "Now start the game and test!" -ForegroundColor Cyan
} else {
    Write-Host "" -ForegroundColor Red
    Write-Host "No patches applied!" -ForegroundColor Red
}
