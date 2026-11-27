#!/usr/bin/env python3
"""Diagnostic native outcomes; never turns intent, missing actors or empty sight into credit."""
import argparse,collections,json
from pathlib import Path

def summarize(prefix,until=None):
 path=Path(str(prefix)+'-evidence-completions.jsonl.diagnostics.log')
 rows=[];clocks=[];bad=0
 with path.open(errors='replace') as stream:
  for line in stream:
   tag,_,raw=line.partition(' ')
   if not any(x in tag for x in ('CAMP','RUNE','STRUCTURE_STATE','CLOCK_READBACK','GAME_STATE')):continue
   try:value=json.loads(raw)
   except ValueError:bad+=1;continue
   if tag=='N5_CLOCK_READBACK' and isinstance(value.get('gameTime'),(int,float)):clocks.append(value)
   rows.append((tag,value))
 offset=clocks[-1]['time']-clocks[-1]['gameTime'] if clocks else 0
 def when(v):
  if isinstance(v.get('gameTime'),(int,float)):return v['gameTime']
  return v.get('time',v.get('Time',v.get('tick',0)/64))-offset
 structures={};transitions=collections.Counter();reasons=collections.Counter();last={};attacks=[];deaths=[];clears=[];runes=[];markers=collections.Counter();seen=set();latest=0
 for tag,v in rows:
  time=when(v)
  if until is not None and time>until:continue
  latest=max(latest,time);markers[tag]+=1
  if tag=='N5_STRUCTURE_STATE':structures[v['handle']]=dict(v,observedGameTime=time)
  if tag=='N5_CAMP_TRIP':
   state=v.get('state',{});phase=state.get('Phase',state.get('phase')) if isinstance(state,dict) else state
   phase={0:'Idle',1:'Farming',2:'Returning',3:'Approaching'}.get(phase,phase)
   reason=state.get('Reason',state.get('reason')) if isinstance(state,dict) else v.get('reason')
   key=(v.get('actor'),v.get('life'));edge=(phase,reason)
   if last.get(key)!=edge:transitions[str(phase)]+=1;reasons[str(reason)]+=1;last[key]=edge
   if phase=='Farming':attacks.append(v)
  if tag=='N5_CAMP_MEMBER_DEATH':deaths.append(v)
  if 'CAMP' in tag and ('CLEAR' in tag or 'OUTPUT' in tag):clears.append({'marker':tag,'receipt':v})
  if tag=='N5_RUNE_OWN_BUFF_GAIN' and isinstance(v.get('gained'),int) and v['gained']>0 and v.get('attempts',0)>0:
   key=(v.get('actor'),v.get('life'),v.get('tick'),v.get('pickup'),v.get('gained'))
   if key not in seen:seen.add(key);runes.append(v)
 return dict(schema='n5-native-farming-evidence-v1',prefix=str(prefix),untilGameSeconds=until,throughGameTime=latest,clockOffset=offset,malformedSelectedRecords=bad,markers=dict(markers),structures=list(structures.values()),campStateTransitions=dict(transitions),campTransitionReasons=dict(reasons),farmingStateReceiptCount=len(attacks),ownedMemberDeaths=deaths,nativeCampClearReceipts=clears,runeOwnModifierGains=runes,creditRules={'camp':'Native OnCampCleared proves no living member; last-killer attribution ONLY. Full farming credit requires exact camp/generation, owned active trip and attacks/deaths join. Raw receipts retained for that join.','rune':'Own absent-to-present EXACT modifier during owned selected attempted trip proves delivered buff under n2 bar. Qualified-hit/exact-pickup causality and refresh identity remain separate UNKNOWNs, not extra gates. PRE OnAddModifier, intents, disappearance and old true flags never count.','missing':'No receipt = UNOBSERVED, not proof no native outcome occurred.'})
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--prefix',type=Path,required=True);p.add_argument('--until-game-seconds',type=float);p.add_argument('--output',type=Path,required=True);a=p.parse_args();r=summarize(a.prefix,a.until_game_seconds);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(r,indent=2));print(json.dumps({k:v for k,v in r.items() if k not in ('structures','ownedMemberDeaths','nativeCampClearReceipts','runeOwnModifierGains','creditRules')},indent=2))
