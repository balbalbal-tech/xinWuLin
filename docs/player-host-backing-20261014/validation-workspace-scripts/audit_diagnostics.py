from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent
# Reuse the same read-only portable-PDB/PE parser, with the candidate root as
# document base because diagnostic-only source intentionally lives outside source/.
ns={'__file__':str(R/'audit_pdb.py')};exec((R/'audit_pdb.py').read_text().split('ap=argparse.ArgumentParser()')[0],ns);ns['S']=R
sha=lambda b:hashlib.sha256(b).hexdigest();pairs=[];docs={};copies=[];seen={}
for project in ['MetricBoundaryTrace','CloseRetirementBarrier']:
 for dll in sorted((R/f'diagnostics/{project}/bin/Release/net8.0').glob('*.dll')):
  pdb=dll.with_suffix('.pdb');key=(sha(dll.read_bytes()),sha(pdb.read_bytes()));path=str(dll.relative_to(R))
  if key in seen:copies.append(dict(path=path,sha256=key[0],pdbSha256=key[1],sameBindingAs=seen[key]));continue
  b,ss,rows=ns['pdb_read'](pdb);binding=ns['bind'](dll,b,ss);pairs.append(dict(path=path,sha256=key[0],**binding,documents=[e['path'] for e in rows]));seen[key]=path
  for e in rows:docs[e['path']]=e
assert pairs
out={'note':'Diagnostic executed PE/PDB identities bound read-only to exact retained candidate-relative source bytes; no SDK invocation. Separate from final normal-test suite outputs.','assemblies':pairs,'identicalCopies':copies,'uniqueDocuments':list(docs.values()),'counts':{'uniquePairs':len(pairs),'identicalCopies':len(copies),'physicalPairs':len(pairs)+len(copies),'uniqueDocuments':len(docs)}}
(R/'DIAGNOSTIC_PDB_CLOSURE.json').write_text(json.dumps(out,indent=2)+'\n');print('diagnostic bindings',out['counts'])
