#!/usr/bin/env python3
"""Parse lane_marker_path pathnodes from n8's decoded default_ents.vents (whose source lump is byte-identical to 6883's) into a
static table; resample per n8 17:49 (mirrors ValveLanePathResampler in float32). Read-only."""
import json,math,re,struct,sys
def f32(x):return struct.unpack('<f',struct.pack('<f',x))[0]
def parse(path):
    txt=open(path,encoding='utf-8',errors='replace').read()
    blocks=re.split(r'\n====\d+====\n',txt);out=[]
    for b in blocks:
        if '"lane_marker_path"' not in b:continue
        kv=lambda k:re.search(r'^'+k+r'\s+(.*)$',b,re.M).group(1).strip()
        vec=lambda k:[float(x) for x in kv(k).strip('[] ').split(',')]
        m=re.search(r'^pathnodes\s+"""\s*(\[.*?\])\s*"""',b,re.M|re.S)
        nums=[float(x) for x in re.findall(r'-?\d+(?:\.\d+)?(?:e-?\d+)?',m.group(1))]
        assert len(nums)%9==0,len(nums)
        nodes=[{'position':nums[i:i+3],'inTangent':nums[i+3:i+6],'outTangent':nums[i+6:i+9]} for i in range(0,len(nums),9)]
        out.append({'lane':int(kv('lanenum').strip('"')),'path':int(kv('laneslot').strip('"')),'hammerUniqueId':kv('hammeruniqueid').strip('"'),
                    'origin':vec('origin'),'angles':vec('angles'),'scales':vec('scales'),'nodes':nodes})
    return out
def add(a,b):return [f32(a[i]+b[i]) for i in range(3)]
def bez(a,b,c,d,t):
    u=f32(1-t);return [f32(u*u*u*a[i]+3*u*u*t*b[i]+3*u*t*t*c[i]+t*t*t*d[i]) for i in range(3)]
def seg(n,i):return n[i]['position'],add(n[i]['position'],n[i]['outTangent']),add(n[i+1]['position'],n[i+1]['inTangent']),n[i+1]['position']
def dist(p,q):return f32(math.sqrt(sum((p[i]-q[i])**2 for i in range(3))))
def seglen(n,i):
    """n8 19:48 (0x2608740): ADAPTIVE length, float32, power-basis cubic; k = 2, 4, ... 128 points; stop when
    |L_k - L_prev| / L_k < 0.01 (the first pass compares with 0); after the 128-point pass return that L."""
    A,B,C,D=seg(n,i)
    a=A;b=[f32(3*(B[j]-A[j])) for j in range(3)];c=[f32(3*(A[j]-2*B[j]+C[j])) for j in range(3)];d=[f32(-A[j]+3*B[j]-3*C[j]+D[j]) for j in range(3)]
    ev=lambda t:[f32(a[j]+t*f32(b[j]+t*f32(c[j]+t*d[j]))) for j in range(3)]
    k=2;prev=0.0
    while True:
        dt=f32(1/(k-1));L=0.0;q=ev(0.0)
        for s in range(1,k):
            r=ev(f32(s*dt));L=f32(L+dist(q,r));q=r
        if L>0 and abs(L-prev)/L<0.01:return L
        prev=L;k*=2
        if k>128:return L
def resample(e,spacing=150.0):
    n=e['nodes']
    if len(n)<=1:return []
    lens=[seglen(n,i) for i in range(len(n)-1)];L=f32(sum(lens))
    k=[];c=0.0
    for l in lens:k.append(c/L);c+=l
    k.append(1.0)
    cnt=math.ceil(L/spacing)
    def sample(t):
        i=0
        while i+1<len(k)-1 and not(t<k[i+1]):i+=1
        span=k[i+1]-k[i];u=min(max((t-k[i])/span,0),1) if span>0 else 0
        return bez(*seg(n,i),u)
    o,a,s=e['origin'],e['angles'],e['scales'][0]
    assert a==[0.0,0.0,0.0] and e['scales']==[1.0,1.0,1.0],'rotation/scale not exercised'
    w=lambda p:[f32(o[i]+s*p[i]) for i in range(3)]
    # n8 19:28: node 0, t = i/n for i = 1..n-2, then the last node (N = n).
    pts=[w(n[0]['position'])]+[w(sample(f32(i/cnt))) for i in range(1,cnt-1)]+[w(n[-1]['position'])]
    return pts,L,cnt
if __name__=='__main__':
    ents=parse(sys.argv[1]);meta=json.loads(sys.argv[2])
    for e in ents:
        pts,L,cnt=resample(e);e['length']=L;e['n']=cnt;e['resampled']=pts
    json.dump({'provenance':meta,'paths':ents},open(sys.argv[3],'w'),indent=1)
    for e in ents:print(e['lane'],e['path'],len(e['nodes']),'nodes L=%.1f n=%d'%(e['length'],e['n']),e['origin'])
