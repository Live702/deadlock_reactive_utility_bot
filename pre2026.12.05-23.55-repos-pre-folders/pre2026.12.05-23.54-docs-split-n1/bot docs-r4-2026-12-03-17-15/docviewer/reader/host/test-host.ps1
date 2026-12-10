# Launches wtts-host.bat the way Edge does (cmd /d /s /c) and checks the framed messages pass through
# cmd.exe and wsl.exe intact: ping, start, one long synthesis whose parts must decode to a WAV of the
# announced size, then close the port.
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$bat = Join-Path $here 'wtts-host.bat'

$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = 'cmd.exe'
$psi.Arguments = "/d /s /c `"`"$bat`" chrome-extension://test/`""
$psi.UseShellExecute = $false
$psi.RedirectStandardInput = $true
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$p = [System.Diagnostics.Process]::Start($psi)
$in = $p.StandardInput.BaseStream
$out = $p.StandardOutput.BaseStream

function Send($obj) {
  $b = [System.Text.Encoding]::UTF8.GetBytes(($obj | ConvertTo-Json -Compress))
  $in.Write([BitConverter]::GetBytes([uint32]$b.Length), 0, 4)
  $in.Write($b, 0, $b.Length)
  $in.Flush()
}
function ReadExact($n) {
  $buf = New-Object byte[] $n; $got = 0
  while ($got -lt $n) { $r = $out.Read($buf, $got, $n - $got); if ($r -le 0) { throw "host closed after $got of $n bytes" }; $got += $r }
  return ,$buf
}
function Recv() {
  $n = [BitConverter]::ToUInt32((ReadExact 4), 0)
  if ($n -ge 1MB) { throw "message of $n bytes crosses the 1 MB cap" }
  return [System.Text.Encoding]::UTF8.GetString((ReadExact $n)) | ConvertFrom-Json
}

Send @{ type = 'ping' }
"ping -> " + (Recv).type
$t = Get-Date
Send @{ type = 'start'; voice = 'af_heart'; device = 'auto' }
do { $m = Recv; "status -> $($m.status) $($m.detail)" } while ($m.status -ne 'ready' -and $m.status -ne 'error')
"start took {0:N1} s" -f ((Get-Date) - $t).TotalSeconds
$text = (1..12 | ForEach-Object { "Windows path test sentence $_ for the Edge bridge, long enough to need more than one part." }) -join ' '
Send @{ type = 'synth'; id = 7; text = "$text $(Get-Date -Format o)"; speed = 1.3; priority = 'current' }
do { $m = Recv } while ($m.type -ne 'done')
if (-not $m.ok) { throw "synth failed: $($m.error)" }
$sb = New-Object System.Text.StringBuilder
for ($i = 0; $i -lt $m.parts; $i++) { [void]$sb.Append((Recv).data) }
$bytes = [Convert]::FromBase64String($sb.ToString())
$riff = [System.Text.Encoding]::ASCII.GetString($bytes, 0, 4)
$declared = [BitConverter]::ToUInt32($bytes, 4) + 8
"synth -> $($bytes.Length) bytes in $($m.parts) parts, header $riff, RIFF size $declared, $($m.words.Count) words, $($m.duration) s"
if ($riff -ne 'RIFF' -or $declared -ne $bytes.Length) { throw 'audio altered in transit' }
$in.Close()
if (-not $p.WaitForExit(20000)) { $p.Kill(); throw 'host did not exit after the port closed' }
"host exited $($p.ExitCode)"
