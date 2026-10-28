"""Independent native branch/observation audit. No author test/verification code
is imported. Only frozen provenance/source bytes are consumed. No GS execution.
"""
from pathlib import Path
import argparse,hashlib,json,re,struct,subprocess
P=Path(__file__).resolve().parent
q=argparse.ArgumentParser();q.add_argument('--elf',type=Path,required=True);q.add_argument('--source-package',type=Path,required=True);args=q.parse_args()
sha=lambda x:hashlib.sha256(x).hexdigest()
b=args.elf.read_bytes();assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
manifest=(args.source_package/'manifest.json').read_bytes();assert sha(manifest)=='9a9ba9990892ec7af8e6a4a2a6b1adc2ff405b790d0387760e541554c188c69a'
old=json.loads(manifest)
for row in old['files']:
    data=(args.source_package/row['path']).read_bytes();assert len(data)==row['bytes'] and sha(data)==row['sha256']
for file in ('ActiveSearchCore.cs','SearchBoundaries.cs'):
    assert (P/'frozen-input'/file).read_bytes()==(args.source_package/'src'/file).read_bytes()
ph=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54)
segs=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size)for i in range(n)]
def offset(va):
    for kind,flags,o,v,unused,fs,ms,align in segs:
        if kind==1 and v<=va<v+fs:return o+va-v
    raise AssertionError(hex(va))
def decode(a,z):
    text=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(args.elf)],text=True)
    text=re.sub(r' <[^>]+>','',text).replace(str(args.elf),'hash-verified-derived-ELF')
    rows=[]
    for line in text.splitlines():
        parts=line.split('\t')
        if len(parts)<3 or not re.match(r'^\s*[0-9a-f]+:$',parts[0])or not parts[2].strip():continue
        rows.append({'pc':int(parts[0].strip()[:-1],16),'hex':bytes.fromhex(parts[1]).hex(),'instruction':parts[2].strip()})
    return text,rows
spans=[(0x641c32,0x641c74),(0x641ab4,0x641c31),(0x6422fe,0x64255e),(0xe0a656,0xe0a6d9)]
fde=set()
with subprocess.Popen(['readelf','--debug-dump=frames',str(args.elf)],stdout=subprocess.PIPE,text=True)as proc:
    for line in proc.stdout:
        match=re.search(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',line)
        if match:fde.add(tuple(int(x,16)for x in match.groups()))
    assert proc.wait()==0
assert all(span in fde for span in spans)
instructions={};branches=[];calls=[];pins=[]
for a,z in spans:
    text,rows=decode(a,z);assert text==(args.source_package/f'evidence/{a:x}.asm').read_text()
    pins.append({'start':hex(a),'endExclusive':hex(z),'bytes':z-a,'fileOffset':hex(offset(a)),'sha256':sha(b[offset(a):offset(a)+z-a])})
    for row in rows:
        instructions[row['pc']]=row
        event={**row,'pc':hex(row['pc']),'fde':hex(a)}
        if re.match(r'^j(?!mp)[a-z]+\s',row['instruction']):branches.append(event)
        elif row['instruction'].startswith('call '):calls.append(event)
assert len(branches)==19 and len(calls)==20
# Independent annotations, not Phase14 author's branch/case annotations.
notes={
0x641b7e:('signed JS: negative first neighbor skips; zero is not negative','neighbor-and-base-rereads'),
0x641c00:('signed JGE: equal/worse list result retains earlier region','independent-cross-region-tie'),
0x641c20:('slot loop permits0..7 and terminates after8','neighbor-and-base-rereads'),
0x64239a:('pool null skips UID and every candidate gate','independent-rejection-pool'),
0x6423b4:('UID bitwise equality with excludedUID skips kind and relation','independent-rejection-uid'),
0x6423c7:('opaque actor+15c !=13 takes pointer relation, ==13 index relation','out-of-domain-outBest-aliases'),
0x642427:('relation-mask zero skips gate/action/attribute/position','independent-rejection-relation'),
0x642431:('nonzero allow parameter skips candidate gate call','independent-nonzero-bypass'),
0x642441:('nonzero candidate gate admits later checks','independent-rejection-gate'),
0x642451:('materialized rejection bool branches to common next','independent-rejection-gate'),
0x64246f:('Action5 nonzero skips Action6 and remaining checks','independent-rejection-action5'),
0x64248d:('Action6 nonzero skips attr/position','independent-rejection-action6'),
0x6424b5:('attributeC2 bit0 set rejects','independent-rejection-attr'),
0x642500:('signed32 JGE excludes distance==vision','vision-equality-rejects'),
0x64250b:('signed32 JLE excludes best<=distance, initial best DWORD65535','65535-is-exclusive-signed-best'),
0x64254d:('null link ends; nonnull processes next candidate','next-not-prefetched'),
0xe0a69e:('null final winner skips flag getter','independent-outer-empty-True'),
0xe0a6b3:('nonzero winner mask80000 returns0, no retry edge','final-winner-not-prefilter'),
0xe0a6c3:('materialized winner validity guards Index getter','independent-outer-empty-')}
assert set(notes)=={int(x['pc'],16)for x in branches}
test=json.loads((P/'counterexamples.json').read_text());assert test['status']=='PASS' and test['scenarios']==24 and test['explicitChecks']==75
names=[c['name']for c in test['cases']]
for row in branches:
    meaning,prefix=notes[int(row['pc'],16)];refs=[name for name in names if name.startswith(prefix)];assert refs,prefix
    row.update({'independentReview':meaning,'caseReferences':refs,'nativeBranchExecuted':False,
        'coverageLimit':'selected hypothetical inputs, not all values/side effects/ABI shapes'})
critical={0x642340:('c700ffff0000','mov    DWORD PTR [rax],0xffff'),
0x6424fd:('3b459c','cmp    eax,DWORD PTR [rbp-0x64]'),
0x642500:('7d31','jge    642533'),0x642508:('3b45e8','cmp    eax,DWORD PTR [rbp-0x18]'),
0x64250b:('7e26','jle    642533'),
0x641b15:('488d7dc8','lea    rdi,[rbp-0x38]'),0x641bc7:('488d7dcc','lea    rdi,[rbp-0x34]')}
for pc,(raw,op)in critical.items():assert instructions[pc]['hex']==raw and instructions[pc]['instruction']==op
read_order={
 'world_capture':['0x641ad3','0x641ada','0x641ae1','0x641ae6'],
 'own_region':['0x641af9','0x641b01','0x641b06','0x641b11','0x641b3d'],
 'neighbor_guard':['0x641b56','0x641b5e','0x641b78','0x641b7e'],
 'neighbor_second_read':['0x641b88','0x641b90','0x641b98','0x641bb2','0x641bb8','0x641bc3','0x641bef'],
 'list_start':['0x642340','0x642358','0x642364'],
 'candidate_prefix':['0x642376','0x64238c','0x6423a7','0x6423be'],
 'special_relation':['0x6423d0','0x6423de','0x6423f7'],
 'pointer_relation':['0x642417'],
 'ordered_gates':['0x64243a','0x642463','0x642481','0x6424a5','0x6424c9'],
 'distance_store_then_next':['0x6424ce','0x6424d4','0x6424e7','0x6424f4','0x642500','0x64250b','0x642514','0x64251a','0x64253a'],
 'final_winner':['0xe0a675','0xe0a690','0xe0a6ac','0xe0a6cc']}
for group,pcs in read_order.items():read_order[group]=[{**instructions[int(pc,16)],'pc':pc}for pc in pcs]
# Next target pins only. No recovered implementation or full relation table dump.
nextpins=[]
for a,z in [(0x4c8dc8,0x4c8f09),(0x96a358,0x96a490)]:
    assert (a,z)in fde;text,rows=decode(a,z)
    path=f'next-{a:x}.asm';(P/path).write_text(text)
    nextpins.append({'start':hex(a),'endExclusive':hex(z),'bytes':z-a,'sha256':sha(b[offset(a):offset(a)+z-a]),
        'fileOffset':hex(offset(a)),'asmFile':path,'asmSha256':sha(text.encode()),
        'directCalls':[{'pc':hex(r['pc']),'instruction':r['instruction']}for r in rows if r['instruction'].startswith('call ')]})
reloc=[x.strip()for x in subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()if '0000000001e89fb0 'in x]
symbol=[x.strip()for x in subprocess.check_output(['readelf','-Ws',str(args.elf)],text=True).splitlines()if x.rstrip().endswith(' g_cNpcToOthersRelation')]
assert len(reloc)==len(symbol)==1 and '0000000001e94e60' in reloc[0] and '1024 OBJECT' in symbol[0]
out={'status':'PASS','sourceElfSha256':sha(b),'frozenSearchManifestSha256':sha(manifest),'frozenSearchListedFilesUnchanged':len(old['files']),
 'sourceSpans':pins,'branches':branches,'calls':calls,'readOrder':read_order,
 'criticalWidthSignednessAndOutSlots':{hex(k):{'hex':v[0],'instruction':v[1]}for k,v in critical.items()},
 'independentScenarios':24,'independentChecks':75,'authorTestsImported':False,'ordinaryDomainMismatchFound':False,
 'nextTargets':nextpins,'nextTableRelocation':reloc[0],'nextTableSymbol':symbol[0],
 'nextTargetScope':'Proposal pins only; original 1024-byte relation table not exported; no new recovered source implementation.',
 'originalExecuted':False,'originalEmulated':False,'formalEquivalenceProven':False}
(P/'native-audit.json').write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps({'status':'PASS','auditedFdes':4,'branches':19,'calls':20,'sourceBytes':1186,
 'independentScenarios':24,'independentChecks':75,'nextTargetBytes':633,'originalExecuted':False}))
