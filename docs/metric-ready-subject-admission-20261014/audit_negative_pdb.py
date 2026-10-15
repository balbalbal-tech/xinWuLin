from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent;S=R/'source';code=(R/'audit_pdb.py').read_text().split('\nap=argparse')[0]
code=code.replace('b=p.read_bytes(); return', 'b=OVERRIDES.get(p,p).read_bytes(); return').replace('source=path.read_bytes();assert','source=OVERRIDES.get(path,path).read_bytes();assert')
assert 'OVERRIDES.get(path,path)' in code
all_results=[]
for record in json.loads((R/'NEGATIVE_RUNS.json').read_text()):
 name=record['name'];folder=R/'negative'/name/'bin';overrides={S/'server-business/Online/BusinessServer.MobileBootstrap.cs':R/'negative'/name/'BusinessServer.MobileBootstrap.cs'}
 ns={'__file__':str(R/'audit_pdb.py'),'OVERRIDES':overrides};exec(compile(code,str(R/'audit_pdb.py'),'exec'),ns)
 pairs=[];docs={}
 for dll in sorted(folder.glob('*.dll')):
  pdb=dll.with_suffix('.pdb');b,ss,entries=ns['pdb_read'](pdb);binding=ns['bind'](dll,b,ss)
  pairs.append({'path':str(dll.relative_to(R)),'sha256':hashlib.sha256(dll.read_bytes()).hexdigest(),**binding})
  for d in entries:
   if d['path'] in docs:assert docs[d['path']]==d
   docs[d['path']]=d
 all_results.append({'name':name,'mutantSourceOverride':{str(k.relative_to(S)):str(v.relative_to(R)) for k,v in overrides.items()},'pairs':pairs,'documents':list(docs.values())})
 print(name,'PDB pairs',len(pairs),'actual documents',len(docs))
(R/'NEGATIVE_PDB_CLOSURE.json').write_text(json.dumps(all_results,indent=2)+'\n')
