# Registers the {other-project} Reader native host with Edge, for this Windows user only (no admin).
#
#   powershell -ExecutionPolicy Bypass -File install-host.ps1             write the files and register
#   powershell -ExecutionPolicy Bypass -File install-host.ps1 -NoRegister write the files only
#   powershell -ExecutionPolicy Bypass -File install-host.ps1 -Uninstall  remove the registration
#
# Writes wtts-host.bat and com.other-project.wtts.json beside this script, with this folder's paths baked in,
# then points HKCU\Software\Microsoft\Edge\NativeMessagingHosts\com.other-project.wtts at the json.
param([switch]$NoRegister, [switch]$Uninstall)
$ErrorActionPreference = 'Stop'

$name = 'com.other-project.wtts'
$extensionId = 'hjpoenofofaeiihpleogncfkjpenldae'
$key = "HKCU:\Software\Microsoft\Edge\NativeMessagingHosts\$name"

if ($Uninstall) {
  if (Test-Path $key) { Remove-Item $key -Recurse }
  Write-Output "unregistered $name"
  exit 0
}

$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$wslHere = (& wsl.exe -e wslpath -a ($here -replace '\\', '/')).Trim()
if (-not $wslHere) { throw "wslpath could not convert $here" }

$bat = Join-Path $here 'wtts-host.bat'
$batText = "@echo off`r`nwsl.exe -e sh `"$wslHere/wtts-host.sh`" %*`r`n"
[System.IO.File]::WriteAllText($bat, $batText, [System.Text.Encoding]::ASCII)

$manifest = Join-Path $here "$name.json"
$json = [ordered]@{
  name            = $name
  description     = '{other-project} Reader: local Kokoro speech for the Edge extension'
  path            = $bat
  type            = 'stdio'
  allowed_origins = @("chrome-extension://$extensionId/")
} | ConvertTo-Json
[System.IO.File]::WriteAllText($manifest, $json, (New-Object System.Text.UTF8Encoding $false))
Write-Output "wrote $bat"
Write-Output "wrote $manifest"

if (-not $NoRegister) {
  New-Item -Path $key -Force | Out-Null
  Set-ItemProperty -Path $key -Name '(default)' -Value $manifest
  Write-Output "registered $name for extension $extensionId"
}
