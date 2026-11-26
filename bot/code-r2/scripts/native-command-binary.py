#!/usr/bin/env python3
"""Decode versioned123 copied command rows; no native/SDK calls."""
import math

def finite(v):return isinstance(v,(int,float)) and math.isfinite(v)
def limbs(features,start):
 values=features[start:start+4]
 if len(values)!=4 or any(not finite(x) or x<0 or x>65535 or x!=int(x) for x in values):return None
 return sum(int(x)<<(16*i) for i,x in enumerate(values))
def decode(row):
 if row.get('type')!='parameter' or row.get('reason')!=123:return None
 f=row['features']
 if len(f)<27 or f[24]!=2:return None
 return dict(actor=row['actor'],life=row['life'],tick=row['tick'],time=row['time'],command=limbs(f,18),running=True if f[22]==1 else False if f[22]==0 else None,phase=f[23],yaw=f[4] if finite(f[4]) else None,pitch=f[5] if finite(f[5]) else None,forward=f[1] if f[26]==1 and finite(f[1]) else None,left=f[2] if f[26]==1 and finite(f[2]) else None,masks=[limbs(f,k) for k in [6,10,14]],executor=f[3],pbPresent=f[25]==1,version=2)
