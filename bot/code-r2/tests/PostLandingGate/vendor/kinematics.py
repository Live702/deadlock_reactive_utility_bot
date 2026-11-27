def facing_motion(ss):
 pairs=[]
 for a,z in zip(ss,ss[1:]):
  dt=z['time']-a['time']
  if a['life']!=z['life'] or not 0<dt<=.5 or a['position'] is None or z['position'] is None:continue
  delta=[z['position'][i]-a['position'][i] for i in [0,1]];length=math.hypot(*delta)
  if length<=1 or a['yaw'] is None or z['yaw'] is None:continue
  direction=math.degrees(math.atan2(delta[1],delta[0]));start=abs(j.wrap(a['yaw']-direction));end=abs(j.wrap(z['yaw']-direction))
  pairs.append(dict(start=a['time'],time=z['time'],tick=z['tick'],life=z['life'],seconds=dt,error=end,errorAtStart=start,displacement=length))
 total=sum(p['seconds'] for p in pairs)
 return dict(movingSegments=len(pairs),movingSeconds=total,meanAbsoluteError=sum(p['error']*p['seconds'] for p in pairs)/total if total else None,backwardsSeconds=sum(p['seconds'] for p in pairs if p['error']>90),backwardsPercent=100*sum(p['seconds'] for p in pairs if p['error']>90)/total if total else None,backwardsBothEndpointPercent=100*sum(p['seconds'] for p in pairs if p['error']>90 and p['errorAtStart']>90)/total if total else None,over135Percent=100*sum(p['seconds'] for p in pairs if p['error']>135)/total if total else None,rows=pairs)

def bounce_candidates(ss):
 # New diagnostic proxy, not a native jump witness or acceptance rule. Same definition all runs.
 out=[];i=0
 while i<len(ss)-2:
  base=ss[i];p=base['position'];end=i+1;peak=p[2];peakidx=i
  while end<len(ss) and 0<ss[end]['time']-base['time']<=2:
   z=ss[end]
   if z['life']!=base['life'] or z['hp']<=0 or ss[end]['time']-ss[end-1]['time']>.5 or math.dist(p[:2],z['position'][:2])>25:break
   if z['position'][2]>peak:peak=z['position'][2];peakidx=end
   if peak-p[2]>=30 and end>peakidx and abs(z['position'][2]-p[2])<=10:
    out.append(dict(start=base['time'],peak=ss[peakidx]['time'],end=z['time'],rise=peak-p[2],maxXY=max(math.dist(p[:2],s['position'][:2]) for s in ss[i:end+1]),life=base['life'],startTick=base['tick'],endTick=z['tick'],classification='vertical out-and-back candidate; native Jump/mantle/knock-up identity UNKNOWN'));i=end;break
   end+=1
  i+=1
 return out
