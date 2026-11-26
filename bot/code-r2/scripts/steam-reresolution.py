"""Windows-side exact-name admission. Private cache names are never transported or logged."""
import datetime,ipaddress,json,queue,subprocess,threading,time
from pathlib import Path
HOST='api.steampowered.com'
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def sanitize_cache(cache,allowed,address):
 entries=[];private=set()
 for row in cache.get('allowedEntries',[]):
  name=str(row.get('name','')).rstrip('.').lower()
  if name not in allowed:
   if row.get('address')==address:private.add(name)
   continue
  try:ip=str(ipaddress.ip_address(row['address']))
  except (ValueError,KeyError):continue
  ttl=row.get('ttl');ttl=ttl if isinstance(ttl,(int,float)) else None
  entries.append(dict(name=name,address=ip,ttl=ttl))
 return dict(allowedEntries=entries,nonAllowedNamesMappedIP=int(cache.get('nonAllowedNamesMappedIP',0))+len(private),queryStatus='unavailable' if cache.get('error') or cache.get('queryStatus')=='unavailable' else 'completed')
class WindowsDnsResolver:
 def __init__(self,script,allowed_file,allowed_names):
  self.script=str(script);self.allowed_file=str(allowed_file);self.allowed=set(allowed_names)
 def probe(self,address,timeout=2,host=HOST,attempts=5,fixture=None):
  command=['powershell.exe','-NoProfile','-ExecutionPolicy','Bypass','-File',self.script,'-HostName',host,'-AllowedNamesFile',self.allowed_file,'-Attempts',str(attempts)]
  if address:command+=['-OffendingIP',address]
  if fixture:command+=['-TestFixture',str(fixture)]
  result=subprocess.run(command,text=True,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=timeout)
  if result.returncode:raise RuntimeError('Windows resolver failed; raw errors withheld')
  value=json.loads(result.stdout.lstrip('\ufeff'))
  value['cache']=sanitize_cache(value.get('cache',{}),self.allowed,address)
  return value
 def launch(self,host):return self.probe('',timeout=15,host=host,attempts=1)
class SteamReResolution:
 def __init__(self,resolver=None,probe=None,allowed_names=(HOST,),answer_history=None,run_id=None):
  if resolver is None and probe is None:raise ValueError('Windows-side probe required')
  self.answer_history=answer_history;self.run_id=run_id
  self.resolver=resolver;self.probe=probe;self.allowed=set(allowed_names);self.admitted=set();self.denied=set();self.events=[]
 def admit(self,address,first_seen_utc):
  if address in self.admitted:return True
  if address in self.denied:return False
  event=dict(address=address,port=443,hostname=HOST,firstSeenUTC=first_seen_utc,answers=[],admitted=False,cap=4)
  self.events.append(event)
  def deny(reason):event['reason']=reason;self.denied.add(address);return False
  if len(self.admitted)>=4:return deny('re-resolution admission cap exceeded')
  try:age=(datetime.datetime.now(datetime.timezone.utc)-datetime.datetime.fromisoformat(first_seen_utc.replace('Z','+00:00'))).total_seconds()
  except (ValueError,TypeError):return deny('invalid first-seen timestamp')
  if age<0 or age>=2:return deny('first-seen two-second deadline missed')
  if self.answer_history is not None:
   witness=self.answer_history.witness(self.run_id,address,first_seen_utc)
   if witness:
    self.admitted.add(address);event.update(admitted=True,reason='admitted by bounded same-run allowed-name answer history',history=witness);return True
  deadline=time.monotonic()+2-age
  if self.probe is not None:
   try:result=self.probe(address,timeout=max(0,deadline-time.monotonic()))
   except Exception:return deny('Windows resolution failed or exceeded deadline; raw errors withheld')
   event['answers']=result.get('answers',[])
   if self.answer_history is not None:
    for row in event['answers']:self.answer_history.observe(self.run_id,HOST,row)
   event['cache']=sanitize_cache(result.get('cache',{}),self.allowed,address)
   event['resolver']='Windows Resolve-DnsName and privacy-filtered Get-DnsClientCache'
  else:
   # Injected deterministic provider for pure synthetic tests; no WSL resolver fallback.
   completed=queue.Queue()
   def resolve(index):
    started=utc()
    try:row=dict(index=index,startedUTC=started,addresses=self.resolver(),ttl=None,ttlSource='not exposed by synthetic resolver')
    except Exception:row=dict(index=index,startedUTC=started,addresses=[],error='resolver failed')
    row['completedUTC']=utc();completed.put(row)
   for index in range(5):threading.Thread(target=resolve,args=(index,),daemon=True).start()
   while len(event['answers'])<5:
    try:event['answers'].append(completed.get(timeout=max(0,deadline-time.monotonic())))
    except queue.Empty:break
   event['answers'].sort(key=lambda row:row['index'])
  event['completedUTC']=utc()
  if time.monotonic()>deadline or len(event['answers'])!=5:return deny('five fresh checks incomplete or exceeded two seconds')
  cache_match=any(row['name']==HOST and row['address']==address for row in event.get('cache',{}).get('allowedEntries',[]))
  fresh_match=any(address in row.get('addresses',[]) and not row.get('error') for row in event['answers'])
  if not (cache_match or fresh_match):return deny('exact address absent from allowed Windows cache and fresh answers')
  self.admitted.add(address);event['admitted']=True
  event['reason']='admitted by Windows DNS cache' if cache_match else 'admitted by re-resolution'
  return True
