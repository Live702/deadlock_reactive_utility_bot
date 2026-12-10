$ErrorActionPreference = "Stop"

$RepoPath = "/mnt/c/users/{username}/source/repos/_dev7"

function Start-AgentWindow {
    param(
        [Parameter(Mandatory = $true)]
        [string] $Title,

        [Parameter(Mandatory = $true)]
        [string] $Command
    )

    $bashCommand = "cd '$RepoPath' && $Command"
    $escaped = $bashCommand.Replace("'", "'\''")

    Start-Process powershell.exe -ArgumentList @(
        "-NoExit",
        "-Command",
        "`${Host}.UI.RawUI.WindowTitle = '$Title'; wsl.exe bash -lc '$escaped'"
    )
}

Start-AgentWindow -Title "Claude - headless-model-testing" -Command "claude"
Start-AgentWindow -Title "Codex - headless-model-testing" -Command "codex"

