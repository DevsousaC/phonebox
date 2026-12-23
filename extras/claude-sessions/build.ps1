# Builds ClaudeSessions.exe with the C# compiler that comes with Windows (.NET Framework 4). Nothing is downloaded.
$ErrorActionPreference = 'Stop'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "C# compiler not found: $csc" }
$out = Join-Path $PSScriptRoot 'ClaudeSessions.exe'
& $csc /nologo /target:winexe /platform:x64 /r:System.Web.Extensions.dll "/out:$out" (Join-Path $PSScriptRoot 'ClaudeSessions.cs')
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Write-Host "Built $out"
