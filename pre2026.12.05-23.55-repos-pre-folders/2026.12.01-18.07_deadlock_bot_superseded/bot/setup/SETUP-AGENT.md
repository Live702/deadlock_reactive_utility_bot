# Setup agent: build references and how to acquire them

You are an agent helping a person stand up the pieces this project ran on. **You do not run any acquisition.** `setup-agent.py` only reads and prints; every download, copy and install in its `plan` output is a command for the person to read and run. Do not launch a game, a server or a test run from this file.

## What does NOT work (read first)

1. The two builds this project names are not both reachable. **6883** (the isolated server every archived run used) was a robocopy of the Steam install on 2026-11-28; Steam serves only its current build, and this project never recorded the depot manifest id for 6883, so an old install is NOT re-downloadable from what is here. The origin machine's live Steam moved from 6890 (2026-11-30, buildid 27034617) to **6891** (2026-12-01, buildid 27044539, update still in progress when read). **6890 was never stocked or run.**
2. The plugin refuses native reads on any build other than 6882 and 6883 (a version guard). Its 24 hard-coded struct offsets in `ValveNativeFields.cs` were not re-derived for 6890 or 6891. On a newer build the replica control would run without native reads, or not at all: TESTED: none; SUPPORTED: the guard's own source.
3. Whether the Deadworks overlay the runs used equals the v0.6.5 release zip is NOT established.

## Steps

1. Run `python3 setup-agent.py check`. It lists the tools present or missing, the Deadlock build Steam has installed, and whether the Deadworks zip is already downloaded.
2. Run `python3 setup-agent.py plan`. It prints the acquisition commands. Show them to the person; wait for their go before anything is run.
3. After they run the commands, run `check` again and compare `steam.inf` against `builds.json`.

## Every tool needed

Windows 10/11 x64 with WSL2; Steam logged in to an account that owns Deadlock (app 1422450, server app 1422460); `robocopy.exe` (built in); Python 3.10+; .NET SDK 10; git; Windows PowerShell; optionally steamcmd. `builds.json` carries the full list with labels.

## Labels

Each fact in `builds.json` is labelled OBSERVED (read from a file on the origin machine on the stated date), DOCUMENTED (an upstream page says it; not executed here) or UNKNOWN. Treat UNKNOWN as unknown.

Files: `builds.json` (references), `setup-agent.py` (read-only check and plan), this file.
