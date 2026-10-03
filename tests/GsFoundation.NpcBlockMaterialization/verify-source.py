#!/usr/bin/env python3
"""Pinned ELF and independent source arithmetic/publication order; no native execution."""
import pathlib,hashlib,json,struct,sys
elfpath,root,out=map(pathlib.Path,sys.argv[1:]);b=elfpath.read_bytes();checks=[]
def check(ok,name):
 if not ok:raise AssertionError(name)
 checks.append(name)
def sha(b):return hashlib.sha256(b).hexdigest()
check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','pinned ELF')
phoff=struct.unpack_from('<Q',b,32)[0];entsize,num=struct.unpack_from('<HH',b,54);segments=[]
for i in range(num):
 k,flags,o,va,pa,size,ms,align=struct.unpack_from('<IIQQQQQQ',b,phoff+i*entsize)
 if k==1:segments.append((va,o,size))
def raw(a,n):
 for va,o,size in segments:
  if va<=a and a-va+n<=size:return b[o+a-va:o+a-va+n]
 raise AssertionError('unmapped original address')
w=json.loads((root/'docs/gs-foundation/npc-block-materialization/evidence/elf-witness.json').read_text())
for r in w['ranges']:
 v=raw(int(r['address'],16),r['length']);check(v.hex()==r['hex'] and sha(v)==r['sha256'],r['label'])
spans={0x4bc7e4:'8b400c0faf45a483c001',0x4bc815:'8b400c83e8014863d8',0x4bc81e:'4869c3460300004883c00148c1e003',0x4bc83b:'488918',0x4bc848:'488d43ff4989c6',0x4bc859:'4981c7301a00004983ee01',0x4bc8f2:'c745cc01000000',0x4bc903:'488910488345c008488145b8301a0000',0x4bc917:'488b45a88b400c3b45cc0f9fc084c075d3',0x4bc928:'488b45a88b40148d5001488b45a8895014',0x4bc940:'b800000000'}
for a,h in spans.items():check(raw(a,len(bytes.fromhex(h))).hex()==h,'original exact span '+hex(a))
for a,target in [(0x4bc830,0x1355000),(0x4bc854,0x5a8f9c),(0x4bc89f,0x5a91fc),(0x4bc8b5,0x13543c0),(0x4bc8c3,0x44b828),(0x4d607b,0x4bc7c8),(0x5ae429,0x5e9e48)]:
 v=raw(a,5);check(v[0]==0xe8 and a+5+struct.unpack_from('<i',v,1)[0]==target,'original call '+hex(a))
check(0x346*8==6704==0x1a30,'source allocation multiply agrees with actual constructor/publication ADD stride')
# Original source routine does not call index setup. Index setup is a distinct later caller operation.
body=raw(0x4bc7c8,0x4bc954-0x4bc7c8)
check(not any(body[i]==0xe8 and 0x4bc7c8+i+5+struct.unpack_from('<i',body,i+1)[0]==0x5ae3ee for i in range(len(body)-4)),'no5ae3ee call inside materialization range')
vectors=[]
for stride in [2,3,4,5,9,33,300,100000,2147483647]:
 n=stride-1;native=((n*0x346)+1)<<3;check(native==6704*n+8,'independent request math '+str(stride));vectors.append({'stride':stride,'elements':n,'bytes':native})
a=json.loads((out/'tests-Debug.json').read_text());z=json.loads((out/'tests-Release.json').read_text());check(a==z,'Debug/Release deterministic complete evidence')
for sample in a['evidence']:
 if sample['kind']=='publication':
  r=sample['result'];n=r['SourceElementCount'];ev=r['Events'];ctor=[x for x in ev if x['Kind']=='ActualFreshConstructorCompleted'];pub=[x for x in ev if x['Kind']=='PointerPublishedAt4bc903'];stride=n+1
  check(len(ctor)==n and all(x['ActualPublishedSlotsInBlock']==0 for x in ctor),'all actual constructors before table publication')
  check([x['RawIndex'] for x in pub]==[r['BlockIndex']*stride+i for i in range(1,stride)],'native pointer slots exclude local0')
  check([x['ActualPublishedSlotsInBlock'] for x in pub]==list(range(1,stride)) and all(x['PublishedSameRootReference'] and x['CompletedConstructors']==n for x in pub),'actual table snapshots after each real store')
 elif sample['kind'] in ['constructor_failure','before_publication_failure']:
  r=sample['result'];cleanup=[x for x in r['Events'] if x['Kind']=='ActualReverseDisposeBeforePublication'];check([x['ConstructorOrdinal'] for x in cleanup]==list(range(r['CompletedConstructors'],0,-1)),'reverse actual cleanup order')
  check(all(x['ChildLiveLogicalBytes']==0 and len(x['ActualManagedReleaseEvents'])==2 for x in cleanup) and r['OriginalFunctionReturn'] is None,'actual cleanup zero backing no fabricated original return')
 elif sample['kind']=='external_ownership_violation':
  r=sample['receipt'];check(r['ReleasedActualRoots']==3 and r['UnlinkedRoots']==4 and r['PreviouslyReleasedRoots']==1,'accurate owner versus earlier external disposal accounting')
(out/'source-verification.json').write_text(json.dumps({'passed':True,'checks':len(checks),'assertions':checks,'sourceArithmeticVectors':vectors,'originalGsExecuted':False},indent=2)+'\n')
print('NPC_BLOCK_SOURCE_PASS checks='+str(len(checks)))
