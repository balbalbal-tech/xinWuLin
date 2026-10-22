from extract import *
from catalog import rawini,text
import gzip,re,csv
catalog=json.load(open(OUT/'effective-map-catalog.json'));records=json.load(gzip.open(OUT/'all-dynamic-spawn-records.json.gz','rt'));result=[]
def sourcebytes(s):return (OUT/s['rawFile']).read_bytes() if s['origin']=='loose' else read(s['path'])
def integer(raw):
 m=re.match(rb'\s*([+-]?\d+)',raw[:31]);return int(m[1]) if m else 0
for m in catalog['maps']:
 src=m['sources']['ini']
 if not src:continue
 cfg=rawini(sourcebytes(src));ds=m['sources']['dynamicSpawn'];dat=sourcebytes(ds) if ds else None;rs=records.get(str(m['mapId']),[])
 for i in range(max(0,m.get('npcSortsDeclared',0))):
  sec=cfg.get(f'NpcSort{i}'.encode(),{});name,nl=sec.get(b'Name',(b'',None));number,cl=sec.get(b'Number',(b'0',None));lookup=name[:31].split(b'\0')[0];matches=[]
  for r in rs:
   off=r['offset'];key=dat[off+32:off+64].split(b'\0')[0]
   if lookup==key:matches.append(r)
  r=matches[-1] if matches else None
  result.append(dict(mapId=m['mapId'],stem=m['stem'],selectedByServer1=m['selectedByServer1'],iniSort=i,name=text(name),nameLine=nl,numberRaw=text(number),numberLine=cl,initialAttemptLimit=integer(number),iniSource=src,datSource=ds,matchingDatSorts=[r['sort'] for r in matches],selectedDatSort=r['sort'] if r else None,templateKey=r['templateKey'] if r else None,candidatePointCount=r['pointCount'] if r else 0,datRecordOffset=r['offset'] if r else None,datRecordSha256=r['recordSha256'] if r else None,templateLookupStatus='exact raw Name join; last match wins; native per-sort point selection still requires layout/index checks' if r else 'no decoded DAT Name match; no spawn inferred',actualLivePopulation=None))
with gzip.open(OUT/'configured-dynamic-spawns.json.gz','wt',encoding='utf8') as f:json.dump(result,f,ensure_ascii=False,separators=(',',':'))
with open(OUT/'configured-dynamic-spawns.csv','w') as f:
 keys=['mapId','stem','selectedByServer1','iniSort','name','nameLine','numberRaw','numberLine','initialAttemptLimit','selectedDatSort','templateKey','candidatePointCount','templateLookupStatus'];w=csv.DictWriter(f,fieldnames=keys,extrasaction='ignore');w.writeheader();w.writerows(result)
summary={}
for name,rs in [('allMapList',result),('server1Selected',[r for r in result if r['selectedByServer1']])]:summary[name]=dict(iniSortDeclarations=len(rs),matchedSortDeclarations=sum(r['selectedDatSort'] is not None for r in rs),unmatchedSortDeclarations=sum(r['selectedDatSort'] is None for r in rs),duplicateDisplayNameMatches=sum(len(r['matchingDatSorts'])>1 for r in rs),iniDatIndexDifferences=sum(r['selectedDatSort'] is not None and r['selectedDatSort']!=r['iniSort'] for r in rs))
(OUT/'evidence/configured-join-summary.json').write_text(json.dumps(summary,indent=2));print(summary)
