# 用系统自带的 C# 编译器把 launcher.cs 编译成 exe
$ErrorActionPreference = 'Stop'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { throw '找不到 csc.exe（需要 .NET Framework 4.x）' }
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
& $csc /nologo /target:winexe /out:"$dir\博客控制台.exe" /win32icon:"$dir\icon.ico" "$dir\launcher.cs"
if ($LASTEXITCODE -ne 0) { throw '编译失败' }
Write-Host "已生成 $dir\博客控制台.exe"
