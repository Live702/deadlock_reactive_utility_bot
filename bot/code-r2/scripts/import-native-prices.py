#!/usr/bin/env python3
"""Project the isolated decompiled VData's authored item prices, never engine-effective quotes."""
import argparse,hashlib,json,re
from pathlib import Path
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('--abilities',required=True,type=Path)
p.add_argument('--generic',required=True,type=Path)
a=p.parse_args()
text=a.abilities.read_text();generic=a.generic.read_text()
array=re.search(r'\bm_nItemPricePerTier\s*=\s*\[([^]]+)\]',generic,re.S)
if not array:raise SystemExit('Native tier-price array absent')
prices=[int(v) for v in re.findall(r'\d+',array.group(1))]
starts=list(re.finditer(r'^\t([A-Za-z0-9_]+)\s*=\s*$',text,re.M))
blocks={m.group(1):text[m.end():(starts[i+1].start() if i+1<len(starts) else len(text))] for i,m in enumerate(starts)}
def tier(name,seen=None):
    seen=set() if seen is None else seen
    if name in seen:return None
    seen.add(name);b=blocks.get(name,'')
    found=re.search(r'^\t\tm_iItemTier\s*=\s*"EModTier_(\d+)"',b,re.M)
    if found:return int(found.group(1))
    base=re.search(r'^\t\t_multibase\s*=\s*\[([^]]*)\]',b,re.M|re.S)
    candidates=[]
    if base:
        for parent in re.findall(r'"([A-Za-z0-9_]+)"',base.group(1)):
            value=tier(parent,set(seen))
            if value is not None:candidates.append(value)
    one=set(candidates)
    return one.pop() if len(one)==1 else None
items={}
for name,b in blocks.items():
    if not name.startswith('upgrade_'):continue
    level=tier(name)
    override=re.search(r'^\t\tm_nShopPriceOverride\s*=\s*(-?\d+)',b,re.M)
    cost=int(override.group(1)) if override and int(override.group(1))>0 else prices[level] if level is not None and level<len(prices) else None
    if cost is not None:items[name]={'tier':level,'authoredPrice':cost,'explicitOverride':int(override.group(1)) if override else None}
result={'build':6868,'source':'isolated CRC-checked abilities.vdata and generic_data.vdata (n3 extraction), matching GameTracking e835dad0',
 'abilitiesSHA256':hashlib.sha256(a.abilities.read_bytes()).hexdigest(),'genericSHA256':hashlib.sha256(a.generic.read_bytes()).hexdigest(),
 'scope':'authored VData tier/explicit price only; effective component credits, mode rules and discounts unverified',
 'tierPrices':prices,'items':items}
root=Path(__file__).resolve().parents[1]
(root/'config/native-prices.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({'items':len(items),'tierPrices':prices,'rapidRounds':items.get('upgrade_rapid_rounds')}))
