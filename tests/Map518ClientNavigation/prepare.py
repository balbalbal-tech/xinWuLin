"""Produce only an isolated navigation sidecar and exact Vec3 source slice."""
import gzip,hashlib,json,pathlib,sys
ROOT=pathlib.Path(__file__).resolve().parents[2];HERE=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT/'tools/map518-entry-recovery'))
from recover_entry import recover
entry=recover();nav=json.loads((ROOT/'docs/map518-native-source-recovery-20261108/navigation.source.json').read_text())
nav['source']['scene']='Assets/AssetUse/Scene/10518_tianlao.unity'
nav['spawn']=[entry['teleportPoint']['x'],entry['teleportPoint']['z']]
nav['spawnSource']='original worlddb teleport_point Id759, map_id518; not travel eligibility'
nav['spawnValidatedWalkable']=True
nav['spawnProvenance']=dict(worlddbSha256=entry['sourceWorlddbSha256'],teleportPointId=759,mapId=518,sourceY=entry['teleportPoint']['y'],orientation=entry['teleportPoint']['o'],radius=entry['teleportPoint']['r'])
raw=(json.dumps(dict(schemaVersion=1,navigation=nav),sort_keys=True,separators=(',',':'),ensure_ascii=False,allow_nan=False)+'\n').encode()
out=HERE/'resources';out.mkdir(exist_ok=True);packed=gzip.compress(raw,mtime=0);(out/'navigation.json.gz').write_bytes(packed)
protocol=(ROOT/'shared/Protocol.cs').read_text();start=protocol.index('public readonly record struct Vec3(');end=protocol.index('\n}',start)+2;slice=protocol[start:end]
(HERE/'Vec3.source.cs').write_text('namespace Jianxia2.Shared;\n'+slice+'\n')
report=dict(status='CLIENT_NAVIGATION_SIDECAR_NOT_INSTALLED_NOT_OPEN',sourceCommit=nav['source']['commit'],sourceScene=nav['source']['scene'],navigationPayloadSha256=hashlib.sha256(raw).hexdigest(),compressedSha256=hashlib.sha256(packed).hexdigest(),compressedBytes=len(packed),decodedBytes=len(raw),actualNavigationSourceSha256=hashlib.sha256((ROOT/'shared/NavigationMesh.cs').read_bytes()).hexdigest(),vec3SourceSliceSha256=hashlib.sha256(slice.encode()).hexdigest(),mapOpened=False)
(out/'manifest.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report))
