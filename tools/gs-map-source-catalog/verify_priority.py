"""Read-only GS100/105 source verifier. Never imports or executes original GS code."""
import argparse,os,json,gzip,hashlib
from pathlib import Path
ap=argparse.ArgumentParser();ap.add_argument('--maps-pak',required=True);a=ap.parse_args();os.environ['GS_MAPS_PAK']=a.maps_pak
from extract import OUT,read,hashpath,entries
from catalog import spawn,rawini

def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
pri=json.loads((OUT/'priority-maps.json').read_text());fixed=json.loads((OUT/'priority-fixed-npcs.json').read_text());sources=[]
for m in pri['maps']:
 for k in ['worSource','iniSource','spawnSource']:
  if k in m:sources.append(m[k])
for regs in fixed.values():sources += [r['source'] for r in regs]
for s in sources:
 raw=read(s['path']);assert raw is not None
 assert len(raw)==s['decodedSize'] and hashlib.sha256(raw).hexdigest()==s['sha256'] and blob(raw)==s['gitBlob']
 assert raw==(OUT/s['rawFile']).read_bytes()
assert read('\\maps\\江南区\\泉州Npc_S.dat') is None
raw=read('\\maps\\江南区\\泉州府西Npc_S.dat');got=spawn(raw)
assert len(got)==5 and sum(x['pointCount'] for x in got)==138
for x,y in zip(got,pri['gs105Sorts']):
 for k,v in x.items():assert y[k]==v,(k,v,y[k])
ini=rawini(read('\\maps\\江南区\\泉州府西.ini'));assert sum(int(ini[f'NpcSort{i}'.encode()][b'Number'][0]) for i in range(5))==351
npcs=gzip.open(OUT/'raw/npcs.original.txt.gz','rb').read();assert blob(npcs)=='5e5d855977571fe3d577b615a24ab88ab1d15c57'
rows=npcs.splitlines(keepends=True)
for s in pri['gs105Sorts']:
 row=s['sourceRow'];b=rows[row['physicalLine']-1];assert hashlib.sha256(b).hexdigest()==row['rawRowIncludingNewlineSha256'];assert b.split(b'\t')[0].decode('gbk')==s['templateKey']
for mapid,regs in fixed.items():
 for reg in regs:
  raw=read(reg['source']['path']);n=int.from_bytes(raw[:4],'little');off,size=__import__('struct').unpack_from('<II',raw,20);p=4+n*8+off;count=int.from_bytes(raw[p:p+4],'little');assert count==len(reg['records']);p+=12
  for r in reg['records']:
   assert p==r['offset'];sl=int.from_bytes(raw[p+78:p+80],'little');end=p+80+sl;assert hashlib.sha256(raw[p:end]).hexdigest()==r['recordSha256'];p=end
   for row in r['sourceTemplateRows']:assert hashlib.sha256(rows[row['physicalLine']-1]).hexdigest()==row['rawRowIncludingNewlineSha256']
  assert p==4+n*8+off+size
directory=json.load(gzip.open(OUT/'priority-region-directory.json.gz','rt'))
for regs in directory.values():
 for r in regs:
  raw=read(r['path'])
  if r.get('missing'):assert raw is None
  else:assert raw is not None and blob(raw)==r['packageBlob'] and hashlib.sha256(raw).hexdigest()==r['sha256'] and r['effectiveResolved']
assert sum(len(r['records']) for r in fixed['100'])==38 and sum(len(r['records']) for r in fixed['105'])==10
for s in json.loads((OUT/'source-manifest.json').read_text())['rawSources']:
 b=gzip.open(OUT/s['rawFile'],'rb').read() if s.get('gzip') else (OUT/s['rawFile']).read_bytes();assert blob(b)==s['gitBlob'] and hashlib.sha256(b).hexdigest()==s['sha256']
print(json.dumps({'status':'PASS','commit':pri['commit'],'verifiedPackageMembers':len(sources),'GS100':{'dynamicSorts':0,'fixedRecords':38},'GS105':{'dynamicSorts':5,'candidateAnchors':138,'initialCreationAttempts':351,'fixedRecords':10},'originalGSExecuted':False},ensure_ascii=False))
