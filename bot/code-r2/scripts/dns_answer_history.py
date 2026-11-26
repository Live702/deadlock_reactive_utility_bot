"""Offline-reviewed candidate: bounded same-run DNS-answer authority; never queries DNS."""
import datetime,ipaddress,re

def seconds(value):
    if isinstance(value,(int,float)):raise ValueError('UTC timestamp required')
    stamp=datetime.datetime.fromisoformat(value.replace('Z','+00:00'))
    if stamp.tzinfo is None:raise ValueError('UTC offset required')
    return stamp.timestamp()

class AnswerHistory:
    # Engineering bounds for n2 review, not DNS TTL semantics or deployed policy.
    def __init__(self,run_id,allowed_names,started_utc,max_age_seconds=120,max_entries=128,max_per_name=32):
        if not run_id:raise ValueError('run id required')
        names=frozenset(str(n).rstrip('.').lower() for n in allowed_names)
        if not names or len(names)>32 or any(not re.fullmatch(r'[a-z0-9.-]+',n) for n in names):raise ValueError('invalid fixed name set')
        if not(0<max_age_seconds<=120 and 0<max_entries<=128 and 0<max_per_name<=32):raise ValueError('history bounds exceeded')
        self.run_id=run_id;self.allowed=names;self.start=seconds(started_utc);self.max_age=max_age_seconds;self.max_entries=max_entries;self.per_name=max_per_name;self.entries={};self.closed=False
    def observe(self,run_id,name,answer):
        name=str(name).rstrip('.').lower()
        if self.closed or run_id!=self.run_id or name not in self.allowed:return 0
        if answer.get('requestedName',name)!=name or answer.get('error'):return 0
        try:t=seconds(answer['completedUTC'])
        except (KeyError,TypeError,ValueError):return 0
        if t<self.start:return 0
        # Never evict valid entries merely to make space. Exhaustion is fail closed.
        self.entries={k:v for k,v in self.entries.items() if t-v<self.max_age}
        count=0
        for raw in answer.get('addresses',[]):
            if not isinstance(raw,str):continue
            try:ip=ipaddress.ip_address(raw)
            except ValueError:continue
            if ip.is_loopback or ip.is_multicast or ip.is_unspecified or ip.is_link_local:continue
            key=(name,str(ip))
            if key not in self.entries and (len(self.entries)>=self.max_entries or sum(k[0]==name for k in self.entries)>=self.per_name):continue
            self.entries[key]=max(t,self.entries.get(key,t));count+=1
        return count
    def witness(self,run_id,address,decision_utc):
        if self.closed or run_id!=self.run_id:return None
        try:address=str(ipaddress.ip_address(address));now=seconds(decision_utc)
        except (ValueError,TypeError):return None
        hits=[dict(name=n,address=ip,ageSeconds=now-t,observedUnixSeconds=t) for (n,ip),t in self.entries.items() if n=='api.steampowered.com' and ip==address and self.start<=t<=now and now-t<self.max_age]
        return dict(runId=self.run_id,authority='exact fresh answer in THIS run',maxAgeSeconds=self.max_age,witnesses=hits) if hits else None
    def authorize_endpoint(self,run_id,row,decision_utc,owned_pid,listener_ports=()):
        # Mirrors the runtime callback preconditions; history never overrides them.
        if owned_pid is None or row.get('OwningProcess')!=owned_pid or row.get('StateCode')!=5 or row.get('RemotePort')!=443:return None
        if row.get('LocalPort') in set(listener_ports)|{27067,27068,29000}:return None
        return self.witness(run_id,row.get('RemoteAddress'),decision_utc)
    def close(self):self.entries.clear();self.closed=True
