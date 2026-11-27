"""Build-time protocol/selector/vector pins; no automatic hash acceptance."""
from pathlib import Path
import hashlib,json,re
here=Path(__file__).resolve().parent;root=here.parents[2]
spec=root/'schemas/lr-v1-codec-v1.contract.json'
expected=re.search(r'ContractSHA256="([a-f0-9]{64})"',(here/'LrImporter.cs').read_text()).group(1)
def check(path,wanted):
 if hashlib.sha256(path.read_bytes()).hexdigest()!=wanted:raise SystemExit('UNREVIEWED LR-V1 PIN DRIFT: '+str(path.relative_to(root)))
check(spec,expected);contract=json.loads(spec.read_text())
check(here/'Pinned/RawPlanSelector.cs',contract['selector']['sourceSHA256'])
check(root/contract['sharedFrameVectors']['file'],contract['sharedFrameVectors']['sha256'])
print('Verified lr-v1 contract, exact selector and shared640-frame pins')
