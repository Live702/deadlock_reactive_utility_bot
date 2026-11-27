from pathlib import Path
import json,xml.etree.ElementTree as ET
r=Path(__file__).resolve().parents[2]
for path in (r/'FirstBot/Decision').rglob('*.cs'):
 text=path.read_text();assert 'PerceptionRange' not in text and 'Bot.Perception' not in text,path
project=ET.parse(r/'DecisionChecks/DecisionChecks.csproj');refs=[x.attrib['Include'] for x in project.iter('ProjectReference')]
assert refs==['../src/Contracts/Contracts.csproj'],refs
info=json.loads((r/'DecisionChecks/bin/Release/net10.0/DecisionChecks.deps.json').read_text())
assert not any(name.startswith(('Bot.Perception/','Bot.Host/','Deadworks')) for name in info['libraries']),info['libraries']
print(json.dumps({'verdict':'PASS','DecisionReferences':refs,'hostOrPerceptionDependency':False,'scope':'actual Decision source + built DecisionChecks dependency graph'}))
