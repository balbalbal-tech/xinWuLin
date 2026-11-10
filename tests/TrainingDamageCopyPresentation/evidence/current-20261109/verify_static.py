# Prepared static differential check. Does not compile or execute Main.
from pathlib import Path
import hashlib,json,re
base=Path(__file__).resolve().parent
root=Path('/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108')
pins=json.loads((base/'remaining-copy-pins.json').read_text())
results=[]
# Match full ordinary C# quoted tokens. Changes here are ordinary non-interpolated literals.
literals=re.compile(r'"(?:[^"\\]|\\.)*"')
count=0
for path,pin in pins.items():
 old=(root/path).read_text();new=(base/(Path(path).name+'.candidate.txt')).read_text()
 assert hashlib.sha256(old.encode()).hexdigest()==pin['before'],('source_changed',path)
 assert hashlib.sha256(new.encode()).hexdigest()==pin['candidate'],('candidate_changed',path)
 a=list(literals.finditer(old));b=list(literals.finditer(new));assert len(a)==len(b)
 changed=[i for i,(x,y) in enumerate(zip(a,b)) if x.group()!=y.group()]
 assert len(changed)==(2 if path.endswith('New_ConfiguredWorldMain.cs') else 1)
 # Reverse only those complete string-token contents, then require byte-exact original.
 restored=new
 for i in reversed(changed):restored=restored[:b[i].start()]+a[i].group()+restored[b[i].end():]
 assert restored.encode()==old.encode(),('nonliteral_changed',path)
 for i in changed:
  assert all(word not in b[i].group() for word in ['基础25/27','基础25或27','水火棍基础27','水火棍27'])
 count+=len(changed);results.append({'path':path,'changed_literals':len(changed),'all_other_bytes_identical':True})
assert count==4
consumers={'client/UI/New_SourceCareerCreationView.cs':3,'client/UI/New_SourceRoleSelectionView.cs':1,'client/UI/NewConfiguredSourceCharacterView.cs':1}
for path,n in consumers.items():assert (root/path).read_text().count('NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation')==n,(path,n)
print(json.dumps({'four_literal_changes':count,'files':results,'five_real_consumer_references':consumers,'scope':'static bytes only; Main not executed'},ensure_ascii=False,indent=2))
