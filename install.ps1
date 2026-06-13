# 恐鬼症五人联机 Mod 安装脚本
# 使用方法: 在 PowerShell 中以管理员权限运行此脚本

param(
    [string]$GamePath = "D:\steam\steamapps\common\Phasmophobia",
    [string]$ToolsPath = "D:\web\Phasmophobia\tools"
)

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "恐鬼症五人联机 Mod 安装脚本" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""

# 检查 .NET 6.0 是否安装
Write-Host "[1/6] 检查 .NET 6.0 运行时..." -ForegroundColor Yellow
$dotnetVersion = & dotnet --list-runtimes 2>&1 | Select-String "Microsoft.NETCore.App 6"
if (-not $dotnetVersion) {
    Write-Host "❌ 错误: 未检测到 .NET 6.0 运行时" -ForegroundColor Red
    Write-Host "请先访问以下链接下载并安装:" -ForegroundColor Red
    Write-Host "https://dotnet.microsoft.com/download/dotnet/6.0" -ForegroundColor Cyan
    Write-Host "选择 'Desktop Runtime' Windows x64 版本" -ForegroundColor Cyan
    exit 1
}
Write-Host "✓ 已安装 .NET 6.0" -ForegroundColor Green

# 检查游戏目录
Write-Host ""
Write-Host "[2/6] 检查游戏目录..." -ForegroundColor Yellow
if (-not (Test-Path $GamePath)) {
    Write-Host "❌ 错误: 游戏目录不存在: $GamePath" -ForegroundColor Red
    exit 1
}
if (-not (Test-Path "$GamePath\GameAssembly.dll")) {
    Write-Host "❌ 错误: 游戏目录中未找到 GameAssembly.dll" -ForegroundColor Red
    exit 1
}
Write-Host "✓ 游戏目录正常" -ForegroundColor Green

# 备份游戏文件
Write-Host ""
Write-Host "[3/6] 备份游戏文件..." -ForegroundColor Yellow
$backupDir = "$GamePath\backup_" + (Get-Date -Format "yyyyMMdd_HHmmss")
New-Item -ItemType Directory -Path $backupDir -Force | Out-Null
Copy-Item "$GamePath\GameAssembly.dll" -Destination $backupDir
Copy-Item "$GamePath\Phasmophobia.exe" -Destination $backupDir
Write-Host "✓ 备份已保存到: $backupDir" -ForegroundColor Green

# 解压 BepInEx
Write-Host ""
Write-Host "[4/6] 安装 BepInEx IL2CPP..." -ForegroundColor Yellow
$bepInExZip = "$ToolsPath\BepInEx.zip"
if (Test-Path $bepInExZip) {
    try {
        # 等待文件释放
        Start-Sleep -Seconds 3
        Expand-Archive -Path $bepInExZip -DestinationPath $GamePath -Force
        Write-Host "✓ BepInEx 已安装到游戏目录" -ForegroundColor Green
    } catch {
        Write-Host "❌ 错误: 无法解压 BepInEx: $_" -ForegroundColor Red
        Write-Host "提示: 请手动解压 $bepInExZip 到游戏目录" -ForegroundColor Yellow
    }
} else {
    Write-Host "❌ 错误: 未找到 BepInEx.zip 文件" -ForegroundColor Red
    exit 1
}

# 运行 Il2CppDumper
Write-Host ""
Write-Host "[5/6] 提取游戏程序集..." -ForegroundColor Yellow
$dumpOutput = "$ToolsPath\dump_output"
New-Item -ItemType Directory -Path $dumpOutput -Force | Out-Null

$dumperExe = "$ToolsPath\Il2CppDumper\Il2CppDumper.exe"
$gameAssembly = "$GamePath\GameAssembly.dll"
$metadata = "$GamePath\Phasmophobia_Data\il2cpp_data\Metadata\global-metadata.dat"

if (Test-Path $dumperExe) {
    Write-Host "正在运行 Il2CppDumper，这可能需要几分钟..." -ForegroundColor Cyan
    & $dumperExe $gameAssembly $metadata $dumpOutput

    if (Test-Path "$dumpOutput\dump.cs") {
        Write-Host "✓ 程序集提取成功" -ForegroundColor Green
    } else {
        Write-Host "⚠ 警告: 程序集提取可能失败" -ForegroundColor Yellow
    }
} else {
    Write-Host "❌ 错误: 未找到 Il2CppDumper.exe" -ForegroundColor Red
}

# 首次运行配置
Write-Host ""
Write-Host "[6/6] 配置完成" -ForegroundColor Yellow
Write-Host ""
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "安装完成！" -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "下一步操作:" -ForegroundColor Yellow
Write-Host "1. 首次启动游戏以生成 BepInEx 配置文件" -ForegroundColor White
Write-Host "2. 查看日志: $GamePath\BepInEx\LogOutput.log" -ForegroundColor White
Write-Host "3. 等待 Mod 插件开发完成后，放置到: $GamePath\BepInEx\plugins\" -ForegroundColor White
Write-Host ""
Write-Host "提取的程序集文件位置:" -ForegroundColor Yellow
Write-Host "  - DummyDll: $dumpOutput\DummyDll\" -ForegroundColor White
Write-Host "  - 伪代码: $dumpOutput\dump.cs" -ForegroundColor White
Write-Host ""
Write-Host "备份文件位置: $backupDir" -ForegroundColor Yellow
Write-Host ""
