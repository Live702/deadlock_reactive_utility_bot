param([Parameter(Mandatory=$true)][string]$ExpectedExecutable,[switch]$StopOwned)
$ErrorActionPreference='Stop'
function Same-Path([string]$a,[string]$b){try{return [String]::Equals([IO.Path]::GetFullPath($a),[IO.Path]::GetFullPath($b),[StringComparison]::OrdinalIgnoreCase)}catch{return $false}}
$all=@(Get-CimInstance Win32_Process | Where-Object {$_.Name -in @('deadworks.exe','deadlock.exe','citadel.exe')})
$owned=@($all | Where-Object {$_.Name -eq 'deadworks.exe' -and (Same-Path $_.ExecutablePath $ExpectedExecutable)})
$clients=@($all | Where-Object {$_.Name -ne 'deadworks.exe'})
$pids=@($owned | ForEach-Object {[uint32]$_.ProcessId})
$udp=@(Get-NetUDPEndpoint | Where-Object {$_.OwningProcess -in $pids} | Select-Object OwningProcess,LocalAddress,LocalPort)
$tcp=@(Get-NetTCPConnection | Where-Object {$_.OwningProcess -in $pids} | Select-Object OwningProcess,LocalAddress,LocalPort,RemoteAddress,RemotePort,@{Name='StateCode';Expression={[int]$_.State}},@{Name='StateName';Expression={[string]$_.State}})
$unexpected=@($udp | Where-Object {$_.LocalPort -ne 27067})+@($tcp | Where-Object {$_.LocalPort -ne 27067 -or $_.StateCode -ne 2})
$stopped=@()
if($StopOwned){foreach($p in $owned){Stop-Process -Id $p.ProcessId -Force -ErrorAction Stop;$stopped+=$p.ProcessId}}
[ordered]@{utc=[DateTime]::UtcNow.ToString('o');owned=@($owned | Select-Object ProcessId,Name,ExecutablePath,CommandLine);
    clients=@($clients | Select-Object ProcessId,Name,ExecutablePath,CommandLine);udp=$udp;tcp=$tcp;unexpected=$unexpected;stopped=$stopped;
    expected='only the configured27067 listen socket, wildcard bind isolated by independently verified inbound Block; no clients or remote TCP connections'} | ConvertTo-Json -Depth 8 -Compress
