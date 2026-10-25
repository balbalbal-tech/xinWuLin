"""Build data-only audit input from pinned repository index + existing source bundles."""
import base64,hashlib,json,pathlib,sys
root=pathlib.Path(sys.argv[1]);output=pathlib.Path(sys.argv[2]);index_bytes=(root/'config/skills/source-script-index-v1.json').read_bytes()
assert hashlib.sha256(index_bytes).hexdigest()=='0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c'
index=json.loads(index_bytes);originals={s['path']:s for s in index['scripts']};refs={r['sourceSkillId']:r for r in index['references']};scripts={}
for arg in sys.argv[3:]:
 for s in json.loads(pathlib.Path(arg).read_bytes())['scripts']:
  b=base64.b64decode(s['base64']);p=s['upstreamPath'];original=originals[p]
  assert hashlib.sha256(b).hexdigest()==s['sha256']
  assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==original['gitBlob']==s['gitBlob']
  assert len(b)==original['bytes']==s['bytes']
  assert p not in scripts or scripts[p]['sha256']==s['sha256']
  s['sourceSkillIds']=original['sourceSkillIds'];s['maximum']=max(refs[i]['maxLevel'] for i in original['sourceSkillIds']);scripts[p]=s
output.write_text(json.dumps(list(scripts.values()),ensure_ascii=False))
print(json.dumps({'scripts':len(scripts),'completeIndex':scripts.keys()==originals.keys()}))
