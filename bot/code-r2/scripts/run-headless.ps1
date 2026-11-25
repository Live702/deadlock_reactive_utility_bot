param(
    [string]$RunLabel = (Get-Date -Format 'yyyy.MM.dd-HH.mm.ss'),
    [string]$LiveInstall = 'C:\Program Files (x86)\Steam\steamapps\common\Deadlock'
)
$ErrorActionPreference = 'Stop'
$botRoot = Split-Path -Parent $PSScriptRoot
if (Test-Path -LiteralPath (Join-Path $botRoot 'runtime-hold.json')) {
    throw 'Runtime is on hold pending USER ruling; server was not started.'
}
$serverRoot = Join-Path $botRoot 'server'
$exeRoot = Join-Path $serverRoot 'game\bin\win64'
$required = @('game\citadel\steam.inf', 'game\citadel\gameinfo.gi', 'game\bin\win64\engine2.dll', 'game\citadel\bin\win64\server.dll', 'game\bin\win64\deadworks.exe')
foreach ($relative in $required) {
    if (!(Test-Path -LiteralPath (Join-Path $serverRoot $relative))) {
        throw "Independent server copy incomplete: $relative. Resolve SteamCMD entitlement before launching."
    }
}
if ($RunLabel -notmatch '^[a-zA-Z0-9._-]+$') { throw 'RunLabel must be a filename-safe label.' }
$logs = Join-Path $botRoot 'logs'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
$log = Join-Path $logs "$RunLabel-server.log"
if (Test-Path -LiteralPath $log) { throw "Run already exists: $log" }
function Read-LiveHashes {
    @('game\citadel\steam.inf', 'game\citadel\gameinfo.gi') | ForEach-Object {
        $file = Join-Path $LiveInstall $_
        if (!(Test-Path -LiteralPath $file)) { throw "Cannot record live-install baseline: $file" }
        $hash = Get-FileHash -LiteralPath $file -Algorithm SHA256
        [pscustomobject]@{ relative = $_; sha256 = $hash.Hash }
    }
}
$before = @(Read-LiveHashes)
$before | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $logs "$RunLabel-live-before.json")
$info = Get-Content -LiteralPath (Join-Path $serverRoot 'game\citadel\steam.inf') -Raw
$info | Set-Content -LiteralPath (Join-Path $logs "$RunLabel-steam.inf")
$project = Join-Path $botRoot 'FirstBot\FirstBot.csproj'
& dotnet.exe build $project -c Release --nologo
if ($LASTEXITCODE -ne 0) { throw 'Plugin build failed.' }
$dll = Join-Path $botRoot 'FirstBot\bin\Release\net10.0\FirstBot.dll'
$pluginDir = Join-Path $exeRoot 'managed\plugins'
New-Item -ItemType Directory -Path $pluginDir -Force | Out-Null
Copy-Item -LiteralPath $dll -Destination (Join-Path $pluginDir 'FirstBot.dll') -Force
[pscustomobject]@{
    time = (Get-Date -Format o); framework = 'v0.6.5'; server = $serverRoot
    pluginSHA256 = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
    hostSHA256 = (Get-FileHash -LiteralPath (Join-Path $exeRoot 'deadworks.exe') -Algorithm SHA256).Hash
    sourceCommit = (& git -C $botRoot rev-parse HEAD)
    endpoint = '127.0.0.1:27067'
} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $logs "$RunLabel-manifest.json")
$oldAutostart = $env:N5_PROBE_AUTOSTART
try {
    $env:N5_PROBE_AUTOSTART = '1'
    Push-Location $exeRoot
    try {
        & '.\deadworks.exe' -dedicated -console -dev -insecure -allow_no_lobby_connect -ip 127.0.0.1 -port 27067 `
            +ip 127.0.0.1 +sv_lan 1 +hostport 27067 +sv_hibernate_when_empty 0 +tv_citadel_auto_record 0 `
            +spec_replay_enable 0 +tv_enable 0 +citadel_upload_replay_enabled 0 `
            +map dl_midtown 2>&1 | Tee-Object -LiteralPath $log
        $serverExit = $LASTEXITCODE
    } finally { Pop-Location }
} finally {
    $env:N5_PROBE_AUTOSTART = $oldAutostart
    $after = @(Read-LiveHashes)
    $after | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $logs "$RunLabel-live-after.json")
    if (($before | ConvertTo-Json -Compress) -ne ($after | ConvertTo-Json -Compress)) {
        throw 'Live-install baseline hashes changed during this run; inspect before/after files.'
    }
}
if ($serverExit -ne 0) { throw "Server exited with code $serverExit" }
