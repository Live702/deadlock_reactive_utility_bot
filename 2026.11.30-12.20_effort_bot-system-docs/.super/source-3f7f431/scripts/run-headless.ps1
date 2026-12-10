param([int]$Seconds=660,[string]$RunLabel=(Get-Date -Format 'yyyy.MM.dd-HH.mm.ss'),[ValidateSet('startup','movement','snapshot','lane')][string]$Mode='movement',[switch]$LongRoute)
$ErrorActionPreference='Stop'
$botRoot=Split-Path -Parent $PSScriptRoot
$policy=Get-Content -LiteralPath (Join-Path $botRoot 'runtime-hold.json') -Raw | ConvertFrom-Json
if($policy.status -ne 'lifted'){throw 'Runtime HOLD; no server start.'}
$linuxScript=(& wsl.exe wslpath -a -u (Join-Path $PSScriptRoot 'run-headless.sh')).Trim()
$long=if($LongRoute){'1'}else{'0'}
# All launches, including this wrapper, use the one guarded harness and record its invocation.
& wsl.exe -- bash $linuxScript $Seconds $RunLabel $long $Mode
exit $LASTEXITCODE
