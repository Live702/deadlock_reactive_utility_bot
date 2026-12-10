param([Parameter(Mandatory=$true)][string]$ExpectedExecutable,[Parameter(Mandatory=$true)][string]$OutputFile)
$ErrorActionPreference='Stop'
$evidence=[ordered]@{utc=[DateTime]::UtcNow.ToString('o');expectedExecutable=$ExpectedExecutable;passed=$false;rules=@();clients=@();servers=@();error=$null;scope='read-only firewall and process pre-launch guard; never changes a rule'}
function Same-Path([string]$a,[string]$b) {
    try {return [String]::Equals([IO.Path]::GetFullPath([Environment]::ExpandEnvironmentVariables($a)),[IO.Path]::GetFullPath($b),[StringComparison]::OrdinalIgnoreCase)} catch {return $false}
}
try {
    if(!(Test-Path -LiteralPath $ExpectedExecutable -PathType Leaf)){throw 'Expected isolated executable does not exist.'}
    $rules=@()
    $apps=@(Get-NetFirewallApplicationFilter | Where-Object {Same-Path $_.Program $ExpectedExecutable})
    foreach($app in $apps) {
        foreach($rule in @(Get-NetFirewallRule -AssociatedNetFirewallApplicationFilter $app)) {
            $ports=$rule | Get-NetFirewallPortFilter
            $addresses=$rule | Get-NetFirewallAddressFilter
            $service=$rule | Get-NetFirewallServiceFilter
            $interface=$rule | Get-NetFirewallInterfaceTypeFilter
            $broad=([string]$rule.Enabled -eq 'True' -and [string]$rule.Direction -eq 'Inbound' -and [string]$rule.Action -eq 'Block' -and [string]$rule.Profile -eq 'Any' -and
                [string]$ports.Protocol -in @('Any','256') -and [string]$ports.LocalPort -eq 'Any' -and [string]$ports.RemotePort -eq 'Any' -and
                [string]$addresses.LocalAddress -eq 'Any' -and [string]$addresses.RemoteAddress -eq 'Any' -and [string]$service.Service -eq 'Any' -and [string]$interface.InterfaceType -eq 'Any')
            $rules += [pscustomobject]@{name=$rule.Name;displayName=$rule.DisplayName;enabled=[string]$rule.Enabled;direction=[string]$rule.Direction;action=[string]$rule.Action;
                profile=[string]$rule.Profile;program=$app.Program;protocol=[string]$ports.Protocol;localPort=[string]$ports.LocalPort;remotePort=[string]$ports.RemotePort;
                localAddress=[string]$addresses.LocalAddress;remoteAddress=[string]$addresses.RemoteAddress;service=[string]$service.Service;interfaceType=[string]$interface.InterfaceType;
                primaryStatus=[string]$rule.PrimaryStatus;policyStoreSource=$rule.PolicyStoreSource;qualifyingBlock=$broad}
        }
    }
    $evidence.rules=$rules
    $processes=@(Get-CimInstance Win32_Process | Where-Object {$_.Name -in @('deadworks.exe','deadlock.exe','citadel.exe')})
    $isolated=[IO.Path]::GetFullPath((Join-Path (Split-Path $ExpectedExecutable) '..\..\..'))+'\'
    $evidence.clients=@($processes | Where-Object {$_.Name -ne 'deadworks.exe' -and $_.ExecutablePath -and $_.ExecutablePath.StartsWith($isolated,[StringComparison]::OrdinalIgnoreCase)} | Select-Object ProcessId,Name,ExecutablePath)
    $evidence.liveClients=@($processes | Where-Object {$_.Name -ne 'deadworks.exe' -and $_.ExecutablePath -and !$_.ExecutablePath.StartsWith($isolated,[StringComparison]::OrdinalIgnoreCase)} | Select-Object ProcessId,Name,ExecutablePath)
    $evidence.servers=@($processes | Where-Object {$_.Name -eq 'deadworks.exe'} | Select-Object ProcessId,Name,ExecutablePath,CommandLine)
    if(@($rules | Where-Object {$_.qualifyingBlock}).Count -eq 0){throw 'No enabled, Any-profile/Any-protocol inbound Block covers the exact executable on all addresses and interfaces.'}
    if($evidence.clients.Count -gt 0){throw 'Game client process present; no server launch authorized.'}
    if($evidence.servers.Count -gt 0){throw 'Server process already present; refusing concurrent or ambiguous ownership.'}
    $evidence.passed=$true
} catch {$evidence.error=$_.Exception.Message}
$evidence | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $OutputFile -Encoding UTF8
if(!$evidence.passed){Write-Error $evidence.error;exit 3}
Write-Output ('Verified exact-path inbound Block; recorded '+$evidence.rules.Count+' matching rules.')
