from pathlib import Path
import json,gzip,hashlib,struct,csv,os
P=Path(os.environ.get('GS_SPAWN_AUDIT_DIR',str(Path(__file__).resolve().parent)))
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
cat=json.loads((P/'effective-map-catalog.json').read_text());pri=json.loads((P/'priority-maps.json').read_text());fixed=json.loads((P/'priority-fixed-npcs.json').read_text());regions=json.load(gzip.open(P/'region-catalog.json.gz','rt'))
source=gzip.decompress((P/'raw/npcs.original.txt.gz').read_bytes());assert blob(source)=='5e5d855977571fe3d577b615a24ab88ab1d15c57'
rows=source.splitlines(keepends=True);heads=rows[0].rstrip(b'\r\n').split(b'\t');bykey={}
for i,row in enumerate(rows[1:],2):bykey.setdefault(row.split(b'\t')[0],[]).append((i,row))
for mid,regs in fixed.items():
 for reg in regs:
  for r in reg['records']:
   matches=bykey.get(bytes.fromhex(r['templateKeyHex']),[])
   r['sourceTemplateRows']=[dict(physicalLine=i,rawRowIncludingNewlineSha256=hashlib.sha256(row).hexdigest(),cells=[v.decode('gbk',errors='replace') for v in row.rstrip(b'\r\n').split(b'\t')],numericTemplateId=None) for i,row in matches]
(P/'priority-fixed-npcs.json').write_text(json.dumps(fixed,ensure_ascii=False,indent=2))
selected={str(mid):[r for r in regions if r['path'].startswith('\\maps\\'+next(m['stem'] for m in cat['maps'] if m['mapId']==mid)+'\\')] for mid in [100,105]}
with gzip.open(P/'priority-region-directory.json.gz','wt',encoding='utf8') as f:json.dump(selected,f,ensure_ascii=False,separators=(',',':'))
ids={r['fileId'] for r in regions};checks=[]
for label,path,expected in [('GS_SETTINGS_PAK',Path(os.environ['GS_SETTINGS_PAK']),'a88deccfd26eadf9faa1763faf4c8dfa9e959aa5'),('GS_SERVERLIST_PAK',Path(os.environ['GS_SERVERLIST_PAK']),'c51b3b7c8752449ccce96001720ff4adf8198770')]:
 b=path.read_bytes();assert blob(b)==expected;n,off=struct.unpack_from('<II',b,4);e=set(struct.unpack_from('<I',b,off+16*i)[0] for i in range(n));checks.append(dict(path={"GS_SETTINGS_PAK":"<INPUT_ROOT>/settings_s.pak","GS_SERVERLIST_PAK":"<INPUT_ROOT>/serverlist.pak"}[label],gitBlob=expected,entryCount=n,regionLookupHashIntersection=sorted(ids&e)))
(P/'evidence/earlier-package-region-intersection.json').write_text(json.dumps(checks,indent=2))
with open(P/'priority-dynamic-spawns.csv','w') as f:
 fields=['mapId','sort','templateKey','displayName','iniNameLine','iniLevel','iniLevelLine','numberCreationAttempts','iniNumberLine','datRecordOffset','candidatePointCount','templatePhysicalLine','templateLevelColumn40','templateHPColumn5','templateRespawnFramesColumn10','datScript','numericTemplateId']
 w=csv.DictWriter(f,fieldnames=fields);w.writeheader()
 conf=next(m for m in pri['maps'] if m['mapId']==105)['sortConfigurations']
 for r in pri['gs105Sorts']:
  c=conf[r['sort']];print('ini config example',c) if r['sort']==0 else None
  cells=r['sourceRow']['cells'];w.writerow(dict(mapId=105,sort=r['sort'],templateKey=r['templateKey'],displayName=r['name'],iniNameLine=c['values']['Name']['line'],iniLevel=c['values']['Level']['value'],iniLevelLine=c['values']['Level']['line'],numberCreationAttempts=c['values']['Number']['value'],iniNumberLine=c['values']['Number']['line'],datRecordOffset=r['offset'],candidatePointCount=r['pointCount'],templatePhysicalLine=r['sourceRow']['physicalLine'],templateLevelColumn40=cells['等级'],templateHPColumn5=cells['生命'],templateRespawnFramesColumn10=cells['重生时间(游戏桢数)'],datScript=r['script'],numericTemplateId='UNKNOWN'))
print('priority rows',[(k,sum(len(a['records']) for a in v)) for k,v in fixed.items()]);print('earlier pak collisions',checks)
