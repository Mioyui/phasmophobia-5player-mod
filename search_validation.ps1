# Search for MaxPlayers validation code
# This script searches for comparison instructions with value 4

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "MaxPlayers Validation Scanner" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$dllPath = "$GamePath\GameAssembly.dll"

if (-not (Test-Path $dllPath)) {
    Write-Host "[ERROR] GameAssembly.dll not found!" -ForegroundColor Red
    exit 1
}

Write-Host "[*] Loading DLL..." -ForegroundColor Yellow
$bytes = [System.IO.File]::ReadAllBytes($dllPath)
Write-Host "[OK] Loaded $([Math]::Round($bytes.Length / 1MB, 2)) MB" -ForegroundColor Green

Write-Host "" -ForegroundColor White
Write-Host "[*] Searching for validation patterns..." -ForegroundColor Yellow
Write-Host "" -ForegroundColor White

# Patterns that might be validation code
$validationPatterns = @{
    "cmp_reg_4" = @(0x83, 0x00, 0x04)  # cmp reg, 4 (wildcard at position 1)
    "cmp_al_4" = @(0x3C, 0x04)         # cmp al, 4
    "cmp_byte_ptr_4" = @(0x80, 0x00, 0x12, 0x04)  # cmp byte ptr [reg+12h], 4
}

$results = @{}

foreach ($patternName in $validationPatterns.Keys) {
    $pattern = $validationPatterns[$patternName]
    $matches = @()

    Write-Host "[*] Searching: $patternName" -ForegroundColor Cyan

    for ($i = 0; $i -lt ($bytes.Length - $pattern.Length); $i++) {
        $match = $true

        for ($j = 0; $j -lt $pattern.Length; $j++) {
            if ($pattern[$j] -ne 0x00) {  # 0x00 is wildcard
                if ($bytes[$i + $j] -ne $pattern[$j]) {
                    $match = $false
                    break
                }
            }
        }

        if ($match) {
            $matches += $i

            # Show first 10 matches
            if ($matches.Count -le 10) {
                $context = $bytes[($i-5)..($i+$pattern.Length+5)] | ForEach-Object { $_.ToString('X2') }
                Write-Host "    [FOUND] 0x$($i.ToString('X')) - Context: $($context -join ' ')" -ForegroundColor Green
            }
        }
    }

    $results[$patternName] = $matches
    Write-Host "    Total: $($matches.Count) matches" -ForegroundColor Gray
    Write-Host "" -ForegroundColor White
}

Write-Host "" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "" -ForegroundColor White

$totalMatches = 0
foreach ($patternName in $results.Keys) {
    $count = $results[$patternName].Count
    $totalMatches += $count
    Write-Host "$patternName : $count matches" -ForegroundColor White
}

Write-Host "" -ForegroundColor Cyan
Write-Host "Total validation points found: $totalMatches" -ForegroundColor Yellow
Write-Host "" -ForegroundColor White

if ($totalMatches -gt 0) {
    Write-Host "These might be validation checks that prevent" -ForegroundColor Yellow
    Write-Host "non-patched players from joining 5-player rooms." -ForegroundColor Yellow
    Write-Host "" -ForegroundColor White
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Test if only host needs patch (fastest)" -ForegroundColor White
    Write-Host "2. If that fails, create patch to remove these validations" -ForegroundColor White
} else {
    Write-Host "No obvious validation patterns found!" -ForegroundColor Green
    Write-Host "This might mean only the host needs to patch." -ForegroundColor Green
}
