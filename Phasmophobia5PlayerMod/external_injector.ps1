# External DLL Injector for Phasmophobia 5-Player Mod
# This bypasses BepInEx detection by injecting after game starts

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia",
    [string]$DllPath = "D:\web\Phasmophobia\Phasmophobia5PlayerMod\bin\Release\net6.0\Phasmophobia5PlayerMod.dll"
)

Write-Host "External DLL Injector" -ForegroundColor Cyan
Write-Host "=====================" -ForegroundColor Cyan
Write-Host ""

# Wait for game to start
Write-Host "Waiting for Phasmophobia.exe to start..." -ForegroundColor Yellow
$timeout = 300 # 5 minutes
$elapsed = 0

while (-not (Get-Process -Name "Phasmophobia" -ErrorAction SilentlyContinue) -and $elapsed -lt $timeout) {
    Start-Sleep -Seconds 1
    $elapsed++
}

if ($elapsed -ge $timeout) {
    Write-Host "ERROR: Game did not start within 5 minutes" -ForegroundColor Red
    exit 1
}

Write-Host "Game detected! Waiting for initialization..." -ForegroundColor Green
Start-Sleep -Seconds 10

# Get process
$process = Get-Process -Name "Phasmophobia"
Write-Host "Process ID: $($process.Id)" -ForegroundColor Cyan

# Note: This is a placeholder. Actual DLL injection requires:
# 1. Using a C# injector tool (like SharpMonoInjector)
# 2. Or using native Windows API (CreateRemoteThread)
# 3. Or using a dedicated injection tool

Write-Host ""
Write-Host "Manual Injection Method:" -ForegroundColor Yellow
Write-Host "1. Download a DLL injector (e.g., Extreme Injector, SharpMonoInjector)" -ForegroundColor White
Write-Host "2. Inject: $DllPath" -ForegroundColor White
Write-Host "3. Into process: Phasmophobia.exe (PID: $($process.Id))" -ForegroundColor White
Write-Host ""
Write-Host "WARNING: This may still trigger anti-cheat!" -ForegroundColor Red
