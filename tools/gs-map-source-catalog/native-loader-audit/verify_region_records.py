"""Independent finite-record decoder/checker. Reads previously materialized source members only."""
import json,struct,pathlib,collections,hashlib,os
p=pathlib.Path(os.environ.get('GS_SPAWN_AUDIT_DIR',str(pathlib.Path(__file__).resolve().parent.parent)));src=p/'priority-fixed-npcs.json';j=json.loads(src.read_text());summary={}
for m,regs in j.items():
 nrecs=0;errors=[];types=collections.Counter();scripts=[];heads=collections.Counter();headers=[];members=[]
 for reg in regs:
  b=(p/reg['source']['rawFile']).read_bytes();assert hashlib.sha256(b).hexdigest()==reg['source']['sha256'];n=struct.unpack_from('<I',b)[0];off,size=struct.unpack_from('<II',b,20);base=4+8*n;ptr=base+off;cnt=struct.unpack_from('<I',b,ptr)[0];heads[n]+=1;headers.append(struct.unpack_from('<III',b,ptr));ptr+=12
  assert cnt==len(reg['records'])
  for r in reg['records']:
   assert ptr==r['offset'];strings=[b[ptr+a:ptr+a+32].split(b'\0')[0].decode('gbk') for a in [0,32]];x,y=struct.unpack_from('<ii',b,ptr+64);r72,r74,r76,sl=struct.unpack_from('<HHHH',b,ptr+72);s=b[ptr+80:ptr+80+sl].split(b'\0')[0].decode('gbk')
   assert [strings[0],strings[1],x,y,r72,r74,r76,s]==[r[k] for k in ['templateKey','name','x','y','raw72','raw74','raw76','script']];assert hashlib.sha256(b[ptr:ptr+80+sl]).hexdigest()==r['recordSha256']
   # All audited coordinates are nonnegative: // equals native truncation toward zero.
   assert x>=0 and y>=0
   if (x//512,y//1024)!=(reg['regionX'],reg['regionY']):errors.append((r['name'],x,y,reg['regionX'],reg['regionY']))
   types.update((row['cells'][1] for row in r['sourceTemplateRows']));scripts.append(sl);nrecs+=1;ptr+=80+sl
  assert ptr==base+off+size
  members.append(dict(path=reg['source']['path'],rawFile=reg['source']['rawFile'],sha256=reg['source']['sha256'],records=cnt,section2AbsoluteOffset=base+off,section2Size=size))
 summary[m]=dict(regionFiles=len(regs),records=nrecs,recordFieldsMatch=True,sectionHeaderCountDistribution=dict(heads),allXYMatchContainingRegion=not errors,xyRegionMismatches=errors,scriptLengthMin=min(scripts),scriptLengthMax=max(scripts),allScriptLengthsLE127=max(scripts)<=127,sourceTemplateTypeCellCounts=dict(types),sectionHeadersDistinct=sorted(set(headers)),members=members)
result=dict(source=str(src),sourceSha256=hashlib.sha256(src.read_bytes()).hexdigest(),maps=summary,originalBinaryExecuted=False,allChecksPass=True)
(p/'native-loader-audit/region-record-verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
print('PASS:',{k:v['records'] for k,v in summary.items()})
