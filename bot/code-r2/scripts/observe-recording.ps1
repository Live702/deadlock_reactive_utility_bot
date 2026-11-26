param([Parameter(Mandatory=$true)][string]$ExpectedExecutable,[Parameter(Mandatory=$true)][string]$BaseObserver,[switch]$StopOwned)
$ErrorActionPreference='Stop'
# Read-only wrapper. It never accepts prompts or creates/enables/removes firewall rules.
$arguments=@{ExpectedExecutable=$ExpectedExecutable}
if($StopOwned){$arguments.StopOwned=$true}
$sample=(& $BaseObserver @arguments) | ConvertFrom-Json
$watch=[Diagnostics.Stopwatch]::StartNew()
$rows=[ordered]@{
    rules=@(Get-NetFirewallRule -PolicyStore ActiveStore | Sort-Object Name | Select-Object Name,DisplayName,Description,Group,Enabled,Direction,Action,Profile,EdgeTraversalPolicy,Owner,PrimaryStatus,PolicyStoreSource,PolicyStoreSourceType)
    applications=@(Get-NetFirewallApplicationFilter -PolicyStore ActiveStore | Sort-Object InstanceID | Select-Object InstanceID,Program,Package)
    ports=@(Get-NetFirewallPortFilter -PolicyStore ActiveStore | Sort-Object InstanceID | Select-Object InstanceID,Protocol,LocalPort,RemotePort,IcmpType,DynamicTarget)
    addresses=@(Get-NetFirewallAddressFilter -PolicyStore ActiveStore | Sort-Object InstanceID | Select-Object InstanceID,LocalAddress,RemoteAddress)
    services=@(Get-NetFirewallServiceFilter -PolicyStore ActiveStore | Sort-Object InstanceID | Select-Object InstanceID,Service)
    interfaces=@(Get-NetFirewallInterfaceTypeFilter -PolicyStore ActiveStore | Sort-Object InstanceID | Select-Object InstanceID,InterfaceType)
    interfaceAliases=@(Get-NetFirewallInterfaceFilter -PolicyStore ActiveStore | Sort-Object InstanceID | Select-Object InstanceID,InterfaceAlias)
    security=@(Get-NetFirewallSecurityFilter -PolicyStore ActiveStore | Sort-Object InstanceID | Select-Object InstanceID,Authentication,Encryption,OverrideBlockRules,LocalUser,RemoteUser,RemoteMachine)
    profiles=@(Get-NetFirewallProfile -PolicyStore ActiveStore | Sort-Object Name | Select-Object Name,Enabled,DefaultInboundAction,DefaultOutboundAction,AllowInboundRules,AllowLocalFirewallRules,NotifyOnListen)
}
$plain=$rows | ConvertTo-Json -Depth 8 -Compress
$sha=[Security.Cryptography.SHA256]::Create()
try{$fingerprint=([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($plain)))).Replace('-','').ToLowerInvariant()}finally{$sha.Dispose()}
$windows=@(Get-Process | Where-Object {$_.MainWindowHandle -ne 0 -and ($_.ProcessName -eq 'FirewallUXBroker' -or $_.MainWindowTitle -match '(?i)\bfirewall\b')} | Select-Object Id,ProcessName,MainWindowTitle)
$sample | Add-Member -NotePropertyName firewallPolicySHA256 -NotePropertyValue $fingerprint
$sample | Add-Member -NotePropertyName firewallPromptWindows -NotePropertyValue $windows
$sample | Add-Member -NotePropertyName firewallObservationMs -NotePropertyValue $watch.Elapsed.TotalMilliseconds
$sample | Add-Member -NotePropertyName firewallObservationScope -NotePropertyValue 'Read-only ActiveStore policy/filter fingerprint and visible main-window polling. Any observed change/UI aborts; not proof every transient/localized prompt was observable.'
$sample | ConvertTo-Json -Depth 12 -Compress
