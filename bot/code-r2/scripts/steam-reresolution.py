"""Narrow, detector-only fresh DNS admission; never changes firewall policy."""
import datetime,queue,socket,threading,time

def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def system_answers():return sorted({item[4][0] for item in socket.getaddrinfo('api.steampowered.com',None)})

class SteamReResolution:
 def __init__(self,resolver=system_answers):
  self.resolver=resolver;self.admitted=set();self.events=[]
 def admit(self,address,first_seen_utc):
  if address in self.admitted:return True
  event=dict(address=address,port=443,hostname='api.steampowered.com',firstSeenUTC=first_seen_utc,answers=[],admitted=False,
   ttl=None,ttlSource='not exposed by resolver API',resolver='socket.getaddrinfo(hostname,None)',cap=4)
  self.events.append(event)
  if len(self.admitted)>=4:event['reason']='re-resolution admission cap exceeded';return False
  try:age=(datetime.datetime.now(datetime.timezone.utc)-datetime.datetime.fromisoformat(first_seen_utc.replace('Z','+00:00'))).total_seconds()
  except (ValueError,TypeError):event['reason']='invalid first-seen timestamp';return False
  if age<0 or age>=2:event['reason']='first-seen two-second deadline missed';return False
  deadline=time.monotonic()+2-age;completed=queue.Queue()
  def resolve(index):
   started=utc()
   try:row=dict(index=index,startedUTC=started,completedUTC=None,addresses=self.resolver(),ttl=None,ttlSource='not exposed by resolver API')
   except Exception as error:row=dict(index=index,startedUTC=started,addresses=[],error=str(error),ttl=None,ttlSource='not exposed by resolver API')
   row['completedUTC']=utc();completed.put(row)
  for index in range(5):threading.Thread(target=resolve,args=(index,),daemon=True).start()
  while len(event['answers'])<5:
   try:event['answers'].append(completed.get(timeout=max(0,deadline-time.monotonic())))
   except queue.Empty:break
  event['answers'].sort(key=lambda row:row['index']);event['completedUTC']=utc()
  in_time=time.monotonic()<=deadline
  match=any(address in row['addresses'] for row in event['answers'])
  valid=in_time and len(event['answers'])==5 and all('error' not in row for row in event['answers'])
  if valid and match:
   self.admitted.add(address);event['admitted']=True;event['reason']='admitted by re-resolution';return True
  event['reason']='fresh exact address absent' if valid else 'five fresh resolutions incomplete, failed or exceeded two seconds'
  return False
