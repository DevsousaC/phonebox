# Builds WhatsAppNotice.exe with the C# compiler that comes with Windows (.NET Framework 4). Nothing is downloaded.
$ErrorActionPreference = 'Stop'
$net = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $net 'csc.exe'
if (-not (Test-Path $csc)) { throw "C# compiler not found: $csc" }
$out = Join-Path $PSScriptRoot 'WhatsAppNotice.exe'
$refs = @('System.Runtime.dll', 'System.Runtime.InteropServices.WindowsRuntime.dll', 'System.Runtime.WindowsRuntime.dll' | ForEach-Object { "/r:$net\$_" })
$refs += @('Foundation', 'UI', 'ApplicationModel', 'Data' | ForEach-Object { "/r:$env:WINDIR\System32\WinMetadata\Windows.$_.winmd" })
& $csc /nologo /target:winexe /platform:x64 $refs "/out:$out" (Join-Path $PSScriptRoot 'WhatsAppNotice.cs')
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Write-Host "Built $out"
