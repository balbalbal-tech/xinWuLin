"""Verify original receive-side witnesses without confusing them with server authority."""
import argparse,hashlib,json,tarfile
from pathlib import Path
root=Path(__file__).resolve().parents[2]
p=argparse.ArgumentParser();p.add_argument('--archive',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
doc=root/'docs/map518-source-camera-projection-20261108';pin=json.loads((doc/'archive-pin.json').read_text());data=a.archive.read_bytes();assert len(data)==pin['archiveBytes'] and hashlib.sha256(data).hexdigest()==pin['archiveSha256']
tree_bytes=(doc/'client-source-tree.json').read_bytes();assert hashlib.sha256(tree_bytes).hexdigest()==pin['sourceTreeSha256'];entries={x['path']:x for x in json.loads(tree_bytes)['files']}
files={};witness=[];checks=2
with tarfile.open(a.archive) as ar:
 for m in ar:
  if not m.isfile():continue
  path=m.name.split('/',1)[1]
  if path.rsplit('/',1)[-1] not in ['GameSessionHandler.cs','Locatable.cs','NpcPanelCache.cs','NpcMainWindow.cs']:continue
  raw=ar.extractfile(m).read();e=entries[path];assert len(raw)==e['size'] and hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==e['sha'];checks+=1
  files[path.rsplit('/',1)[-1]]=raw.decode('utf-8-sig');witness.append({'path':path,'blob':e['sha'],'sha256':hashlib.sha256(raw).hexdigest()})
assert len(files)==4;checks+=1
handler=files['GameSessionHandler.cs'];turn=handler.split('private SessionHandleStatus HandleMoveTurn(NetPacket pck)',1)[1].split('private SessionHandleStatus HandleMoveSync',1)[0]
for required in ['GetController<PlayerController>(arg)','pck.Read(out float value2)','Quaternion.AngleAxis(value2, Vector3.up)','handlers_[51] = HandleMoveTurn','handlers_[228] = HandleAddButton','handlers_[237] = HandleAddButtonEx']:
 assert required in (handler if 'handlers_' in required else turn);checks+=1
assert 'CreatureSpawn' not in turn and 'CreatureController' not in turn;checks+=1
for required in ['recvPacket.Read(out m_netPosition)','recvPacket.Read(out m_netDirection)','m_netDirection = dir']:
 assert required in files['Locatable.cs'];checks+=1
hits=[]
for name,text in files.items():
 for number,line in enumerate(text.splitlines(),1):
  if any(x in line for x in ['HandleMoveTurn','AngleAxis(value2','GetController<PlayerController>(arg)','m_netDirection','new NetPacket(240','new NetPacket(241','handlers_[228]','handlers_[237]']):hits.append({'file':name,'line':number,'text':line.strip()})
result={'checks':checks,'repository':pin['repository'],'commit':pin['commit'],'verifiedFiles':witness,'witnessLines':hits,'turnReceiveOpcode':51,'turnTarget':'PlayerController','dynamicButtonReceiveOpcodes':[228,237],'sourceSpawnHeadingProducerEstablished':False,'serverMenu241240Recovered':False,'prisonEligibilityRecovered':False,'mapOpened':False,'scope':'Pinned client receiver evidence only. Packet float is not evidence for CreatureSpawn.o conversion. No live packet or server source observed.'}
a.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:result[k] for k in ['checks','turnReceiveOpcode','turnTarget','sourceSpawnHeadingProducerEstablished','mapOpened']}))
