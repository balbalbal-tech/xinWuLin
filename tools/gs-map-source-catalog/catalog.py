from extract import *

def rawini(raw):
 d={};section=None
 for no,line in enumerate(raw.splitlines(),1):
  line=line.strip()
  if not line or line.startswith(b';'):continue
  if line.startswith(b'[') and line.endswith(b']'):section=line[1:-1];d.setdefault(section,{})
  elif b'=' in line and section is not None:
   k,v=line.split(b'=',1);d[section][k.strip()]=(v.strip(),no)
 return d

def text(b):return b.decode('gbk',errors='backslashreplace')
def cstr(b):return text(b.split(b'\0',1)[0])

def spawn(raw):
 n,a,b0=struct.unpack_from('<III',raw);p=12;ret=[]
 for i in range(n):
  key,name,field64,field66,count,sl=struct.unpack_from('<32s32s4H',raw,p);start=p;p+=72
  script=raw[p:p+sl];p+=sl;points=[]
  for j in range(count):
   x,y=struct.unpack_from('<ii',raw,p);points.append(dict(index=j,offset=p,x=x,y=y,regionX=int(x/512),regionY=int(y/1024)));p+=8
  ret.append(dict(sort=i,offset=start,templateKey=cstr(key),name=cstr(name),field64=field64,field66=field66,script=cstr(script),pointCount=count,points=points,recordSha256=hashlib.sha256(raw[start:p]).hexdigest()))
 assert p==len(raw)
 return ret

if __name__=='__main__':
 loose=rawini((OUT/'raw/maps__map_list.ini').read_bytes()); worlds=rawini((OUT/'raw/maps__worldset_1.ini').read_bytes())
 maps=[]; details={};fails=[]
 for key,(stem,line) in loose[b'List'].items():
  if not key.isdigit():continue
  mid=int(key);path=b'\\maps\\'+stem
  entry=dict(mapId=mid,stem=text(stem),mapListLine=line,worldAssignment=text(worlds.get(b'WorldList',{}).get(b'World_'+key,(b'',0))[0]))
  for suffix,label in [(b'.wor','wor'),(b'.ini','ini'),(b'Npc_S.dat','spawn')]:
   rp=path+suffix
   try:raw=read(rp,mid in [100,105])
   except Exception as e:fails.append(dict(path=text(rp),error=str(e)));raw=None
   entry[label+'PresentInPak']=raw is not None
   if raw is None:continue
   entry[label+'Source']=members[text(rp)]
   if label=='wor':
    ri=rawini(raw);entry['rect']=text(ri.get(b'MAIN',{}).get(b'rect',(b'',0))[0])
   elif label=='ini':
    ii=rawini(raw);v=ii.get(b'Main',{}).get(b'NpcSorts',(b'',0));entry['npcSortsDeclared']=text(v[0]);entry['npcSortsLine']=v[1]
    entry['sortConfigurations']=[dict(section=text(s),values={text(k):dict(value=text(v),line=no) for k,(v,no) in vals.items()}) for s,vals in ii.items() if s.startswith(b'NpcSort')]
   else:
    try:
     records=spawn(raw);entry['spawnSortsDecoded']=len(records);entry['spawnPointCount']=sum(r['pointCount'] for r in records);entry['spawnTemplateKeys']=[r['templateKey'] for r in records];entry['spawnNames']=[r['name'] for r in records]
     details[str(mid)]=records
    except Exception as e:entry['spawnParseError']=str(e)
  maps.append(entry)
 (OUT/'map-catalog.json').write_text(json.dumps(dict(commit='5988037fa7f800370581c30c23d3b12a37655a9c',scope='loose maps/map_list.ini numeric keys; package members; loose override resolution pending',maps=maps,failures=fails),ensure_ascii=False,indent=2))
 (OUT/'spawn-records.json').write_text(json.dumps(details,ensure_ascii=False,separators=(',',':')))
 (OUT/'archive-members.json').write_text(json.dumps(members,ensure_ascii=False,indent=2))
 print('maps',len(maps),'wor',sum(r['worPresentInPak'] for r in maps),'ini',sum(r['iniPresentInPak'] for r in maps),'dat',sum(r['spawnPresentInPak'] for r in maps),'sorts',sum(r.get('spawnSortsDecoded',0) for r in maps),'points',sum(r.get('spawnPointCount',0) for r in maps),'failures',fails)
 for r in maps:
  if r['mapId'] in [100,105]:print(json.dumps(r,ensure_ascii=False,indent=2));print(json.dumps(details.get(str(r['mapId'])),ensure_ascii=False)[:1200])
