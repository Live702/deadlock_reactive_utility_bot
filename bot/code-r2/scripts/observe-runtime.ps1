param([Parameter(Mandatory=$true)][string]$ExpectedExecutable,[switch]$StopOwned)
$ErrorActionPreference='Stop'
function Same-Path([string]$a,[string]$b){try{return [String]::Equals([IO.Path]::GetFullPath($a),[IO.Path]::GetFullPath($b),[StringComparison]::OrdinalIgnoreCase)}catch{return $false}}
$all=@(Get-CimInstance Win32_Process | Where-Object {$_.Name -in @('deadworks.exe','deadlock.exe','citadel.exe')})
$owned=@($all | Where-Object {$_.Name -eq 'deadworks.exe' -and (Same-Path $_.ExecutablePath $ExpectedExecutable)})
$isolated=[IO.Path]::GetFullPath((Join-Path (Split-Path $ExpectedExecutable) '..\..\..'))+'\'
$clients=@($all | Where-Object {$_.Name -ne 'deadworks.exe' -and $_.ExecutablePath -and $_.ExecutablePath.StartsWith($isolated,[StringComparison]::OrdinalIgnoreCase)})
$liveClients=@($all | Where-Object {$_.Name -ne 'deadworks.exe' -and $_.ExecutablePath -and !$_.ExecutablePath.StartsWith($isolated,[StringComparison]::OrdinalIgnoreCase)} | Select-Object ProcessId,Name,ExecutablePath)
$cpu=Get-CimInstance Win32_Processor | Measure-Object -Property LoadPercentage -Average
$pids=@($owned | ForEach-Object {[uint32]$_.ProcessId})
$udp=@(Get-NetUDPEndpoint | Where-Object {$_.OwningProcess -in $pids} | Select-Object OwningProcess,LocalAddress,LocalPort)
$tcp=@(Get-NetTCPConnection | Where-Object {$_.OwningProcess -in $pids} | Select-Object OwningProcess,LocalAddress,LocalPort,RemoteAddress,RemotePort,@{Name='StateCode';Expression={[int]$_.State}},@{Name='StateName';Expression={[string]$_.State}})
$unexpected=@() # Endpoint decisions use the recorded DNS allowlist in runtime-run.py.
$stopped=@()
if($StopOwned){foreach($p in $owned){Stop-Process -Id $p.ProcessId -Force -ErrorAction Stop;$stopped+=$p.ProcessId}}
[ordered]@{utc=[DateTime]::UtcNow.ToString('o');owned=@($owned | Select-Object ProcessId,Name,ExecutablePath,CommandLine);
    clients=@($clients | Select-Object ProcessId,Name,ExecutablePath);liveClients=$liveClients;hostCpuLoadPercent=$cpu.Average;udp=$udp;tcp=$tcp;unexpected=$unexpected;stopped=$stopped;
    expected='Python applies USER/n2 endpoint policy; UDP remote peers unavailable from Get-NetUDPEndpoint; USER live clients listing only'} | ConvertTo-Json -Depth 8 -Compress
