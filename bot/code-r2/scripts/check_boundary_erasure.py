#!/usr/bin/env python3
"""Remove capture statements/identity taps in memory; compare exact baseline bytes."""
import argparse,hashlib,json,subprocess,re
from pathlib import Path

def erase(text):
    text=re.sub(r'/\* CAPTURE_ONLY_BEGIN \*/.*?/\* CAPTURE_ONLY_END \*/','',text,flags=re.DOTALL)
    text=''.join(line for line in text.splitlines(keepends=True) if '// CAPTURE_ONLY' not in line)
    pattern=r'(?:MetaBot\.Model\.)?UtilityBoundaryCapture\.Tap(?:Reference|Entity|Inventory|NavQuery|Resolved|ApplyHandle)?\(|CapturePrimarySchema\(|CaptureInvalidTarget\(|CapturePawnRunning\('
    while matches:=list(re.finditer(pattern,text)):
        match=matches[-1];start=match.start();at=match.end();depth=1;quoted=False;escape=False;comma=None;commas=[]
        while at<len(text):
            char=text[at]
            if quoted:
                if escape:escape=False
                elif char=='\\':escape=True
                elif char=='"':quoted=False
            elif char=='"':quoted=True
            elif char=='(':depth+=1
            elif char==')':
                depth-=1
                if depth==0:break
            elif char==',' and depth==1:comma=at;commas.append(at)
            at+=1
        if depth!=0:raise ValueError('Malformed identity capture call')
        cuts=[match.end()-1]+commas+[at];args=[text[cuts[i]+1:cuts[i+1]].strip() for i in range(len(cuts)-1)]
        if match.group()=='CaptureInvalidTarget(':
            if len(args)!=4 or not args[3].startswith('out var '):raise ValueError('Unexpected validity capture shape')
            replacement=args[2]+' is not{IsValid:true} '+args[3][8:]
        elif match.group()=='CapturePawnRunning(':
            if len(args)!=1:raise ValueError('Unexpected pawn predicate capture shape')
            replacement=args[0]+' is{IsValid:true,IsAlive:true}'
        else:replacement=args[-1]
        text=text[:start]+replacement+text[at+1:]
    return text

def main():
    p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,required=True);p.add_argument('--baseline',default='e613ce1');p.add_argument('--output',type=Path);a=p.parse_args()
    changes=subprocess.check_output(['git','-C',str(a.repo),'diff','--name-status',a.baseline,'--','FirstBot'],text=True).splitlines()
    modified=[line.split('\t')[1] for line in changes if line.startswith('M\t')]
    allowed_additions={'FirstBot/LeashingNativeController.Capture.cs','FirstBot/Model/UtilityBoundaryCapture.cs','FirstBot/Model/UtilityBoundaryJournal.cs','FirstBot/Model/UtilityBoundaryScope.cs'}
    if any(not line.startswith('M\t') and not (line.startswith('A\t') and (line.split('\t')[1] in allowed_additions or line.split('\t')[1].startswith('FirstBot/Model/BoundaryRaw/') or line.split('\t')[1] in {'FirstBot/Model/BoundaryShapes.Generated.cs','FirstBot/Model/UtilityBoundaryCapture.Raw.cs'})) for line in changes):
        raise ValueError('Unexpected added/deleted/renamed production file: '+str(changes))
    expected={'FirstBot/LeashingNativeController.cs','FirstBot/LeashingNativeController.HotStove.cs','FirstBot/LeashingNativeController.NativeAim.cs','FirstBot/LeashingNativeController.Delegation.cs','FirstBot/LeashingNativeController.Structures.cs','FirstBot/FirstBot.cs','FirstBot/Perception/Legacy/LegacyNativeFocusReader.cs'}
    if set(modified)!=expected:raise ValueError('Unexpected production diff: '+str(modified))
    rows=[]
    for name in modified:
        baseline=subprocess.check_output(['git','-C',str(a.repo),'show',a.baseline+':'+name]);restored=erase((a.repo/name).read_text()).encode()
        if restored!=baseline:raise ValueError('Erasure mismatch: '+name)
        rows.append(dict(path=name,baselineSHA256=hashlib.sha256(baseline).hexdigest(),erasedSHA256=hashlib.sha256(restored).hexdigest(),equal=True))
    result=dict(verdict='PASS',baseline=a.baseline,files=rows,scope='exact source erasure proof; no claim about runtime frame cost or physical behavior variance')
    if a.output:
        with a.output.open('x') as f:json.dump(result,f,indent=2);f.write('\n')
    print(json.dumps(result))
if __name__=='__main__':main()
