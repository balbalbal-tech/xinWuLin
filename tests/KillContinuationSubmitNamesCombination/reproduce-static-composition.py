from pathlib import Path
import json,hashlib,difflib
r=Path('/workspace/scratch/82170c2f696a');repo=r/'xinwulin-clean-clone-20261108';out=r/'quest-kill-chain-static-integration-20261110';out.mkdir(exist_ok=False);(out/'final').mkdir();H=lambda x:hashlib.sha256(x.encode()).hexdigest();hp=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
cplan=json.loads((repo/'tests/KillGuideContinuation/apply-plan.json').read_text());splan=json.loads((repo/'tests/KillGuideSubmitStatus/apply-plan.json').read_text());nplan=json.loads((repo/'tests/DefaultKillTargetNames/publication-manifest.json').read_text())['production'];formal={};records={};inputpins={}
def make(base,candidate):
 a=base.splitlines(True);b=candidate.splitlines(True);ans=[]
 for kind,i,j,k,l in difflib.SequenceMatcher(a=a,b=b).get_opcodes():
  if kind=='equal':continue
  before=''.join(a[i:j]);after=''.join(b[k:l])
  # Exact one-line neighbor anchors only for additions. Existing text replacements
  # match complete changed lines exactly, not fuzzy or whitespace-normalized.
  if not before:
   left=a[i-1] if i else '';right=a[j] if j<len(a) else ''
   before=left+right;after=left+after+right
  ans.append({'before':before,'after':after})
 return ans
def apply(current,ops,reverse=False):
 for x in reversed(ops) if reverse else ops:
  old=x['after'] if reverse else x['before'];new=x['before'] if reverse else x['after'];assert old and current.count(old)==1,('not_unique',old[:100],current.count(old));current=current.replace(old,new,1)
 return current
# Derive each step exclusively from its frozen exact baseline and tested candidate.
for stage,plan in [('continuation',cplan),('submit',splan),('names',nplan)]:
 rec=[]
 for item in plan:
  target=item.get('target',item.get('destination'));cand=Path(item.get('candidate',item.get('source')));new=cand.read_text();expected=item.get('sha256');assert hp(cand)==expected;inputpins[str(cand)]=expected
  basehash=item.get('baseSha256',item.get('base_sha256'))
  if stage=='submit':basepath=Path(item['basePath']);base=basepath.read_text()
  elif basehash is not None:
   basepath=repo/target;base=basepath.read_text()
  else:basepath=None;base=''
  assert (H(base) if basehash is not None else None)==basehash,(stage,target)
  if basepath:inputpins[str(basepath)]=hp(basepath)
  if target not in formal:
   f=repo/target;formal[target]=f.read_text() if f.exists() else '';assert (hp(f) if f.exists() else None)==(basehash if stage!='submit' else basehash)
  ops=make(base,new)
  if base=='':ops=[{'before':'','after':new}]
  else:assert apply(base,ops)==new and apply(new,ops,True)==base
  rec.append({'target':target,'tested_base_sha256':basehash,'tested_candidate_sha256':expected,'tested_candidate':str(cand),'hunks':ops})
 records[stage]=rec

def stage_apply(state,stage):
 changes=[]
 for rec in records[stage]:
  target=rec['target'];old=state.get(target,'');ops=rec['hunks'];new=ops[0]['after'] if old=='' and len(ops)==1 and ops[0]['before']=='' else apply(old,ops)
  if old:assert apply(new,ops,True)==old
  state[target]=new;changes.append({'target':target,'actual_base_sha256':H(old) if old else None,'result_sha256':H(new),'matches_original_tested_candidate':H(new)==rec['tested_candidate_sha256']})
 return changes
state=dict(formal);steps=[]
for stage in ['continuation','submit','names']:steps.append({'stage':stage,'changes':stage_apply(state,stage)})
alternate=dict(formal)
for stage in ['names','continuation','submit']:stage_apply(alternate,stage)
assert alternate==state
for name,text in state.items():(out/'final'/Path(name).name).write_text(text)
# All package evidence retained without modification; whitelist text only.
textlists={}
for name in ['KillGuideContinuation','KillGuideSubmitStatus','DefaultKillTargetNames']:
 folder=repo/'tests'/name;files={}
 for p in folder.rglob('*'):
  if not p.is_file():continue
  assert p.suffix.lower() in {'.json','.md','.txt','.diff','.config','.props','.csproj','.godot','.tscn','.cs','.log','.py','.sh'},p
  data=p.read_bytes();assert b'\0' not in data;data.decode('utf-8');files[str(p.relative_to(repo))]=hp(p)
 textlists[name]=files
proof={'kind':'static exact-text composition only; NO compile/runtime/production/Git writes','order':['continuation','submit','names'],'stages':steps,'hunks':records,'final':{name:{'path':str(out/'final'/Path(name).name),'sha256':H(text)} for name,text in state.items()},'reverse_each_step_verified':True,'alternative_order_names_continuation_submit_same_bytes':True,'source_input_pins':inputpins,'text_package_counts':{k:len(v) for k,v in textlists.items()},'total_existing_text_files':sum(map(len,textlists.values())),'requires_new_combined_runtime':['New_DefaultKillClientCoordinator.cs','New_DefaultKillClientView.cs'],'not_runtime_passed':'The two merged final SHA differ from every previously tested full file. Main names Bind remains static; old component claims stay attached to old exact SHA.'}
(out/'composition-proof.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2)+'\n');(out/'exact-text-publication-lists.json').write_text(json.dumps(textlists,indent=2)+'\n');(out/'main-before-to-final.diff').write_text(''.join(''.join(difflib.unified_diff(formal[name].splitlines(True),state[name].splitlines(True),fromfile='a/'+name,tofile='b/'+name)) for name in state));print('FINAL')
for n,s in state.items():print(n,H(s))
print('TEXT_COUNTS',proof['text_package_counts'],'TOTAL',proof['total_existing_text_files']);print('OUTPUT_ALLOCATED',sum(p.stat().st_blocks*512 for p in out.rglob('*') if p.is_file()))
