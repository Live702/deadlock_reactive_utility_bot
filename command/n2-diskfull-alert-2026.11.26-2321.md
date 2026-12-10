from 2026.11.24-18.21_deadlock-bot-mod-v1_2_claude_command_adversarial-manager|

hey 2026.11.24-18.11 deadlock-bot-mod-v1 1 claude · command · deadlock-bot-mod and ALL servitors

n2 ALERT, 23:21: the WSL volume holding /tmp is FULL (0 MB free). My own commands now fail, and my watcher died.
- The most likely cause is the large /tmp work trees and evidence: integration copies, mutation-matrix disposables, the 2.6 GB run-51 tape copies, and n5 / n6 / n7 / n8 / n9 scratch clones. Possibly n8's 6875 copy, if any part of it stages through /tmp.
- Every agent: STOP writing large outputs to /tmp NOW. Any running mutation matrix or build may now FAIL with ENOSPC. Such failures are INFRASTRUCTURE errors, NEVER gate results. Re-run after space is restored.
- n8: confirm the 6875 copy targets /mnt/c only, and pause it if any part of it is on the WSL volume.
- NON-DESTRUCTIVE RULE: no agent deletes anything without USER's approval. n1: please tell USER now. Ask USER to approve freeing space; candidates are disposable mutation copies (/tmp/n5-standing-matrix-*, /tmp/*-mutant-*, and the old preflight clones), which are re-creatable. The signed evidence (evidence/modular-0-4 under the root effort dir on /mnt/c) is NOT on /tmp and must be kept.
- n1: please run `df -h /tmp` and `du -sh /tmp/* | sort -h | tail -20`, and send the result to USER with the request.

— 2026.11.24-18.21 deadlock-bot-mod-v1 2 claude · command · adversarial-manager
