"""Conditional source/self-loop witness, not execution of original loader."""
from pathlib import Path
import csv,hashlib,json
r=Path(__file__).resolve().parents[3]
b=(r/'config/runtime-skill-sources/native/skills.txt').read_bytes()
assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()=='965d2b04a914b5aa486dfa7ddb920beb4487b56d'
rows=list(csv.DictReader(b.decode('gbk').splitlines(),delimiter='\t'))
fields=('SubSkill1ID','SubSkill2ID','NextSkillID','FollowingSkillID')
assert len([x for x in rows if x.get('ID')=='695'])==1
refs=[(x.get('ID'),k,x[k]) for x in rows for k in fields if x.get(k,'').strip() and int(x[k])==695]
assert not refs
# Given the reached row-write stage started without a differing pre-existing entry,
# no source field can overwrite the self mapping. Model only this self-loop.
m={695:695};path=[695];n=m[path[-1]]
assert path.index(n)==0 and path[-1]==n
sort_called=path[-1]!=n
assert not sort_called
m[695]=path[-1]
assert m[695]==695
print(json.dumps({'status':'PASS','source_blob':'965d2b04a914b5aa486dfa7ddb920beb4487b56d','incoming_numeric_695_references':refs,'path':path,'next':n,'sort_called':sort_called,'final_key':m[695],'conditions':['695 source row reaches row-write stage','no differing initial mapping or other writer','normal completion of map/vector operations'],'not_proven':'complete loader admission, all-key sorting, live NPC activation'},indent=2))
