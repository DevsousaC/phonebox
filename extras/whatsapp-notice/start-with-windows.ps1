# Starts WhatsAppNotice.exe now and each time Windows starts.
# To undo it: delete "PhoneBox WhatsApp.lnk" in the Startup folder (Win+R, shell:startup).
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'WhatsAppNotice.exe'
if (-not (Test-Path $exe)) { throw 'Run build.ps1 first' }
$lnk = Join-Path ([Environment]::GetFolderPath('Startup')) 'PhoneBox WhatsApp.lnk'
$s = (New-Object -ComObject WScript.Shell).CreateShortcut($lnk)
$s.TargetPath = $exe
$s.WorkingDirectory = $PSScriptRoot
$s.Save()
Start-Process $exe
Write-Host "Starts with Windows: $lnk"
