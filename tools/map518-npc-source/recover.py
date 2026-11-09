"""Original map518 jailer data and dynamic-menu boundary; grants no gameplay authority."""
from pathlib import Path
import argparse,hashlib,json,sys,copy
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[1];sys.path.insert(0,str(ROOT/'tools'));import decode_unity_worlddb as d

def verify(data,pin,blob=False):
 if len(data)!=pin['bytes'] or hashlib.sha256(data).hexdigest()!=pin['sha256']:raise ValueError('source_pin')
 if blob:
  original=data.replace(b'\n',b'\r\n') if pin.get('sourceLineEndings')=='CRLF' else data
  if pin.get('sourceLineEndings')=='CRLF' and (len(original)!=pin['sourceBytes'] or hashlib.sha256(original).hexdigest()!=pin['sourceSha256']):raise ValueError('original_source_pin')
  if hashlib.sha1(b'blob '+str(len(original)).encode()+b'\0'+original).hexdigest()!=pin['gitBlob']:raise ValueError('git_blob')

def validate_join(spawns,protos,functions):
 selected=[r for r in spawns if r['map_id']==518]
 if len(selected)!=1:raise ValueError('map518_spawn_count')
 s=selected[0]
 if s['spawnId']!=46875 or s['entry']!=4379 or s['map_type']!=1 or [s[a] for a in ['x','y','z','o']]!=[25.419200897216797,0.0,35.49769973754883,180.0]:raise ValueError('jailer_identity_position')
 rows=[p for p in protos if p['charTypeId']==s['entry']]
 if len(rows)!=1:raise ValueError('prototype_join')
 p=rows[0]
 if (p['modelId'],p['weaponLModelId'],p['weaponRModelId'])!=(4138,0,3063) or p['charFlags']['isJoinCombat'] or p['charFlags']['isTransfer'] or p['aiScriptId']!=0 or any(p[n] for n in ['spawnScriptIds','spawnScriptArgs','deadScriptIds','deadScriptArgs','playScriptIds','playScriptArgs']):raise ValueError('source_role_or_script')
 matches=[f for f in functions if 4379 in (f['protoIDs'] or []) or 46875 in (f['spawnIDs'] or [])]
 if matches:raise ValueError('unexpected_static_binding')
 return {'spawn':s,'prototype':p,'staticNpcFunctionMatches':matches,'staticBindingScanCount':len(functions)}

def recover(worlddb):
 pins=json.loads((HERE/'source-pins.json').read_text());verify(worlddb,pins['worlddb'])
 for p in pins['files']:verify((HERE/p['path']).read_bytes(),p,True)
 schemas=d.Schemas(HERE/'schema');blocks={r['name']:r for r in d.indexed_blocks(worlddb)};tables={};receipts=[]
 for name,expected in [('creature_spawn',29896),('char_prototype',3376),('auto_npc_function',193)]:
  block=blocks[name];rows,receipt=d.decode_table(block['data'],schemas.tables[name],schemas,name)
  if len(rows)!=expected:raise ValueError('table_count')
  tables[name]=rows;receipts.append({'name':name,'offset':block['offset'],'storedBytes':block['length'],'storedSha256':d.sha256(block['data']),**receipt})
 joined=validate_join(tables['creature_spawn'],tables['char_prototype'],tables['auto_npc_function'])
 code={n:(HERE/'client-code'/n).read_text() for n in ['jx_NpcFuncMgr.cs','NpcMainWindow.cs','NpcPanelCache.cs','CreatureController.cs','GameSessionHandler.cs']}
 required={'jx_NpcFuncMgr.cs':['if (item.protoIDs == null)','foreach (uint protoID in item.protoIDs)','m_NpcFuncDir.TryGetValue(id, out var value)'], 'NpcMainWindow.cs':['NetPacket.New(241)','netPacket.Write(pCreature.Guid)','List<NpcPanelCache.Button> btnList','NpcPanelCache.Reply(sltIdx, cb)'], 'NpcPanelCache.cs':['NetPacket.New(240)','netPacket.Write(i)','netPacket.Write(udata)'],'CreatureController.cs':['creature.CanInteractive()','NpcMainWindow.RunFunc(creature)'],'GameSessionHandler.cs':['private SessionHandleStatus HandleAddButton(NetPacket pck)','NpcPanelCache.Instance.AddButton(name, value)','private SessionHandleStatus HandlePanelClear(NetPacket pck)']}
 for n,items in required.items():
  if any(x not in code[n] for x in items):raise ValueError('consumer_evidence')
 result={'status':'VERIFIED_JAILER_SOURCE_DYNAMIC_AUTHORITY_UNRECOVERED','worlddbSha256':pins['worlddb']['sha256'],'clientMapId':518,**joined,'tables':receipts,'dynamicMenu':{'requestOpcode':241,'requestArgument':'live creature Guid, not spawnId/prototypeId','selectionOpcode':240,'selectionArgument':'server-supplied button index, optional user data','serverButtonHandlers':['HandleAddButton','HandleAddButtonEx'],'serverEligibilityRecovered':False},'originalGsMapAssociationRecovered':False,'mapOpened':False,'travelGranted':False}
 return result,tables

def tests(data,result,tables):
 checks=1
 def reject(fn):
  nonlocal checks
  try:fn()
  except ValueError:checks+=1;return
  raise AssertionError('must reject')
 reject(lambda:recover(data[:-1]));bad=bytearray(data);bad[-1]^=1;reject(lambda:recover(bytes(bad)))
 s=copy.deepcopy(result['spawn']);p=copy.deepcopy(result['prototype']);f=tables['auto_npc_function']
 for key,value in [('spawnId',759),('entry',4138),('map_id',2),('z',-s['z'])]:
  changed=copy.deepcopy(s);changed[key]=value;reject(lambda:validate_join([changed],[p],f))
 reject(lambda:validate_join([s,s],[p],f));reject(lambda:validate_join([s],[],f))
 changed=copy.deepcopy(p);changed['charFlags']['isTransfer']=True;reject(lambda:validate_join([s],[changed],f))
 reject(lambda:validate_join([s],[p],f+[{'protoIDs':[4379],'spawnIDs':None}]))
 reject(lambda:validate_join([s],[p],f+[{'protoIDs':None,'spawnIDs':[46875]}]))
 assert result['dynamicMenu']['serverEligibilityRecovered'] is False and result['travelGranted'] is False;checks+=1
 return checks
if __name__=='__main__':
 ap=argparse.ArgumentParser();ap.add_argument('--worlddb',type=Path,required=True);ap.add_argument('--output',type=Path,required=True);a=ap.parse_args();data=a.worlddb.read_bytes();result,tables=recover(data);checks=tests(data,result,tables);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps({'status':result['status'],'checks':checks,'decodedRows':sum(x['decodedRows'] for x in result['tables']),'staticFunctionMatches':0,'serverEligibilityRecovered':False,'mapOpened':False}))
