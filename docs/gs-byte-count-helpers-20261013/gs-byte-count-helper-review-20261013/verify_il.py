#!/usr/bin/env python3
"""Static CFG/store audit of actual compiled managed helper IL. Does not execute GS.
Dynamic return/final-byte comparison is separate. No JIT/concurrency claims.
"""
import argparse,hashlib,json,pathlib,re,sys
from pe_methods import read_assembly,verify_instruction_encoding
p=argparse.ArgumentParser(description=__doc__);p.add_argument('dump',type=pathlib.Path);p.add_argument('--output',type=pathlib.Path);p.add_argument('--assembly',type=pathlib.Path,help='Optional materialized assembly path; original dump identity/hash must still match.');a=p.parse_args()

def name(m): return m['signature'].split('(')[0].split()[-1]
def const(i):
 op=i['opcode']
 if op in ['ldc.i4','ldc.i4.s']: return i['operand']
 if op.startswith('ldc.i4.'):
  x=op[7:];return -1 if x=='m1' else int(x)
 return None

def event(i):
 op=i['opcode'];s=str(i['operand'])
 if op in ['call','callvirt']:
  if 'Recovered_WritePendingPair(' in s: return 'pair'
  for kind,tag in [('WriteUInt16LittleEndian','cache16'),('WriteUInt32LittleEndian','cache32'),('WriteInt64LittleEndian','cacheSign64'),('WriteUInt64LittleEndian','cache64')]:
   if kind in s:return tag
 if op.startswith('stind.') or op in ['cpblk','initblk','stobj','cpobj','stfld','stsfld'] or op.startswith('stelem'):
  return op
 return None

def paths(m):
 ins=m['instructions'];by={i['offset']:k for k,i in enumerate(ins)};res=set();witness={}
 def go(k,ev,visited,trace):
  assert k not in visited,f'Loop in borrowed helper {name(m)}'
  assert 0<=k<len(ins)
  i=ins[k];op=i['opcode'];e=event(i);ev=ev+((e,) if e else ());trace=trace+[i['offset']];visited=visited|{k}
  if op in ['ret','throw','rethrow']:
   res.add(ev);witness.setdefault(ev,trace);return
  if op in ['br','br.s','leave','leave.s']:go(by[i['operand']],ev,visited,trace);return
  if op=='switch':
   for t in i['operand']:go(by[t],ev,visited,trace)
   go(k+1,ev,visited,trace);return
  if op.startswith(('beq','bne','bge','bgt','ble','blt','brfalse','brtrue')):
   go(by[i['operand']],ev,visited,trace);go(k+1,ev,visited,trace);return
  go(k+1,ev,visited,trace)
 go(0,(),set(),[])
 return res,witness

# Pure symbolic stack inspection of the straight-line pair storage primitive.
# This is static expression analysis of managed implementation IL, not running it.
def pair_expressions(m):
 stack=[];loc={};events=[];args=['checker','type','value']
 def pop(): assert stack,'IL stack underflow';return stack.pop()
 def argidx(i,prefix):return int(i['opcode'][len(prefix):]) if i['opcode'][len(prefix):].isdigit() else int(i['operand'])
 def binary(op,x,y):
  if isinstance(x,int) and isinstance(y,int): return {'add':lambda:x+y,'sub':lambda:x-y,'mul':lambda:x*y}[op]()
  return (op,x,y)
 for i in m['instructions']:
  op=i['opcode'];s=str(i['operand']);v=const(i)
  if v is not None:stack.append(v)
  elif op in ['nop']:pass
  elif op.startswith('ldarg.') or op in ['ldarg','ldarga','ldarga.s','ldarg.s']:
   idx=argidx(i,'ldarg.') if op.startswith('ldarg.') and op[6:].isdigit() else int(i['operand']);stack.append(args[idx])
  elif op.startswith('stloc.') or op in ['stloc','stloc.s']:
   idx=argidx(i,'stloc.');loc[idx]=pop()
  elif op.startswith('ldloc.') or op in ['ldloc','ldloc.s','ldloca','ldloca.s']:
   idx=argidx(i,'ldloc.') if op.startswith('ldloc.') else int(i['operand']);stack.append(loc[idx])
  elif op.startswith(('add','sub','mul')):
   y=pop();x=pop();stack.append(binary(op.split('.')[0],x,y))
  elif op in ['conv.u1','conv.u2','conv.i4','conv.u4']:
   x=pop();stack.append(('low8' if op=='conv.u1' else 'low16',x) if op in ['conv.u1','conv.u2'] else x)
  elif op=='dup':stack.append(stack[-1])
  elif op=='ldind.u1':
   ref=pop();assert ref[0]=='ref';stack.append(('read_byte',ref[1],ref[2]))
  elif op in ['call','callvirt']:
   if 'get_Item(Int32)' in s:
    index=pop();owner=pop();stack.append(('ref',owner,index))
   elif 'get_Length()' in s: stack.append(('length',pop()))
   elif 'Slice(Int32, Int32)' in s:
    length=pop();start=pop();owner=pop();stack.append(('slice',owner,start,length))
   elif 'Slice(Int32)' in s:
    start=pop();owner=pop();stack.append(('slice',owner,start))
   elif 'WriteUInt16LittleEndian(' in s:
    value=pop();dest=pop();events.append(('word',dest,value))
   else:raise AssertionError(f'Unexpected pair call {s}')
  elif op=='stind.i1':
   value=pop();dest=pop();events.append(('byte',dest,value))
  elif op=='ret':assert not stack
  else: raise AssertionError(f'Unexpected pair IL opcode {op}')
 count=('read_byte','checker',444)
 base=lambda x:('add',x,('mul',4,count))
 assert len(events)==3,f'Wrong pair write count {events}'
 for e,start,arg in zip(events[:2],[424,426],['type','value']):
  assert e[0]=='word' and e[1][0]=='slice' and e[1][1]=='checker' and e[1][2]==base(start) and e[2]==arg,('Pair store address/value mismatch',events)
 assert events[2]==('byte',('ref','checker',444),('low8',('add',count,1))),('Count not direct +1bc BYTE increment',events)
 return events

try:
 d=json.loads(a.dump.read_text());assemblyPath=str(a.assembly) if a.assembly else d['assembly'];pe=read_assembly(assemblyPath)
 assert d['assemblySha256']==pe['sha256'],'Actual assembly SHA mismatch'
 assert d['mvid']==pe['mvid'],'Actual PE Module MVID mismatch'
 methods=d['methods'];assert methods
 for m in methods:
  matches=[x for x in pe['methods'] if x['type']==m['type'] and x['name']==name(m) and x['rawIlSha256']==m['rawIlSha256']]
  assert len(matches)==1,f'Dump raw IL does not match one actual PE MethodDef: {m["signature"]}'
  verify_instruction_encoding(matches[0],m)
  assert [i['offset'] for i in m['instructions']]==sorted({i['offset'] for i in m['instructions']}),'Bad IL offset sequence'
 scalar=[m for m in methods if m['type'].endswith('Recovered_ScalarPairAttributeHelpers')]
 three=[m for m in methods if m['type'].endswith('Recovered_ThreePairAttributeHelper')]
 core=next(m for m in scalar if name(m)=='Recovered_AppendByteCount')
 tri=next(m for m in three if name(m)=='Recovered_Append' and 'UInt64 ByRef' not in m['signature'])
 pairs=[m for m in methods if name(m)=='Recovered_WritePendingPair'];assert len(pairs)==2
 pairout=[]
 for m in pairs:
  ps,_=paths(m);assert ps=={('cache16','cache16','stind.i1')},f'Pair primitive store order/width changed: {ps}'
  pairout.append({'type':m['type'],'rawIlSha256':m['rawIlSha256'],'expressions':pair_expressions(m)})
 cp,cw=paths(core)
 required={(c,'pair') for c in ['cache16','cache32','cacheSign64']}|{('stind.i1','stind.i1','pair')}
 required |= {('pair',)+p for p in list(required)}
 # The CFG enumerates even impossible Mapping.Kind values. Those default paths
 # are pair-only, and are excluded by the private immutable enum mappings in all
 # six public entrypoints. Dynamic oracle covers every valid selector; source and
 # actual public mapping IL are retained for independent manual verification.
 permitted=required|{(),('pair',),('pair','pair')}
 assert required<=cp and cp<=permitted,f'Unexpected scalar effect paths {sorted(cp)}'
 tp,tw=paths(tri);assert tp=={(),('cache64','pair','pair','pair')},f'Three-pair write order changed: {tp}'
 # Sign extension must be explicit before the actual Int64 writer call.
 ci=core['instructions'];q=next(k for k,i in enumerate(ci) if 'WriteInt64LittleEndian' in str(i['operand']))
 assert [i['opcode'] for i in ci[q-2:q]]==['ldarg.1','conv.i8'],'Signed32-to64 cache extension changed' # CIL uint/int share int32 stack type; conv.i8 sign-extends.
 # The split cache has two same-width writes. Their offset/value ordering cannot
 # be distinguished by effect tags alone, so bind both actual IL sequences.
 sw=next(i for i in ci if i['opcode']=='switch');splitStart=sw['operand'][3]
 k=next(k for k,i in enumerate(ci) if i['offset']==splitStart);section=[];stores=0
 for i in ci[k:]:
  section.append(i)
  if i['opcode']=='stind.i1':stores+=1
  if stores==2:break
 expectedOps=['ldarga.s','ldarga.s','call','call','ldarg.1','ldc.i4.8','shr.un','conv.u1','stind.i1','ldarga.s','ldarga.s','call','ldc.i4.1','add.ovf','call','ldarg.1','conv.u1','stind.i1']
 assert [i['opcode'] for i in section]==expectedOps,'Split-cache high/low store sequence changed'
 assert [section[k]['operand'] for k in [0,1,9,10]]==[2,3,2,3]
 assert all('get_Offset()' in section[k]['operand'] for k in [2,11])
 assert all('get_Item(Int32)' in section[k]['operand'] for k in [3,14])
 # Public entries never invoke legacy ref-int body, directly write memory, or call
 # an external callback. All writes are confined to core + primitive or three.
 entries=[m for m in scalar if re.fullmatch('Recovered_Append[0-9a-f]+',name(m)) and m['signature'].count(',')==2]
 assert len(entries)==6
 spec=json.loads((pathlib.Path(__file__).resolve().parent/'SOURCE_CONTRACT.json').read_text())['mapping']
 mappingProof=[]
 for m in entries:
  h=name(m).removeprefix('Recovered_Append');ctor=[];ins=m['instructions']
  for k,i in enumerate(ins):
   if i['opcode']=='newobj':
    assert 'Mapping::Void .ctor(Int32, CacheKind, UInt16)' in str(i['operand'])
    args=tuple(const(v) for v in ins[k-3:k]);assert all(v is not None for v in args)
    assert args[1] in range(4),'Public entry creates invalid Mapping.Kind'
    ctor.append(args)
  expected=[(row[1],{2:0,4:1,8:2,0:3}[row[2]],row[3] or 0) for row in spec[h]]
  assert sorted(ctor)==sorted(expected),f'Actual mapping constructor constants differ from frozen source: {h}'
  mappingProof.append({'helper':h,'constructorArguments':ctor})
 actualCore=[m for m in pe['methods'] if m['name']=='Recovered_AppendByteCount']
 assert len(actualCore)==1 and actualCore[0]['flags']&7==1,'Core is not private'
 for m in entries:
  assert all(event(i) is None for i in m['instructions']),f'Public mapping writes state: {name(m)}'
  calls=[str(i['operand']) for i in m['instructions'] if i['opcode'] in ['call','callvirt']]
  assert sum('Recovered_AppendByteCount(' in x for x in calls)==1
  assert not any('Recovered_Append(' in x for x in calls),'Legacy ref-int copyback path used'
 # No unexpected write primitive/copy operation or observer in the reachable path.
 allowed=['Recovered_AppendByteCount(','Recovered_WritePendingPair(','New_ValidateChecker(','get_Length()','get_Item(Int32)','Slice(Int32','get_Offset()','get_HighType()','get_Kind()','WriteUInt16LittleEndian(','WriteUInt32LittleEndian(','WriteInt64LittleEndian(','WriteUInt64LittleEndian(']
 reachable=entries+[core,tri]+pairs+[m for m in scalar if name(m)=='New_ValidateChecker']
 for m in reachable:
  for i in m['instructions']:
   if i['opcode'] in ['call','callvirt']:
    assert any(x in str(i['operand']) for x in allowed),f'Unexpected external call {name(m)}: {i}'
   assert i['opcode'] not in ['cpblk','initblk','cpobj','stobj','stsfld','stfld','calli'],f'Unexpected indirect/copy write {i}'
 out={'result':'PASS','scope':'Static control-flow and symbolic storage-expression audit of compiled managed IL, bound to actual PE MethodDef hashes/MVID. Not a runtime store trace or JIT/concurrency guarantee.','dumpPath':str(a.dump.resolve()),'dumpSha256':hashlib.sha256(a.dump.read_bytes()).hexdigest(),'assemblyPath':assemblyPath,'originalDumpAssemblyPath':d['assembly'],'assemblySha256':pe['sha256'],'mvid':pe['mvid'],'methodDefBodiesVerified':len(methods),'scalarEffectPaths':[{'events':list(k),'ilOffsets':cw[k]} for k in sorted(cp)],'threeEffectPaths':[{'events':list(k),'ilOffsets':tw[k]} for k in sorted(tp)],'pairPrimitives':pairout,'newPublicScalarEntries':len(entries),'actualPublicMappingConstantProof':mappingProof,'invalidEnumPaths':'Static CFG includes unreachable private Mapping.Kind defaults. Six public immutable mappings produce only four defined enum values; production source mapping and all valid selectors independently checked.'};rc=0
except Exception as e:out={'result':'FAIL','dumpPath':str(a.dump),'error':str(e)};rc=1
if a.output:a.output.write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps(out,indent=2));sys.exit(rc)
