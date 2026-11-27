param([Parameter(Mandatory=$true)][string]$ExpectedExecutable,[Parameter(Mandatory=$true)][string]$BaseObserver,[switch]$StopOwned)
$ErrorActionPreference='Stop'
# Non-admin observation only; no firewall policy/filter queries or changes.
$arguments=@{ExpectedExecutable=$ExpectedExecutable}
if($StopOwned){$arguments.StopOwned=$true}
$sample=(& $BaseObserver @arguments) | ConvertFrom-Json
$watch=[Diagnostics.Stopwatch]::StartNew()
# Global port listing catches a foreign owner at the reserved TV port too.
$udp=@(Get-NetUDPEndpoint | Where-Object {$_.LocalPort -eq 27068} | Select-Object LocalAddress,LocalPort,OwningProcess)
$tcp=@(Get-NetTCPConnection | Where-Object {$_.LocalPort -eq 27068} | Select-Object LocalAddress,LocalPort,OwningProcess,State)
$windows=@(Get-Process | Where-Object {$_.ProcessName -eq 'FirewallUXBroker'} | Select-Object Id,ProcessName)
$sample | Add-Member -NotePropertyName recordingGuardMode -NotePropertyValue 'non-admin-sockets'
$sample | Add-Member -NotePropertyName recordingPortUdp -NotePropertyValue $udp
$sample | Add-Member -NotePropertyName recordingPortTcp -NotePropertyValue $tcp
$sample | Add-Member -NotePropertyName firewallPromptWindows -NotePropertyValue $windows
$sample | Add-Member -NotePropertyName firewallObservationMs -NotePropertyValue $watch.Elapsed.TotalMilliseconds
$sample | Add-Member -NotePropertyName firewallObservationScope -NotePropertyValue 'Non-admin TV port owner/address listing and FirewallUXBroker process-name polling only. No title access, no firewall policy reads or mutations. Policy changes and missed/transient prompts UNKNOWN; zero spectator capacity separately checked from tv_maxclients=0 readback, not a measured connected-client count.'
$sample | ConvertTo-Json -Depth 12 -Compress
