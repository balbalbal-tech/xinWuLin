from pathlib import Path
import hashlib,json,os,shutil,sys
stage=Path(sys.argv[1]);phase=sys.argv[2];here=Path(__file__).parent
receipt=json.loads((stage/'receipt.json').read_text());base=Path(receipt['immutableBase'])
def digest(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
assert {str(p.relative_to(base)):digest(p) for p in base.rglob('*') if p.is_file()}==receipt['immutableBaseFiles'],'immutable base changed'
if phase!='prepared':
 for target in (base/'assemblies').glob('*.dll'):
  output=stage/'.godot/mono/temp/bin/Debug'/target.name
  assert output.is_symlink(),('COPY_FALLBACK_BUDGET_FAILURE',str(output))
  assert output.resolve()==target.resolve(),('wrong link target',str(output))
  assert digest(output)==digest(target),'dependency content mismatch'
logical=physical=0
for tree in [stage,here]:
 for directory,dirs,files in os.walk(tree,followlinks=False):
  for name in files:
   p=Path(directory)/name
   logical+=p.stat().st_size
   physical+=p.lstat().st_blocks*512
assert physical<=3*1024**2,('ACTUAL_BUDGET_FAILURE',physical)
assert logical<=26*1024**2,('LOGICAL_BUDGET_FAILURE',logical)
free=shutil.disk_usage(stage).free
assert free>=2*1024**3,'reserve'
result=dict(phase=phase,immutableBaseByteIdentical=True,actualAllocatedFileBytes=physical,logicalFileBytes=logical,freeBytes=free)
(stage/(phase+'-integrity.json')).write_text(json.dumps(result,indent=2)+'\n');print(result)
