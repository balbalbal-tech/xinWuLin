"""Recover original jailer visual dependencies, never install or authorize map 518."""
from pathlib import Path
import argparse,hashlib,json,sys,tempfile,shutil,collections,copy
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[1];sys.path.insert(0,str(ROOT/'tools'));import decode_unity_worlddb as d
PINS={4138:('npc_10092','npc.pointer','3e3150d00924c6a0e1fe1a65057e65aea7cf3403699a23b415404e101abe7c23',89759),3063:('wea_npc_10081_stick','weapon.pointer','8e4550a38ef776521ebd6b3fff87186311efb918c25d7d4f0d2ef906ce52734d',20315)}
def require(ok,why):
 if not ok:raise ValueError(why)
def validate_rows(rows):
 require(len(rows)==2 and {r['Id'] for r in rows}==set(PINS),'model_join')
 for r in rows:
  require(r['strFile']==PINS[r['Id']][0] and r['defaultScale']==1.0 and r['funcParam']==r['modelColour']==0 and all(r[n] is None for n in ['defaultSfx','deviation','frames','combination']),'model_semantics')
def recover(worlddb,lfs):
 import UnityPy
 require(UnityPy.__version__=='1.25.4','decoder_version')
 require(len(worlddb)==3607550 and d.sha256(worlddb)=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7','worlddb_source')
 schema=(HERE/'ResourceModel.cs.txt').read_bytes();require(hashlib.sha1(b'blob '+str(len(schema)).encode()+b'\0'+schema).hexdigest()=='81ee5372f734c91b4829211c9b202eba88f9c822','schema_source')
 prior=(ROOT/'docs/map518-jailer-source-boundary-20261108/source-report.json').read_bytes();require(d.sha256(prior)=='e81db4f251f21673771a8d2c1d3aa30c7e3091de7409002abbe91bfe973045e8','prior_spawn_prototype_evidence')
 old=ROOT/'tools/map518-npc-source';pins=json.loads((old/'source-pins.json').read_text())
 with tempfile.TemporaryDirectory(prefix='map518-model-schema-') as temp:
  base=Path(temp);data=base/'Assets/Scripts/Assembly-CSharp/Data';data.mkdir(parents=True);core=base/'Assets/Scripts/Assembly-CSharp/Core';core.mkdir()
  for name,target in [('Data/DBMgr.cs',data/'DBMgr.cs'),('Core/GameTime.cs',core/'GameTime.cs')]:
   rel='schema/Assets/Scripts/Assembly-CSharp/'+name;p=next(x for x in pins['files'] if x['path']==rel);raw=(old/rel).read_bytes();require(len(raw)==p['bytes'] and d.sha256(raw)==p['sha256'],'base_schema_pin');target.write_bytes(raw)
  (data/'ResourceModel.cs').write_bytes(schema);s=d.Schemas(base);block=next(b for b in d.indexed_blocks(worlddb) if b['name']=='auto_resource_model');rows,receipt=d.decode_table(block['data'],s.tables['auto_resource_model'],s,'auto_resource_model')
 require(receipt['decodedRows']==1679 and receipt['unreadBytes']==0,'complete_model_table')
 selected=[r for r in rows if r['Id'] in PINS];validate_rows(selected);bundles=[]
 for r in selected:
  name,pointer,oid,size=PINS[r['Id']];expected=f'version https://git-lfs.github.com/spec/v1\noid sha256:{oid}\nsize {size}\n';require((HERE/pointer).read_text()==expected,'lfs_pointer')
  path=lfs/oid[:2]/oid[2:4]/oid;require(path.stat().st_size==size,'bundle_size');raw=path.read_bytes();require(d.sha256(raw)==oid and raw.startswith(b'UnityFS\0'),'bundle_source')
  env=UnityPy.load(raw);objects=list(env.objects)
  entries=list(env.container);require(len(entries)==1 and name in entries[0],'bundle_container')
  types=dict(sorted(collections.Counter(o.type.name for o in objects).items()));named=[]
  for o in objects:
   if o.type.name in ['Mesh','Material','Texture2D','AnimationClip','AnimatorController','GameObject','SkinnedMeshRenderer']:
    tree=o.read_typetree();named.append({'type':o.type.name,'pathId':o.path_id,'name':tree.get('m_Name'),'vertexCount':tree.get('m_VertexData',{}).get('m_VertexCount') if o.type.name=='Mesh' else None})
  bundles.append({'modelId':r['Id'],'resourceName':name,'repository':'balbalbal-tech/jx2Res','commit':'80d85636b0cd82bd5f334a2a6a360f507f4abdb7','sha256':oid,'bytes':size,'container':entries,'objectCounts':types,'namedObjects':named,'externalFiles':sorted({x.path for f in env.assets for x in f.externals})})
 return {'status':'ORIGINAL_JAILER_VISUAL_DEPENDENCIES_NOT_INSTALLED','clientMapId':518,'spawnId':46875,'prototypeId':4379,'prototypeJoinEvidence':'docs/map518-jailer-source-boundary-20261108/source-report.json','models':selected,'table':{'name':'auto_resource_model','storedSha256':d.sha256(block['data']),**receipt},'bundles':bundles,'visualValidated':False,'serverEligibilityRecovered':False,'mapOpened':False}
def tests(result):
 checks=1
 for index,key,value in [(0,'Id',759),(0,'strFile','npc_10092'),(1,'defaultScale',2),(1,'combination',[3063])]:
  bad=copy.deepcopy(result['models']);bad[index][key]=value
  try:validate_rows(bad)
  except ValueError:checks+=1
  else:raise AssertionError('must reject model mismatch')
 return checks
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--worlddb',type=Path,required=True);p.add_argument('--lfs-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();r=recover(a.worlddb.read_bytes(),a.lfs_root);checks=tests(r);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(r,ensure_ascii=False,indent=2)+'\n');print(json.dumps({'checks':checks,'decodedRows':r['table']['decodedRows'],'bundles':[{'modelId':b['modelId'],'counts':b['objectCounts'],'externals':b['externalFiles']} for b in r['bundles']],'mapOpened':False}))
