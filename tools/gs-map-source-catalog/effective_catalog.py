from extract import *
from catalog import rawini,spawn,text,cstr
import csv,gzip,sys,re
looseManifest=json.load(open(OUT/'loose-manifest.json'))
looseByPath={r['path'].replace('/','\\').lower():r for r in looseManifest}
mapTree=json.load(gzip.open(OUT/'evidence/maps-tree.json.gz','rt'))
looseTree={('maps\\'+e['path'].replace('/','\\')).lower():e for e in mapTree['tree'] if e['type']=='blob'}
cache={}
def effective(path,save=False):
 key=path.decode('gbk') if isinstance(path,bytes) else path
 m=looseByPath.get(key.lstrip('\\').lower())
 if m:
  return (OUT/m['rawFile']).read_bytes(),dict(origin='loose',**m)
 raw=read(path,save)
 if raw is not None:return raw,dict(origin='data/maps_s.pak',**members[key])
 return None,None

def fixed(raw):
 if len(raw)<=51:return []
 n=struct.unpack_from('<I',raw)[0];assert 6<=n<=64
 head=4+n*8;o,s=struct.unpack_from('<II',raw,20)
 if not s:return []
 assert s>=12 and head+o+s<=len(raw)
 p=head+o;count,a,b0=struct.unpack_from('<III',raw,p);p+=12;result=[]
 assert count<=65536
 for i in range(count):
  start=p;key,name,x,y,a,b0,c,sl=struct.unpack_from('<32s32sii4H',raw,p);p+=80;script=raw[p:p+sl];p+=sl
  assert p<=head+o+s
  result.append(dict(index=i,offset=start,templateKey=cstr(key),templateKeyHex=key.split(b'\0',1)[0].hex(),name=cstr(name),nameHex=name.split(b'\0',1)[0].hex(),x=x,y=y,raw72=a,raw74=b0,raw76=c,script=cstr(script),scriptHex=script.split(b'\0',1)[0].hex(),recordSha256=hashlib.sha256(raw[start:p]).hexdigest()))
 assert p==head+o+s
 return result

ml=rawini((OUT/'raw/maps__map_list.ini').read_bytes())[b'List'];ws=rawini((OUT/'raw/maps__worldset_1.ini').read_bytes())[b'WorldList']
allmaps=[];alldyn={};fixedsummary={};priFixed={};regMan=[];errors=[];usedids=set()
for key,(stem,line) in ml.items():
 if not key.isdigit():continue
 mid=int(key);base=b'\\maps\\'+stem
 worlds=ws.get(b'World_'+key,(b'',0));wv=text(worlds[0]);prefix=re.match(r'\s*(-?\d+)',wv);active=prefix is not None and int(prefix[1])==1
 m=dict(mapId=mid,stem=text(stem),mapListLine=line,worldAssignment=wv,worldSetLine=worlds[1],selectedByServer1=active,sources={},diagnostics=[])
 configs={}
 for suffix,label in [(b'.wor','wor'),(b'.ini','ini'),(b'Npc_S.dat','dynamicSpawn')]:
  raw,source=effective(base+suffix,mid in [100,105]);m['sources'][label]=source
  if raw is None:continue
  if label=='wor':
   rv=rawini(raw).get(b'MAIN',{}).get(b'rect',(b'',0));m['rect']=text(rv[0]);m['rectLine']=rv[1]
  elif label=='ini':
   ii=rawini(raw);val=ii.get(b'Main',{}).get(b'NpcSorts',(b'0',0));m['npcSortsDeclared']=int(val[0] or b'0');m['npcSortsLine']=val[1]
   configs={text(s):{text(k):dict(value=text(v),line=no) for k,(v,no) in vals.items()} for s,vals in ii.items() if s.startswith(b'NpcSort')};m['sortConfigurations']=configs
  else:
   try:
    records=spawn(raw);alldyn[str(mid)]=records;m['dynamicSortRecords']=len(records);m['dynamicCandidatePoints']=sum(r['pointCount'] for r in records);m['dynamicTemplateKeys']=[r['templateKey'] for r in records]
   except Exception as e:m['diagnostics'].append('dynamic parse: '+str(e))
 m.setdefault('dynamicSortRecords',0);m.setdefault('dynamicCandidatePoints',0)
 if m.get('npcSortsDeclared',0)!=m['dynamicSortRecords']:m['diagnostics'].append('INI NpcSorts differs from DAT record count; requires native control join semantics')
 # Region denominator includes package members and loose tree membership. Differing loose region bytes not fetched are explicitly unresolved.
 missing=0;present=0;unresolved=0;totalfixed=0;counts=collections.Counter();paths=[]
 if m.get('rect'):
  try:
   left,top,right,bottom=map(int,m['rect'].split(','));expected=(right-left+1)*(bottom-top+1);assert 0<expected<=100000
   m['expectedRegionFiles']=expected
   for y in range(top,bottom+1):
    for x in range(left,right+1):
     path=base+f'\\v_{y:03}\\{x:03}_Region_S.dat'.encode();pid=hashpath(path);lt=looseTree.get(path.decode('gbk').lstrip('\\').lower());record=cache.get(path.lower())
     if record is None:
      r=read(path);parsed=None
      if r is not None:
       usedids.add(pid);sha=hashlib.sha1(b'blob '+str(len(r)).encode()+b'\0'+r).hexdigest();matches=lt is None or sha==lt['sha']
       record=dict(path=path.decode('gbk'),fileId=pid,packageBlob=sha,sha256=hashlib.sha256(r).hexdigest(),bytes=len(r),looseBlob=lt['sha'] if lt else None,effectiveResolved=matches)
       if matches:
        try:parsed=fixed(r)
        except Exception as e:record['parseError']=str(e)
       else:record['unresolvedReason']='loose region differs from pak and has not been fetched'
       record['fixedRecords']=parsed
      elif lt:record=dict(path=path.decode('gbk'),fileId=pid,looseBlob=lt['sha'],effectiveResolved=False,unresolvedReason='loose-only region not fetched',fixedRecords=None)
      else:record=dict(path=path.decode('gbk'),fileId=pid,missing=True,fixedRecords=None)
      cache[path.lower()]=record
     if record.get('missing'):missing+=1;continue
     present+=1
     if record.get('fixedRecords') is None:unresolved+=1;continue
     fr=record['fixedRecords'];totalfixed+=len(fr);counts.update(q['templateKey'] for q in fr)
     if mid in [100,105] and fr:
      raw=read(path,True);priFixed.setdefault(str(mid),[]).append(dict(regionX=x,regionY=y,source=members[path.decode('gbk')],records=fr))
  except Exception as e:m['diagnostics'].append('region scan: '+str(e))
 m.update(regionFilesPresent=present,regionFilesMissing=missing,regionFilesUnresolved=unresolved,fixedRecordsDecoded=totalfixed,fixedTemplateKeyCounts=dict(counts))
 allmaps.append(m)
 if mid in [100,105]:print('priority',mid,totalfixed,'fixed',present,'present',missing,'missing',unresolved,'unresolved',flush=True)
summary={}
for label,subset in [('allMapList',allmaps),('server1Selected',[m for m in allmaps if m['selectedByServer1']])]:
 summary[label]=dict(mapCount=len(subset),withWor=sum(m['sources']['wor'] is not None for m in subset),withIni=sum(m['sources']['ini'] is not None for m in subset),withDynamicDat=sum(m['sources']['dynamicSpawn'] is not None for m in subset),dynamicSortRecords=sum(m['dynamicSortRecords'] for m in subset),dynamicCandidatePoints=sum(m['dynamicCandidatePoints'] for m in subset),fixedRecordsDecoded=sum(m['fixedRecordsDecoded'] for m in subset),regionFilesUnresolved=sum(m['regionFilesUnresolved'] for m in subset),declaredPositiveSortMaps=sum(m.get('npcSortsDeclared',0)>0 for m in subset),sortCountMismatches=sum(any('differs' in d for d in m['diagnostics']) for m in subset))
(OUT/'effective-map-catalog.json').write_text(json.dumps(dict(summary=summary,maps=allmaps),ensure_ascii=False,indent=2))
with gzip.open(OUT/'all-dynamic-spawn-records.json.gz','wt',encoding='utf8') as f:json.dump(alldyn,f,ensure_ascii=False,separators=(',',':'))
with gzip.open(OUT/'region-catalog.json.gz','wt',encoding='utf8') as f:json.dump(list(cache.values()),f,ensure_ascii=False,separators=(',',':'))
(OUT/'priority-fixed-npcs.json').write_text(json.dumps(priFixed,ensure_ascii=False,indent=2))
with open(OUT/'map-coverage.csv','w') as f:
 fields=['mapId','stem','selectedByServer1','worldAssignment','npcSortsDeclared','dynamicSortRecords','dynamicCandidatePoints','fixedRecordsDecoded','expectedRegionFiles','regionFilesPresent','regionFilesMissing','regionFilesUnresolved'];w=csv.DictWriter(f,fields,extrasaction='ignore');w.writeheader();w.writerows(allmaps)
print(json.dumps(summary,ensure_ascii=False,indent=2));print('unique regions looked up',len(cache),'present pak',len(usedids))
