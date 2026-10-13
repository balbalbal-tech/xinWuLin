#!/usr/bin/env python3
"""Pin existing source evidence/API identities; statically check original asm bytes.
No candidate composition read, no SDK, no ELF execution/emulation and no uploads.
"""
import datetime,hashlib,json,pathlib,re,struct,gzip
HERE=pathlib.Path(__file__).resolve().parent;ROOT=HERE.parent
paths={}
def add(path,role):
    p=ROOT/path;assert p.is_file(),p
    b=p.read_bytes();d={'path':str(p.relative_to(ROOT)),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'role':role}
    if p.suffix=='.gz':
        raw=gzip.decompress(b);d.update(raw_bytes=len(raw),raw_sha256=hashlib.sha256(raw).hexdigest())
    paths[d['path']]=d

for n in [0,1,2,3,4,5,6,7,9]:
    base=ROOT/f'gs-slot{n}-readiness-20261013'
    for name in ['CONTRACT.json','EVIDENCE.json','REPORT.md']:
        if (base/name).exists():add(str((base/name).relative_to(ROOT)),'original_source_contract')
    for p in sorted((base/'asm').glob('*.asm')):add(str(p.relative_to(ROOT)),'original_machine_bytes')
    p=base/('spec_oracle.py' if n==0 else 'oracle/source_model.py' if n==7 else 'oracle/oracle_model.py')
    if p.exists():add(str(p.relative_to(ROOT)),'independent_source_model')
for name in ['REPORT.md','TEST_MATRIX.json','STATIC_VERIFICATION.json','DEPENDENCIES.json','ADAPTER_SOURCE_MATRIX.json']:
    add('gs-checker-composition-readiness-20261013/'+name,'composition_source_readiness')
for base,names in {
'gs-byte-count-helper-review-20261013':['SOURCE_CONTRACT.json','FREEZE.json','FINAL_REVIEW_MANIFEST.json','IL_REVIEW.json'],
'gs-inplace-caller-review-20261013':['FREEZE.json','SOURCE_INPUTS.json','VERIFICATION_RESULT.json','source.inputs.jsonl.gz','source.expected.jsonl.gz'],
'gs-relation-vector-binding-review-20261013':['ORACLE_FREEZE.json','VERIFICATION_RESULT.json','oracle/source_binding_model.py','oracle/reset-source-contract.json','oracle/binding_cases.json','oracle/binding_expected.json'],
'gs-slot0-readiness-20261013':['ORACLE_FREEZE.json','oracle-fixtures.json.gz'],
'gs-slot4-readiness-20261013/oracle':['RESET_SPEC.json'],
'gs-checker-routing-readiness-20261013':['CONTRACT.json','EVIDENCE.json','ORACLE_FREEZE.json','SPLIT_FREEZE.json','MANIFEST.json','spec_oracle.py','oracle-fixtures.json.gz','review/CANDIDATE_REVIEW_RESULT.json'],
'gs-attribute-helper-closure-20261013/helpers':['CONTRACT.json','EVIDENCE.json'],
'gs-attribute-helper-closure-20261013/init':['INIT_CONTRACT.json'],
}.items():
    for name in names:add(base+'/'+name,'frozen_component_source_proof')
for base in ['gs-checker-routing-readiness-20261013/asm','gs-attribute-helper-closure-20261013/helpers/asm','gs-attribute-helper-closure-20261013/init/evidence']:
    for p in sorted((ROOT/base).glob('*.asm')):add(str(p.relative_to(ROOT)),'original_machine_bytes')
add('gs-checker-tick-contract-20261013/evidence/52f1e4-checker-constructor.asm','original_machine_bytes')
add('gs-checker-tick-contract-20261013/evidence/5317c6-slot8-empty.asm','original_machine_bytes')
add('gs-attribute-core-candidate-20261013/overlay/docs/gs-attribute-packet-core-20261013/evidence/53326c.asm','original_machine_bytes')
production={
 'GsFoundation.AttributePackets':[
 'gs-attribute-core-candidate-20261013/overlay/server/GS/AttributePackets/Recovered_RawAttributePair.cs',
 'gs-attribute-core-candidate-20261013/overlay/server/GS/AttributePackets/Recovered_S2C34Encoder.cs',
 'gs-byte-count-helpers-candidate-20261013/overlay/server/GS/AttributePackets/Recovered_ThreePairAttributeHelper.cs'],
 'GsFoundation.ScalarPairAttributeHelpers':['gs-byte-count-helpers-candidate-20261013/overlay/server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs'],
 'GsFoundation.IndexedAttributeHelpers':['gs-indexed-attribute-core-candidate-20261013/overlay/server/GS/IndexedAttributeHelpers/Recovered_IndexedAttributeHelpers.cs'],
 'GsFoundation.CheckerDrain':['gs-checker-drain-core-candidate-20261013/overlay/server/GS/CheckerDrain/Recovered_CheckerDrain.cs'],
 'GsFoundation.Slot0AttributeCaller':['gs-slot0-caller-core-candidate-20261013/overlay/server/GS/Slot0AttributeCaller/Recovered_Slot0AttributeCaller.cs'],
 'GsFoundation.Slot9AttributeCaller':['gs-slot9-caller-core-candidate-20261013/overlay/server/GS/Slot9AttributeCaller/Recovered_Slot9AttributeCaller.cs'],
 'GsFoundation.InplaceAttributeCallers':['gs-inplace-callers-candidate-20261013/overlay/server/GS/InplaceAttributeCallers/'+f for f in ['IRecovered_CheckerRawMemory.cs','Recovered_InplaceAttributeCallers.cs','GsFoundation.InplaceAttributeCallers.csproj']],
 'GsFoundation.RelationVectorBinding':[
 'gs-relation-vector-binding-candidate-20261013/overlay/server/GS/RelationVectorBinding/'+f for f in ['New_RelationVectorBinding.cs','Recovered_BoundSlot7RelationCaller.cs','GsFoundation.RelationVectorBinding.csproj']]+[
 'gs-slot7-caller-core-candidate-20261013/overlay/server/GS/Slot7RelationCaller/Recovered_Slot7RelationCaller.cs',
 'gs-cache-reset-core-candidate-20261013/overlay/server/GS/CacheReset/Recovered_CheckerDataReset.cs'],
 'GsFoundation.CheckerRouting':['gs-checker-routing-candidate-20261013/overlay/server/GS/CheckerRouting/'+f for f in ['Recovered_CheckerRoutingSource.cs','GsFoundation.CheckerRouting.csproj']],
}
for asm,ps in production.items():
    for p in ps:add(p,'reviewed_component_api_and_source_identity');paths[p]['assembly_owner']=asm
elf=ROOT/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf'
h=hashlib.sha256()
with elf.open('rb') as f:
    for chunk in iter(lambda:f.read(1024*1024),b''):h.update(chunk)
    elfhash=h.hexdigest();assert elfhash=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
    f.seek(0);head=f.read(64);ph=struct.unpack_from('<Q',head,32)[0];sz,nn=struct.unpack_from('<HH',head,54);segs=[]
    for i in range(nn):
        f.seek(ph+i*sz);typ,fl,off,va,pa,fs,ms,al=struct.unpack('<IIQQQQQQ',f.read(56))
        if typ==1:segs.append((va,va+fs,off))
    lines=bytes_=files=0
    for row in paths.values():
        if row['role']!='original_machine_bytes':continue
        files+=1
        for line in (ROOT/row['path']).read_text().splitlines():
            m=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}(?:[ \t]+|$))+)',line)
            if not m:continue
            va=int(m[1],16);b=bytes.fromhex(m[2]);seg=next((x for x in segs if x[0]<=va and va+len(b)<=x[1]),None);assert seg
            f.seek(seg[2]+va-seg[0]);assert f.read(len(b))==b,(row['path'],hex(va));lines+=1;bytes_+=len(b)
result={'schema':'checker-composition-source-identity-v1','created_at_utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),
        'original_elf':{'path':str(elf.relative_to(ROOT)),'bytes':elf.stat().st_size,'sha256':elfhash},
        'static_machine_byte_check':{'status':'PASS','asm_files':files,'lines':lines,'bytes':bytes_},
        'component_production_read_before_freeze':True,'new_composition_production_read_before_freeze':False,
        'new_composition_actual_read_before_freeze':False,
        'concurrency_disclosure':'An independent implementation worker reported writing its candidate while this oracle was being finalized. This oracle reviewer has not inspected that source or any actual output; expectations were not derived from it. Freeze is pre-review/pre-SDK, not a claim that no candidate existed anywhere.',
        'source_models_only_expected':True,'assembly_owners':production,'dependencies':list(paths.values())}
(HERE/'SOURCE_IDENTITY.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({'dependencies':len(paths),'static':result['static_machine_byte_check'],'elf_sha256':elfhash},indent=2))
