from pathlib import Path
import hashlib,json
T=Path(__file__).resolve().parents[1];files=[]
for folder in ['overlay','source','scripts','evidence','tests']:
 for p in sorted((T/folder).rglob('*')):
  if p.is_file() and not any(x in ['bin','obj','__pycache__'] for x in p.relative_to(T).parts):files.append(p)
files+=[T/'README.md',T/'compile/baseline-pins.json',T/'compile/actual-compile-inputs.txt',T/'compile/actual-reference-inputs.txt',T/'compile/actual-resource-inputs.txt']
entries=[{'path':str(p.relative_to(T)),'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in files]
manifest={'status':'isolated_compiled_adapter_not_enabled_in_frozen_runtime','originalCombatRestored':False,'sourceMotionOnly':True,'engineRunByLane':False,'entries':entries,'totalBytes':sum(e['bytes'] for e in entries)}
p=T/'manifest.json';p.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n');print(len(entries),manifest['totalBytes'],hashlib.sha256(p.read_bytes()).hexdigest())
