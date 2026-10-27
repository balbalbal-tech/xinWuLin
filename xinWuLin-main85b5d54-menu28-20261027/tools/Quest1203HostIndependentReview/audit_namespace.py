from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;r=p.parent;checks=[]
for old,new,replace in [('new-world-quest1203-aggregate-20261026/store','new-world-quest1203-aggregate-namespaced-20261026/store',('XinWuLin.NewWorldCombat.Persistence','XinWuLin.NewWorldGuide1203.Aggregate')),('new-world-quest1203-authority-adapter-20261026/src','new-world-quest1203-authority-namespaced-20261026/src',('XinWuLin.NewWorldCombat.Persistence','XinWuLin.NewWorldGuide1203.Aggregate'))]:
 for f in sorted((r/old).glob('*.cs')):
  n=r/new/f.name;ok=f.read_text().replace(*replace)==n.read_text();assert ok,f.name;checks.append({'old':str(f.relative_to(r)),'new':str(n.relative_to(r)),'onlyNamespaceChanged':ok,'oldSha256':hashlib.sha256(f.read_bytes()).hexdigest(),'newSha256':hashlib.sha256(n.read_bytes()).hexdigest()})
out={'status':'PASS','productionSourceFiles':len(checks),'checks':checks,'scope':'independent exact source normalization, not an assertion based on implementer report'};(p/'namespace-review.json').write_text(json.dumps(out,indent=2)+'\n');print('PASS',len(checks))
