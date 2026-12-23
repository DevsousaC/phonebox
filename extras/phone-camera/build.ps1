# Builds PhoneCamera.exe with the C# compiler that comes with Windows (.NET Framework 4). Nothing is downloaded.
$ErrorActionPreference = 'Stop'
$net = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $net 'csc.exe'
if (-not (Test-Path $csc)) { throw "C# compiler not found: $csc" }
$out = Join-Path $PSScriptRoot 'PhoneCamera.exe'
& $csc /nologo /target:winexe /platform:x64 "/out:$out" (Join-Path $PSScriptRoot 'PhoneCamera.cs')
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Write-Host "Built $out"
