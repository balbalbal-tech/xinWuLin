"""Explicit NEW mp/table-gas profiles. Original table/helper and eight gas Lua pins stay fixed."""
from pathlib import Path
import hashlib,json,re
from runtime_skill_cost_manifest import read,read_pin,require,digest,validate
COSTS={35:2,36:3,38:1,39:4,41:3,42:2,1056:2,2376:1}
def change_table(config,source_root):
 config=Path(config);source_root=Path(source_root);_,doc=read(config)
 require(doc['sourceProfile']=='original-gs','original-base-required')
 original=read_pin(source_root,doc['table']);read_pin(source_root,doc['helper'])
 effective=read_pin(source_root,doc['effectiveGasTable']);require(original==effective,'original-effective-table-required')
 require({r['sourceSkillId'] for r in doc['rows'] if r['cost']['sourceKind']=='server-table-default'}==set(COSTS),'eight-table-costs-required')
 for r in doc['rows']:read_pin(source_root,r['source'])
 lines=original.splitlines(keepends=True);header=lines[0].rstrip(b'\r\n').split(b'\t');require(len(header)==61,'native-table-columns')
 for row in doc['rows']:
  sid=row['sourceSkillId']
  if sid not in COSTS:continue
  at=row['tableLine']-1;line=lines[at];require(digest(line.rstrip(b'\r\n'))==row['tableLineSha256'],'native-table-line-pin');fields=line.split(b'\t');require(len(fields)==61 and fields[0]==str(sid).encode(),'native-table-row')
  columns=[header.index(('DefaultValue'+str(n)).encode()) for n in range(1,5) if fields[header.index(('DefaultAttrib'+str(n)).encode())]==b'cost_gas_point'];require(len(columns)==1,'native-table-cost-unique')
  i=columns[0];require(fields[i]==str(row['cost']['amount']).encode(),'native-cost-amount');fields[i]=str(COSTS[sid]).encode();lines[at]=b'\t'.join(fields);row['cost']['amount']=COSTS[sid]
 after=b''.join(lines);pin=doc['effectiveGasTable'];pin.update(bytes=len(after),sha256=digest(after),gitBlob=hashlib.sha1(b'blob '+str(len(after)).encode()+b'\0'+after).hexdigest())
 doc['sourceProfile']='NEW-test-variant';doc['description']='NEW test only: eight server-table costs changed; 18 MP and all gameplay/source pins unchanged.';validate(doc)
 (source_root/pin['localPath']).write_bytes(after);config.write_text(json.dumps(doc,ensure_ascii=False,indent=2)+'\n');return doc
def change(config,source_root,kind='mp'):
 if kind=='table-gas':return change_table(config,source_root)
 require(kind=='mp','variant-kind');config=Path(config);source_root=Path(source_root);_,doc=read(config);require(doc['sourceProfile']=='original-gs','original-base-required')
 for key in ['table','helper','effectiveGasTable']:read_pin(source_root,doc[key])
 before={r['sourceSkillId']:read_pin(source_root,r['source']) for r in doc['rows']};costs={46:11,2374:4,2367:13};writes=[]
 for row in doc['rows']:
  sid=row['sourceSkillId']
  if sid not in costs:continue
  require(row['cost']['sourceKind']=='lua-level-cost' and row['cost']['consumerKind']=='mp','mp-variant-owner')
  after,n=re.subn(rb'("cost_mana_point",)([^\r\n]+)',lambda m:m[1]+re.sub(rb'(\{1,)\d+',lambda point:point[1]+str(costs[sid]).encode(),m[2]),before[sid]);require(n==1 and after!=before[sid],'mp-variant-source-knot')
  row['cost']['amount']=costs[sid];row['source'].update(bytes=len(after),sha256=digest(after),gitBlob=hashlib.sha1(b'blob '+str(len(after)).encode()+b'\0'+after).hexdigest());writes.append((source_root/row['source']['localPath'],after))
 require(len(writes)==3,'three-mp-variants-required');doc['sourceProfile']='NEW-test-variant';doc['description']='NEW synthetic MP test profile. Only 46=11, 2374=4, 2367=13 differ; not original GS values. Existing mechanics, damage, targets, primary gains and child limits unchanged.';validate(doc)
 for path,data in writes:path.write_bytes(data)
 config.write_text(json.dumps(doc,ensure_ascii=False,indent=2)+'\n');return doc
if __name__=='__main__':
 import argparse
 parser=argparse.ArgumentParser();parser.add_argument('config');parser.add_argument('source_root');parser.add_argument('--variant-kind',choices=['mp','table-gas'],default='mp');args=parser.parse_args();change(args.config,args.source_root,args.variant_kind)
