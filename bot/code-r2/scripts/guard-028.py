#!/usr/bin/env python3
"""Static denylist over NEW C# lines vs ca409b1, including untracked files.

Checks source text; does not claim a native/runtime audit or formal verification.
"""
import json
from pathlib import Path
import re
import subprocess

FORBIDDEN=re.compile(r'\b(?:Kill|Hurt|SetHealth|SetMaxHealth|SetEnemy|SetCurrency|AddCurrency|GiveGold|SetGold)\s*\(|\.\s*(?:Health|MaxHealth|Position|Currency|Gold|m_iHealth|m_iCurrency|m_iGold)\s*(?:\+=|-=|=(?!=))|\bAiEnabled\s*=\s*true\b|\bSetAiEnabled\s*\(\s*true\b|\b(?:Invoke|GetMethod|DllImport|LibraryImport)\s*\(',re.I)


def scan(text):
    # Strings/comments are intentionally scanned too: conservative failures.
    return [dict(line=n,text=line.strip()) for n,line in enumerate(text.splitlines(),1) if FORBIDDEN.search(line)]


def guard(root):
    root=Path(root)
    changed=subprocess.check_output(['git','-C',str(root),'diff','--unified=0','ca409b1','--','FirstBot','Checks','Combat028Checks','WorkerChecks'],text=True)
    added='\n'.join(line[1:] for line in changed.splitlines() if line.startswith('+') and not line.startswith('+++'))
    findings=scan(added)
    files=subprocess.check_output(['git','-C',str(root),'ls-files','--others','--exclude-standard'],text=True).splitlines()
    for name in files:
        if name.endswith('.cs'):
            findings.extend(dict(path=name,**f) for f in scan((root/name).read_text()))
    return dict(staticPass=not findings,failures=findings,runtimeProof=False,
                scope='new C# source denylist against ca409b1; no native behavior proof')


if __name__=='__main__':
    result=guard(Path(__file__).resolve().parents[1]);print(json.dumps(result,indent=2));raise SystemExit(not result['staticPass'])
