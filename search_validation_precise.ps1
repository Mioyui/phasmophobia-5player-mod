# Precise MaxPlayers Validation Scanner
# Searches near known RoomOptions/MaxPlayers code

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Precise MaxPlayers Validation Scanner" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$dllPath = "$GamePath\GameAssembly.dll"
$bytes = [System.IO.File]::ReadAllBytes($dllPath)

Write-Host "[*] Strategy: Search for validation near known Photon functions" -ForegroundColor Yellow
Write-Host "" -ForegroundColor White

# Known function offsets from Il2CppDumper
$photonFunctions = @{
    "CreateRoom" = 0x423AE00
    "JoinOrCreateRoom" = 0x423F3A0
    "JoinRoom" = 0x4240510
}

$searchRadius = 5000  # Search 5KB around each function

$allValidations = @()

foreach ($funcName in $photonFunctions.Keys) {
    $funcOffset = $photonFunctions[$funcName]
    $searchStart = [Math]::Max(0, $funcOffset - $searchRadius)
    $searchEnd = [Math]::Min($bytes.Length, $funcOffset + $searchRadius)

    Write-Host "[*] Searching near $funcName (0x$($funcOffset.ToString('X')))..." -ForegroundColor Cyan

    # Pattern: cmp with 4 near offset 0x12
    $patterns = @(
        @(0x80, 0x00, 0x12, 0x04),      # cmp byte ptr [reg+12h], 4
        @(0x83, 0x00, 0x04),            # cmp reg, 4
        @(0x3C, 0x04)                   # cmp al, 4
    )

    $foundInFunction = @()

    foreach ($pattern in $patterns) {
        for ($i = $searchStart; $i -lt ($searchEnd - $pattern.Length); $i++) {
            $match = $true

            for ($j = 0; $j -lt $pattern.Length; $j++) {
                if ($pattern[$j] -ne 0x00) {
                    if ($bytes[$i + $j] -ne $pattern[$j]) {
                        $match = $false
                        break
                    }
                }
            }

            if ($match) {
                $foundInFunction += $i
                $context = $bytes[($i-3)..($i+$pattern.Length+3)] | ForEach-Object { $_.ToString('X2') }
                Write-Host "    [FOUND] 0x$($i.ToString('X')) - $($context -join ' ')" -ForegroundColor Green
            }
        }
    }

    $allValidations += $foundInFunction
    Write-Host "    Found $($foundInFunction.Count) validation(s) in $funcName" -ForegroundColor White
    Write-Host "" -ForegroundColor White
}

Write-Host "" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Results" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "" -ForegroundColor White

$uniqueValidations = $allValidations | Select-Object -Unique

Write-Host "Total unique validation points: $($uniqueValidations.Count)" -ForegroundColor Yellow
Write-Host "" -ForegroundColor White

if ($uniqueValidations.Count -eq 0) {
    Write-Host "✅ GOOD NEWS!" -ForegroundColor Green
    Write-Host "" -ForegroundColor White
    Write-Host "No validation patterns found near Photon functions." -ForegroundColor Green
    Write-Host "This suggests clients don't validate MaxPlayers locally." -ForegroundColor Green
    Write-Host "" -ForegroundColor White
    Write-Host "Recommendation:" -ForegroundColor Cyan
    Write-Host "➡️  Try having ONLY the host patch the game" -ForegroundColor White
    Write-Host "➡️  Other players can join without patching" -ForegroundColor White
}
elseif ($uniqueValidations.Count -le 10) {
    Write-Host "⚠️  FOUND VALIDATIONS" -ForegroundColor Yellow
    Write-Host "" -ForegroundColor White
    Write-Host "Found $($uniqueValidations.Count) validation point(s)." -ForegroundColor Yellow
    Write-Host "These might prevent non-patched players from joining." -ForegroundColor Yellow
    Write-Host "" -ForegroundColor White
    Write-Host "Options:" -ForegroundColor Cyan
    Write-Host "1. Test first: Maybe they're not critical" -ForegroundColor White
    Write-Host "2. Create a 'remove validation' patch" -ForegroundColor White
    Write-Host "" -ForegroundColor White

    # Save to file for patching
    $uniqueValidations | Out-File "validation_offsets.txt"
    Write-Host "Offsets saved to: validation_offsets.txt" -ForegroundColor Gray
}
else {
    Write-Host "❌ TOO MANY VALIDATIONS" -ForegroundColor Red
    Write-Host "" -ForegroundColor White
    Write-Host "Found $($uniqueValidations.Count) validation points." -ForegroundColor Red
    Write-Host "This suggests all players need to patch." -ForegroundColor Red
}

Write-Host "" -ForegroundColor White
Write-Host "Next step:" -ForegroundColor Cyan
Write-Host "➡️  Test with only host patched to confirm!" -ForegroundColor White
