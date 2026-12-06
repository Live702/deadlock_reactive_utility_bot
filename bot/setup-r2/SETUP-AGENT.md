# Setup agent: build references and how to acquire them (candidate r2)

You are an agent helping a person stand up the pieces this project ran on. **You do not run any acquisition.** `setup-agent.py` only reads and prints; every download, copy and install in its `plan` output is a command for the person to read and run. Do not launch a game, a server or a test run from this file.

## What does NOT work (read first)

1. **The runs need build 6883, and 6883 is not re-downloadable from what is here.** It was a robocopy of the Steam install on 2026-11-28; Steam serves only its current build, and this project never recorded the depot manifest id for 6883. The **live build at handover is whatever `steam.inf` says when you read it** (`setup-agent.py check` reads it); it moves without notice. On the origin machine it went 6890, then 6891, then 6894 within about 30 hours. 6890 and 6891 were passed through by Steam updates and were never stocked or run; 6894 has not been stocked or run either.
2. The plugin refuses native reads on any build other than 6882 and 6883 (a version guard). Its 24 hard-coded struct offsets in `ValveNativeFields.cs` were not re-derived for 6890 or 6891. On a newer build the replica control would run without native reads, or not at all: TESTED: none; SUPPORTED: the guard's own source.
3. Whether the Deadworks overlay the runs used equals the v0.6.5 release zip is NOT established.

## Steps

1. Run `python3 setup-agent.py check`. It lists the tools present or missing, the Deadlock build Steam has installed, and whether the Deadworks zip is already downloaded.
2. Run `python3 setup-agent.py plan`. It prints the acquisition commands. Show them to the person; wait for their go before anything is run.
3. After they run the commands, run `check` again and compare `steam.inf` against `builds.json` (`required` is 6883; `liveAtHandover` is whatever you just read).

## Every tool needed

Windows 10/11 x64 with WSL2; Steam logged in to an account that owns Deadlock (app 1422450, server app 1422460); `robocopy.exe` (built in); Python 3.10+; .NET SDK 10; git; Windows PowerShell; optionally steamcmd. `builds.json` carries the full list with labels.

## Labels

Each fact in `builds.json` is labelled OBSERVED (read from a file on the origin machine on the stated date), DOCUMENTED (an upstream page says it; not executed here) or UNKNOWN. Treat UNKNOWN as unknown.

Files: `builds.json` (references), `setup-agent.py` (read-only check and plan), this file.
