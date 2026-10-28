"""Static original-byte/source-span verification. Never runs or emulates GS.
Optional to building/running the pure .NET suite. Requires authorized original
ELF via --elf or GS_AI_INPUT_DIR, plus existing Python/readelf/objdump.
"""
from pathlib import Path
import argparse,hashlib,json,os,re,subprocess

ROOT=Path(__file__).resolve().parent
parser=argparse.ArgumentParser()
parser.add_argument('--elf',type=Path)
args=parser.parse_args()
elf=args.elf
if elf is None:
    folder=os.environ.get('GS_AI_INPUT_DIR')
    if not folder:parser.error('Supply separately authorized ELF with --elf or GS_AI_INPUT_DIR; no download is attempted.')
    elf=Path(folder)/'derived.data'
sha=lambda b:hashlib.sha256(b).hexdigest()
data=elf.read_bytes();source=json.loads((ROOT/'source-map.json').read_text())
assert sha(data)==source['derivedElfSha256']
spans=source['sourceSpans'];wanted={(int(s['start'],16),int(s['endExclusive'],16))for s in spans}
assert len(wanted)==4 and sum(s['bytes']for s in spans)==1186
found=set()
with subprocess.Popen(['readelf','--debug-dump=frames',str(elf)],stdout=subprocess.PIPE,text=True)as process:
    for line in process.stdout:
        match=re.search(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',line)
        if match:
            pair=tuple(int(x,16)for x in match.groups())
            if pair in wanted:found.add(pair)
    assert process.wait()==0
assert found==wanted
instructions={};calls=[];branches=[]
for s in spans:
    start,end=int(s['start'],16),int(s['endExclusive'],16)
    offset=int(s['fileOffset'],16)
    assert sha(data[offset:offset+s['bytes']])==s['sha256']
    stored=(ROOT/s['asmFile']).read_bytes();assert sha(stored)==s['asmSha256']
    text=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={start}',
        f'--stop-address={end}',str(elf)],text=True)
    text=re.sub(r' <[^>]+>','',text).replace(str(elf),'hash-verified-derived-ELF')
    assert text.encode()==stored
    for line in text.splitlines():
        parts=line.split('\t')
        if len(parts)<3 or not re.match(r'^\s*[0-9a-f]+:$',parts[0])or not parts[2].strip():continue
        pc=int(parts[0].strip()[:-1],16);instruction=parts[2].strip();instructions[pc]=instruction
        event={'pc':hex(pc),'fde':s['start'],'hex':bytes.fromhex(parts[1]).hex(),'instruction':instruction}
        if instruction.startswith('call '):calls.append(event)
        elif re.match(r'^j(?!mp)[a-z]+\s',instruction):branches.append(event)

critical={
0x641ada:'mov    rdx,QWORD PTR [rax]',0x641ae1:'mov    eax,DWORD PTR [rax+0x74]',
0x641af9:'mov    rdx,QWORD PTR [rax+0x18]',0x641b01:'mov    eax,DWORD PTR [rax+0x7c]',
0x641b78:'mov    eax,DWORD PTR [rax+rdx*4+0x8]',0x641b7e:'js     641c12',
0x641b88:'mov    rdx,QWORD PTR [rax+0x18]',0x641b90:'mov    rcx,QWORD PTR [rax+0x18]',
0x641b98:'mov    eax,DWORD PTR [rax+0x7c]',0x641bb2:'mov    eax,DWORD PTR [rax+rcx*4+0x8]',
0x641c00:'jge    641c13',0x642340:'mov    DWORD PTR [rax],0xffff',
0x642358:'call   5ffc8a',0x642364:'call   4f23a8',0x642376:'mov    edx,DWORD PTR [rax+0x18]',
0x64238c:'call   4bb42e',0x6423a7:'call   4b9eca',0x6423d0:'call   4d48bc',
0x6423de:'call   4d48bc',0x6423f7:'call   4c8f0a',0x642417:'call   4c8dc8',
0x642431:'jne    64244a',0x64243a:'call   5d0b00',0x642463:'call   4d4906',
0x642481:'call   4d4906',0x6424a5:'call   4d483a',0x6424c9:'call   5ffc8a',
0x642500:'jge    642533',0x64250b:'jle    642533',0x642514:'mov    DWORD PTR [rax],edx',
0x64253a:'call   4f230c',0xe0a690:'call   641c32',0xe0a6ac:'call   4d48e2',0xe0a6cc:'call   4d48bc'}
for pc,want in critical.items():assert instructions[pc]==want,(hex(pc),instructions[pc])
boundary=json.loads((ROOT/'native-boundary-map.json').read_text())
assert len(boundary['members'])==20
assert all(not m['implementationProvided']and not m['defaultImplementationProvided']for m in boundary['members'])
test=json.loads((ROOT/'tests/trace-result.json').read_text())
assert test['status']=='PASS' and test['scenarios']==29 and test['assertions']==29
assert test['strictBoundaryCalls']==700 and test['strictNativeCalls']==375
assert test['expectedRejectedUnscriptedAttempts']==1
assert not test['originalExecuted'] and not test['originalEmulated']
assert sum(c['strictBoundaryCalls']for c in test['cases'])==700
notes={
0x641b7e:('First neighbor read signed negative skips slot; zero is admitted',['regional-rereads-final-wrapper-','empty-region-']),
0x641c00:('New list distance >= prior best retains earlier region',['regional-rereads-final-wrapper-','cross-region-ties-']),
0x641c20:('Exactly slots0..7 in increasing source order',['regional-rereads-final-wrapper-','empty-region-']),
0x64239a:('Null pool result skips all candidate getters',['reject-stage-0','kind13-relation-']),
0x6423b4:('Excluded UID equality skips kind/relation',['reject-stage-1','explicit-excluded-uid-','kind13-relation-']),
0x6423c7:('Actor+15c !=13 uses pointer relation, otherwise target-index first',['kind13-relation-']),
0x642427:('No relation-mask overlap skips gate/action/attribute/position',['reject-stage-2','kind13-relation-']),
0x642431:('Nonzero allowWithoutGate skips gate call',['nonzero-gate-bypass-','kind13-relation-']),
0x642441:('Nonzero candidate gate permits later tests',['reject-stage-3','kind13-relation-']),
0x642451:('Propagated gate-rejection boolean skips remaining candidate work',['reject-stage-3','kind13-relation-']),
0x64246f:('Action5 nonzero rejects before Action6',['reject-stage-4','kind13-relation-']),
0x64248d:('Action6 nonzero rejects before attribute',['reject-stage-5','kind13-relation-']),
0x6424b5:('AttributeC2 low bit rejects; even negative passes',['reject-stage-6','nonzero-gate-bypass-']),
0x642500:('Signed wrapped Manhattan must be strictly inside vision',['vision-','abs-int-min','sum-overflow']),
0x64250b:('Must be strictly below signed best, initially65535; ties retain first',['cap-','list-tie-or-nearer-']),
0x64254d:('Null node terminates, otherwise process current then fetch Next',['empty-list-','next-fetched-']),
0xe0a69e:('Null final winner skips flags and index',['empty-region-','regional-rereads-final-wrapper-']),
0xe0a6b3:('Final winner80000 rejects without rerunning search',['regional-rereads-final-wrapper-0','regional-rereads-final-wrapper-1']),
0xe0a6c3:('Propagated final validity controls index getter',['empty-region-','regional-rereads-final-wrapper-'])}
assert {int(b['pc'],16)for b in branches}==set(notes)
case_names=[c['name']for c in test['cases']]
for b in branches:
    meaning,prefixes=notes[int(b['pc'],16)];references=[]
    for prefix in prefixes:
        selected=[name for name in case_names if name.startswith(prefix)]
        assert selected,prefix;references.extend(selected)
    b.update({'reviewMeaning':meaning,'caseReferences':sorted(set(references)),
        'reviewKind':'paired logical fixture outcomes; not measured machine coverage','nativeBranchObserved':False})
checked=[]
for rel in ['src/ActiveSearchCore.cs','src/SearchBoundaries.cs','tests/Program.cs','tests/ScriptedSearch.cs']:
    b=(ROOT/rel).read_bytes();checked.append({'path':rel,'bytes':len(b),'sha256':sha(b)})
result={'status':'PASS','sourceElfSha256':sha(data),'sourceSpans':spans,
    'freshReadelfFdesMatch':True,'asmBytesCompared':1186,'calls':calls,'conditionalBranches':branches,
    'criticalInstructions':{hex(k):v for k,v in critical.items()},'compiledSources':checked,
    'requiredNativeOrRootMethods':13,'requiredStorageMemberSignatures':7,
    'pureScenarios':29,'pureAssertions':29,'strictQueuedBoundaryCalls':700,'strictQueuedNativeCalls':375,
    'expectedRejectedUnscriptedAttempts':1,'originalExecuted':False,'originalEmulated':False,
    'scope':'Original-byte checks plus source/input traces, not measured native branch coverage or formal equivalence'}
(ROOT/'evidence/verified-search-map.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({'status':'PASS','fdes':4,'sourceBytes':1186,'decodedCalls':len(calls),
    'conditionalBranches':len(branches),'criticalInstructions':len(critical),
    'pureScenarios':29,'strictQueuedBoundaryCalls':700,'originalExecuted':False}))
