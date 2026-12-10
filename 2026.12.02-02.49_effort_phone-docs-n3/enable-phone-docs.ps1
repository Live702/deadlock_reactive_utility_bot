#Requires -RunAsAdministrator
param([switch]$Undo)
$ErrorActionPreference = 'Stop'
$listenAddress = '10.0.0.3'
$listenPort = 8022
$sourcePort = 8021
$ruleName = 'DocViewer-Potatonet-8022'
if ($Undo) {
    & netsh interface portproxy delete v4tov4 listenaddress=$listenAddress listenport=$listenPort
    Remove-NetFirewallRule -Name $ruleName -ErrorAction SilentlyContinue
    Write-Host 'Phone access removed; localhost viewer is unchanged.'
    exit
}
if (-not (Get-NetIPAddress -AddressFamily IPv4 -IPAddress $listenAddress -ErrorAction SilentlyContinue)) {
    throw "The PC no longer has LAN address $listenAddress. No settings changed."
}
$null = Invoke-WebRequest -UseBasicParsing -Uri "http://127.0.0.1:$sourcePort/" -TimeoutSec 15
if (Get-NetFirewallRule -Name $ruleName -ErrorAction SilentlyContinue) {
    throw 'This named configuration already exists. Use -Undo before changing it.'
}
if (Get-NetTCPConnection -State Listen -LocalPort $listenPort -ErrorAction SilentlyContinue) {
    throw "Port $listenPort is already occupied. No settings changed."
}
$service = Get-Service iphlpsvc
if ($service.Status -ne 'Running') { Start-Service iphlpsvc }
$createdRule = $false
try {
    $null = New-NetFirewallRule -Name $ruleName -DisplayName 'Docviewer phone access on local network' -Direction Inbound -Action Allow -Protocol TCP -LocalAddress $listenAddress -LocalPort $listenPort -RemoteAddress LocalSubnet -Profile Any -EdgeTraversalPolicy Block
    $createdRule = $true
    & netsh interface portproxy add v4tov4 listenaddress=$listenAddress listenport=$listenPort connectaddress=127.0.0.1 connectport=$sourcePort
    if ($LASTEXITCODE -ne 0) { throw 'Windows could not create the local port forward.' }
} catch {
    if ($createdRule) { Remove-NetFirewallRule -Name $ruleName -ErrorAction SilentlyContinue }
    throw
}
$url = "http://${listenAddress}:$listenPort/"
Write-Host "On the same local network, open $url"
Write-Host 'The original localhost-only viewer remains on port 8021.'
Write-Host 'Run this script with -Undo to remove the forwarding and firewall rule.'

[pscustomobject]@{ url=$url; enabled=$true; checkedAt=(Get-Date).ToString('o') } | ConvertTo-Json | Set-Content -Encoding UTF8 -Path (Join-Path $PSScriptRoot 'enabled.json')
