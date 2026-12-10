# Isolate the test server (bot\server\...\deadworks.exe) from the network.
# Run in an ELEVATED PowerShell:
#   powershell -NoProfile -ExecutionPolicy Bypass -File <this file> apply
#   powershell -NoProfile -ExecutionPolicy Bypass -File <this file> verify
#   powershell -NoProfile -ExecutionPolicy Bypass -File <this file> rollback
param([ValidateSet('apply','verify','rollback')][string]$Mode = 'verify')

$p    = 'C:\users\{username}\source\context\2026.11.24-18.08_deadlock-bot-mod-v1\bot\server\game\bin\win64\deadworks.exe'
$name = 'deadlock-bot-mod: block inbound deadworks.exe'

function Show {
  Get-NetFirewallApplicationFilter | Where-Object Program -eq $p | Get-NetFirewallRule |
    Format-Table DisplayName, Direction, Action, Enabled, Profile -AutoSize
}

$allow = Get-NetFirewallApplicationFilter | Where-Object Program -eq $p | Get-NetFirewallRule | Where-Object Action -eq Allow

switch ($Mode) {
  'apply' {
    $allow | Disable-NetFirewallRule            # disable, not delete: rollback restores them
    if (-not (Get-NetFirewallRule -DisplayName $name -ErrorAction SilentlyContinue)) {
      New-NetFirewallRule -DisplayName $name -Direction Inbound -Program $p -Action Block -Profile Any | Out-Null
    }
    'Applied. Effective rules:'; Show
  }
  'verify'   { Show }
  'rollback' {
    Remove-NetFirewallRule -DisplayName $name -ErrorAction SilentlyContinue
    $allow | Enable-NetFirewallRule
    'Rolled back. Effective rules:'; Show
  }
}
