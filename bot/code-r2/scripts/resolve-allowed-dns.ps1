param(
 [Parameter(Mandatory=$true)][string]$HostName,
 [Parameter(Mandatory=$true)][string]$AllowedNamesFile,
 [int]$Attempts=1,
 [string]$OffendingIP='',
 [string]$TestFixture=''
)
$ErrorActionPreference='Stop'
$dnsParsedNames=Get-Content -LiteralPath $AllowedNamesFile -Raw | ConvertFrom-Json
$dnsAllowed=@($dnsParsedNames | ForEach-Object {[string]$_})
if($HostName -notmatch '^[a-zA-Z0-9.-]+$' -or ($dnsAllowed -notcontains $HostName -and $HostName -ne 'api.deadworks.net')){throw 'Hostname outside fixed resolver scope'}
if($Attempts -notin @(1,5)){throw 'Unsupported resolver attempt count'}
$dnsFixture=$null
if($TestFixture){$dnsFixture=Get-Content -LiteralPath $TestFixture -Raw | ConvertFrom-Json}
function Read-DnsTTL($row){
 $value=$row.TTL
 if($null -eq $value){$value=$row.TimeToLive}
 if($value -is [TimeSpan]){return $value.TotalSeconds}
 if($null -ne $value){try{return [double]$value}catch{return $null}}
 return $null
}
function Read-CacheName($row){
 foreach($key in @('Name','RecordName','Entry')){
  $value=[string]$row.$key
  if($value){return $value.TrimEnd('.').ToLowerInvariant()}
 }
 return ''
}
$dnsAnswers=@()
for($dnsIndex=0;$dnsIndex -lt $Attempts;$dnsIndex++){
 $dnsStarted=[DateTime]::UtcNow.ToString('o')
 $dnsRecords=@();$dnsError=$null
 try{
  $dnsRawAnswers=if($null -ne $dnsFixture){@($dnsFixture.answers)}else{@(Resolve-DnsName -Name $HostName -ErrorAction Stop)}
  foreach($row in $dnsRawAnswers){
   $dnsAddress=[string]$row.IPAddress
   $dnsParsed=$null
   if($dnsAddress -and [Net.IPAddress]::TryParse($dnsAddress,[ref]$dnsParsed)){
    $dnsRecords+=@{address=$dnsParsed.ToString();ttl=(Read-DnsTTL $row)}
   }
  }
 }catch{$dnsError='Windows DNS lookup failed'}
 $dnsAnswers+=@{index=$dnsIndex;requestedName=$HostName;startedUTC=$dnsStarted;completedUTC=[DateTime]::UtcNow.ToString('o');addresses=@($dnsRecords | ForEach-Object {$_.address} | Sort-Object -Unique);records=$dnsRecords;error=$dnsError}
}
$dnsCacheRows=@();$dnsCacheError=$null
if($OffendingIP){
 try{
  if($null -ne $dnsFixture){$dnsCacheRows=@($dnsFixture.cacheRows)}
  else{
   foreach($dnsName in $dnsAllowed){$dnsCacheRows+=@(Get-DnsClientCache -Entry $dnsName -ErrorAction SilentlyContinue)}
   # Filter inside PowerShell. Raw cache objects and non-allowed names NEVER leave this process.
   $dnsCacheRows+=@(Get-DnsClientCache -ErrorAction Stop | Where-Object {[string]$_.Data -eq $OffendingIP})
  }
 }catch{$dnsCacheError='Windows DNS cache query unavailable'}
}
$dnsSafeCache=@();$dnsNonAllowed=New-Object 'System.Collections.Generic.HashSet[string]'
$dnsSeen=New-Object 'System.Collections.Generic.HashSet[string]'
foreach($row in $dnsCacheRows){
 $dnsName=Read-CacheName $row
 $dnsData=[string]$row.Data;$dnsParsed=$null
 if(-not [Net.IPAddress]::TryParse($dnsData,[ref]$dnsParsed)){continue}
 if($dnsAllowed -contains $dnsName){
  $dnsKey=$dnsName+'|'+$dnsParsed.ToString()
  if($dnsSeen.Add($dnsKey)){$dnsSafeCache+=@{name=$dnsName;address=$dnsParsed.ToString();ttl=(Read-DnsTTL $row)}}
 }elseif($dnsData -eq $OffendingIP){[void]$dnsNonAllowed.Add($dnsName)}
}
$dnsResult=@{host=$HostName;answers=$dnsAnswers;cache=@{allowedEntries=$dnsSafeCache;nonAllowedNamesMappedIP=$dnsNonAllowed.Count;error=$dnsCacheError};completedUTC=[DateTime]::UtcNow.ToString('o');resolver='Windows Resolve-DnsName; privacy-filtered Get-DnsClientCache'}
$dnsResult | ConvertTo-Json -Depth 8 -Compress
