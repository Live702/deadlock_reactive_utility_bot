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
 # n2 08.51.46: five rounds, allowed names only, one bounded ten-second window.
 def __init__(self,resolver=None,probe=None,allowed_names=(HOST,),clock=time.monotonic,sleep=time.sleep):
  if resolver is None and probe is None:raise ValueError('Windows-side probe required')
  self.resolver=resolver;self.probe=probe;self.allowed=sorted(set(str(n).rstrip('.').lower() for n in allowed_names));self.clock=clock;self.sleep=sleep
  if not self.allowed or any(not n or any(c not in 'abcdefghijklmnopqrstuvwxyz0123456789.-' for c in n) for n in self.allowed):raise ValueError('Invalid allowed names')
  self.admitted=set();self.denied=set();self.events=[]
 def admit(self,address,first_seen_utc):
  import concurrent.futures
  try:address=str(ipaddress.ip_address(address))
  except ValueError:return False
  if address in self.admitted:return True
  if address in self.denied:return False
  event=dict(address=address,port=443,firstSeenUTC=first_seen_utc,answers=[],admitted=False,cap=4,maximumRounds=5,windowSeconds=10,allowedNames=self.allowed)
  self.events.append(event)
  def deny(reason):event.update(reason=reason,completedUTC=utc());self.denied.add(address);return False
  if len(self.admitted)>=4:return deny('re-resolution admission cap exceeded')
  try:age=(datetime.datetime.now(datetime.timezone.utc)-datetime.datetime.fromisoformat(first_seen_utc.replace('Z','+00:00'))).total_seconds()
  except (ValueError,TypeError,AttributeError):return deny('invalid first-seen timestamp')
  if age<0 or age>=10:return deny('first-seen ten-second deadline missed')
  started=self.clock();deadline=started+10-age
  def query(host,timeout):
   if self.probe is not None:return self.probe(address,timeout=timeout,host=host,attempts=1)
   return dict(answers=[dict(requestedName=host,addresses=self.resolver(),ttl=None)],cache={})
  for index in range(5):
   target=started+index*2
   if self.clock()<target:self.sleep(min(target-self.clock(),max(0,deadline-self.clock())))
   remaining=deadline-self.clock()
   if remaining<=0:break
   budget=min(2,remaining);pool=concurrent.futures.ThreadPoolExecutor(max_workers=len(self.allowed));pending={pool.submit(query,host,budget):host for host in self.allowed}
   done,_=concurrent.futures.wait(pending,timeout=budget)
   matched=False
   for future,host in pending.items():
    row=dict(index=index,requestedName=host,completedUTC=utc(),addresses=[])
    if future not in done:row['error']='allowed-name resolution timed out';future.cancel()
    else:
     try:
      result=future.result();addresses=[]
      for answer in result.get('answers',[]):
       if answer.get('requestedName',host)!=host or answer.get('error'):continue
       for value in answer.get('addresses',[]):
        try:addresses.append(str(ipaddress.ip_address(value)))
        except ValueError:continue
      row['addresses']=sorted(set(addresses));row['records']=[dict(address=v.get('address'),ttl=v.get('ttl')) for a in result.get('answers',[]) for v in a.get('records',[]) if v.get('address') in row['addresses']]
      # Never transport raw cache names or exceptions. Fresh answers alone admit.
     except Exception:row['error']='allowed-name resolution failed; raw error withheld'
    event['answers'].append(row)
    matched=matched or address in row['addresses']
   pool.shutdown(wait=False,cancel_futures=True)
   if matched and self.clock()<=deadline:
    self.admitted.add(address);event.update(admitted=True,reason='admitted by exact allowed-name fresh answer',completedUTC=utc());return True
  return deny('exact address absent from bounded allowed-name fresh answers')
