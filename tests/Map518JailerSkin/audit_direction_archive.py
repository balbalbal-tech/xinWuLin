"""Read-only full original client source-blob audit; never execute original code."""
import argparse,tarfile,json,hashlib,re
from pathlib import Path
root=Path(__file__).resolve().parents[2];doc=root/'docs/map518-source-camera-projection-20261108'
p=argparse.ArgumentParser();p.add_argument('--archive',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
pin=json.loads((doc/'archive-pin.json').read_text());raw=a.archive.read_bytes();assert len(raw)==pin['archiveBytes'] and hashlib.sha256(raw).hexdigest()==pin['archiveSha256']
rawtree=(doc/'client-source-tree.json').read_bytes();assert hashlib.sha256(rawtree).hexdigest()==pin['sourceTreeSha256'];tree=json.loads(rawtree);assert tree['commit']==pin['commit'] and not tree['truncated'];expected={x['path']:x for x in tree['files']};assert len(expected)==2022
hits=[];o_hits=[];seen=set()
with tarfile.open(a.archive) as ar:
 for item in ar:
  if not item.isfile() or not item.name.endswith('.cs'):continue
  name=item.name.split('/',1)[1];assert name in expected and name not in seen;raw=ar.extractfile(item).read();entry=expected[name];assert len(raw)==entry['size'];assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==entry['sha'];seen.add(name)
  for i,line in enumerate(raw.decode('utf-8-sig').splitlines()):
   row={'path':name,'blob':entry['sha'],'line':i+1,'text':line.strip()}
   if re.search(r'CreatureSpawn|creature_spawn|tblCreatureSpawn',line):hits.append(row)
   if re.search(r'\.o\b',line):o_hits.append(row)
assert seen==set(expected)
r={'repository':pin['repository'],'commit':pin['commit'],'filesVerified':len(seen),'sourceBytes':sum(x['size'] for x in expected.values()),'creatureSpawnHits':hits,'directDotOHits':o_hits,'limitation':'Lexical reference audit, not proof against reflection or external server code. Obstacle.o is not CreatureSpawn.o.','spawnDirectionProducerEstablished':False,'mapOpened':False}
a.output.write_text(json.dumps(r,indent=2)+'\n');print(json.dumps({'filesVerified':len(seen),'creatureSpawnReferences':len(hits),'directDotOReferences':len(o_hits)}))
