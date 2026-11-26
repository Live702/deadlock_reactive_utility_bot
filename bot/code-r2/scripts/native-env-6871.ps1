param([Parameter(Mandatory=$true)][string]$ExpectedExecutable,[Parameter(Mandatory=$true)][string]$PlanPath,[Parameter(Mandatory=$true)][string]$ProofPath)
$ErrorActionPreference='Stop'
$demoPlan=Get-Content -LiteralPath $PlanPath -Raw | ConvertFrom-Json
if(![String]::Equals($ExpectedExecutable,[string]$demoPlan.executable,[StringComparison]::OrdinalIgnoreCase)){throw 'Demo executable differs from plan'}
if([IO.Path]::GetFileName($ExpectedExecutable) -ne 'deadworks.exe'){throw 'Only isolated server is allowed'}
# Process environment ONLY. No user/machine environment or registry changes.
foreach($demoEntry in @(Get-ChildItem Env: | Where-Object {$_.Name -like 'N5_*'})){Remove-Item -LiteralPath ('Env:'+ $demoEntry.Name)}
foreach($demoProperty in $demoPlan.n5.PSObject.Properties){Set-Item -LiteralPath ('Env:'+ $demoProperty.Name) -Value ([string]$demoProperty.Value)}
$env:WSLENV=[string]$demoPlan.wslenv
# Process-local host diagnostics only; never SetEnvironmentVariable on User/Machine.
foreach($entry in @(Get-ChildItem Env: | Where-Object {$_.Name -like 'COREHOST_*'})){Remove-Item -LiteralPath ('Env:'+ $entry.Name)}
$hostKeys=@('COREHOST_TRACE','COREHOST_TRACEFILE','COREHOST_TRACE_VERBOSITY')
$hostValues=[ordered]@{}
if($demoPlan.corehostTrace){
    $props=@($demoPlan.corehostTrace.PSObject.Properties)
    if($props.Count -ne 0 -and $props.Count -ne 3){throw 'Invalid COREHOST trace key count'}
    foreach($property in $props){
        if($property.Name -notin $hostKeys){throw 'Unexpected COREHOST trace key'}
        $hostValues[$property.Name]=[string]$property.Value
    }
    if($props.Count -eq 3){
        if($hostValues.COREHOST_TRACE -cne '1' -or $hostValues.COREHOST_TRACE_VERBOSITY -cne '4' -or ![IO.Path]::IsPathRooted($hostValues.COREHOST_TRACEFILE)){throw 'Invalid COREHOST trace values'}
        foreach($key in $hostKeys){Set-Item -LiteralPath ('Env:'+ $key) -Value $hostValues[$key]}
    }
}
$actualN5=[ordered]@{}
foreach($demoEntry in @(Get-ChildItem Env: | Where-Object {$_.Name -like 'N5_*'} | Sort-Object Name)){$actualN5[$demoEntry.Name]=$demoEntry.Value}
if($actualN5.Count -ne @($demoPlan.n5.PSObject.Properties).Count){throw 'Unexpected native N5 environment key'}
foreach($demoProperty in $demoPlan.n5.PSObject.Properties){if($actualN5[$demoProperty.Name] -cne [string]$demoProperty.Value){throw ('Native environment mismatch: '+$demoProperty.Name)}}
[ordered]@{utc=[DateTime]::UtcNow.ToString('o');n5=$actualN5;corehostTrace=$hostValues;wslenv=$env:WSLENV;scope='exact child-process environment; all inherited N5 removed; no permanent environment change'} | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $ProofPath -Encoding UTF8
$demoArguments=@($demoPlan.arguments | ForEach-Object {[string]$_})
# Native stderr is evidence, not a reason for PowerShell to orphan the server.
$ErrorActionPreference='Continue'
& $ExpectedExecutable @demoArguments
exit $LASTEXITCODE
