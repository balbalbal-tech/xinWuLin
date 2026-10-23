#!/usr/bin/env python3
"""Static source analysis, not production C# execution or deployment permission."""
import argparse,collections,hashlib,json,os,pathlib,re,tempfile
PIN='4855bfbe3ae89b609e94af84218813edd78ca7a84174dc1e56bf32b26b48d4c6'
LEGACY='206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649'
SELECTION='c105eccc3c0c1ef2226fb5eb6b1e52a2cc570cf4d4dd7d2b3edbaba1871ce03d'
def sha(b):return hashlib.sha256(b).hexdigest()
def number(s):
 if not re.fullmatch(r'[0-9]+',s):raise ValueError('numeric')
 n=int(s)
 if n>2147483647:raise ValueError('numeric')
 return n
def analyze(c):
 """Same acceptance predicates as Derive; all observed exclusions, not just first throw."""
 reasons=[]
 def bad(s):
  if s not in reasons:reasons.append(s)
 if len(c)!=30 or any(any(x in v for x in '\0\r\n\t') for v in c):return ['entry_identity'],None
 try:g,d,p=map(number,c[1:4])
 except ValueError:return ['numeric_tuple'],None
 if g!=1 or d!=0 or not c[0].strip() or len(c[0].encode('utf-16-le'))//2>256:bad('tuple_identity')
 for yes,reason in [(c[11:15]!=c[7:11],'alternate_effects_differ'),(c[15]!='','duration_not_empty'),(c[16]!='1','replacement_not_one'),(c[17]!='-1','pk_marker_not_minus_one'),(c[21]!='','reserved_not_empty'),(c[23]!='','script_not_empty')]:
  if yes:bad(reason)
 hp=mp=0;seen=set()
 for i in (7,9):
  if c[i]=='':
   if c[i+1]!='':bad('empty_effect_value')
   continue
  if c[i] in seen:bad('duplicate_effect')
  seen.add(c[i])
  try:n=number(c[i+1])
  except ValueError:bad('numeric_effect');continue
  if not 1<=n<=100:bad('percent_domain')
  if c[i]=='imme_life_percent_add':hp=n
  elif c[i]=='imme_mana_percent_add':mp=n
  else:bad('effect_unsupported')
 try:
  weight,stack,cooldown,effect=map(number,(c[4],c[6],c[27],c[28]))
  if hp==mp==0 or weight>100000 or not 1<=stack<=10000 or cooldown>1000000 or not 1<=effect<=1000000:bad('numeric_domain')
 except ValueError:bad('numeric_domain');weight=stack=cooldown=effect=None
 return reasons,dict(hpPercent=hp,manaPercent=mp,weight=weight,maximumStack=stack,sourceCooldownUnconverted=cooldown,sourceEffectId=effect)
def build(root,manifest,legacy,selection):
 mb=pathlib.Path(manifest).read_bytes();lb=pathlib.Path(legacy).read_bytes();sb=pathlib.Path(selection).read_bytes()
 if (sha(mb),sha(lb),sha(sb))!=(PIN,LEGACY,SELECTION):raise ValueError('input pin mismatch')
 m=json.loads(mb);old=json.loads(lb);active=json.loads(sb);root=pathlib.Path(root).resolve()
 rows={};tuples=collections.Counter()
 for table in m['tables']:
  rel=pathlib.PurePosixPath(table['sourcePath'])
  if rel.is_absolute() or '..' in rel.parts:raise ValueError('unsafe source path')
  path=root.joinpath(*rel.parts).resolve()
  if not path.is_relative_to(root):raise ValueError('source escapes root')
  data=path.read_bytes()
  if len(data)!=table['bytes'] or sha(data)!=table['sha256']:raise ValueError('source pin mismatch')
  lines=data.split(b'\r\n')
  if sha(lines[0])!=table['headerSha256'] or lines[0].decode('gb18030').split('\t')!=table['columns']:raise ValueError('header mismatch')
  if table['columns'][1:4]!=['大类型','副类型','详细类别']:raise ValueError('tuple header mismatch')
  records=[]
  for line,raw in enumerate(lines[1:],2):
   if not raw:continue
   cells=raw.decode('gb18030').split('\t')
   if len(cells)!=len(table['columns']):raise ValueError('source width mismatch')
   try:key=tuple(map(number,cells[1:4]))
   except ValueError:key=None # Production source catalog preserves descriptive rows without tuple.
   if key is not None:tuples[key]+=1
   records.append((line,raw,cells,key))
  rows[table['sourcePath']]=(table,records)
 oldkeys={(x['genre'],x['detail'],x['particular']) for x in old['items']}
 activekeys={(x['genre'],x['detail'],x['particular']) for x in active['entries']}
 table,records=rows['settings/item/usable.txt'];candidates=[];excluded=[];existing=[];counts=collections.Counter()
 for line,raw,c,key in records:
  reasons,mechanics=analyze(c)
  if key is None:reasons.append('source_tuple_missing')
  elif tuples[key]!=1:reasons.append('source_tuple_not_unique')
  row=dict(physicalLine=line,tuple=list(key) if key is not None else None,name=c[0],rawRowSha256=sha(raw))
  if reasons:
   row['reasons']=reasons;excluded.append(row);counts.update(reasons);continue
  if key in oldkeys or key in activekeys:
   row['status']='existing_legacy' if key in oldkeys else 'existing_selected';row['mechanics']=mechanics;existing.append(row);continue
  candidates.append(dict(profile='static-immediate-percent-consumable-v1',genre=key[0],detail=key[1],particular=key[2],sourcePath='settings/item/usable.txt',physicalLine=line,sourceSha256=table['sha256'],rawRowSha256=sha(raw),sourceCells=c,staticMechanics=mechanics))
 return dict(schemaVersion=1,mode='static-analysis-not-production-parser-not-activation',sourceCommit=m['commit'],sourceManifestSha256=PIN,sourceUsableSha256=table['sha256'],legacySelectionSha256=LEGACY,activeConsumableSelectionSha256=SELECTION,sourceRowCount=len(records),strictShapePassingCount=len(candidates)+len(existing),newCandidateCount=len(candidates),alreadyCovered=existing,excludedCount=len(excluded),exclusionReasonCounts=dict(sorted(counts.items())),deploymentLimit=32,candidatesTruncated=False,exceedsDeploymentLimit=len(candidates)+len(activekeys)>32,candidates=candidates,excluded=excluded,canGrant=False,canBuy=False,productionParserExecuted=False)
def publish(path,data):
 path=pathlib.Path(path);path.parent.mkdir(parents=True,exist_ok=True)
 fd,tmp=tempfile.mkstemp(prefix='.profile-scan-',dir=path.parent)
 try:
  with os.fdopen(fd,'wb') as f:f.write(data);f.flush();os.fsync(f.fileno())
  os.link(tmp,path) # atomic no-overwrite, even when a competing writer wins
 finally:os.unlink(tmp)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--gs-root',required=True);p.add_argument('--manifest',required=True);p.add_argument('--legacy',required=True);p.add_argument('--selection',required=True);p.add_argument('--output',required=True);a=p.parse_args()
 publish(a.output,(json.dumps(build(a.gs_root,a.manifest,a.legacy,a.selection),ensure_ascii=False,indent=2)+'\n').encode())
