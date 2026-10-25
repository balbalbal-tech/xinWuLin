#!/usr/bin/env python3
"""Verify the empty-script default-table diagnostic; never executes original code."""
from __future__ import annotations
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import sys
import zlib

MASTER_PATH='config/skill-configuration/all-source-skills.v1.json.gz'
MASTER_SHA='183e1b0898c5dede5c8c95dd33395997a96c802f117a03a6f3c35614e458f484'
MASTER_CANONICAL_SHA='112ae1da85dcfb422087ec03a82bc98cada612e167945f5c2db268f56a34c132'
INDEX_PATH='config/skills/source-script-index-v1.json'
INDEX_SHA='0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c'
NATIVE_PATH='docs/skill-configuration/empty-script-defaults-v1/native-evidence.json'
NATIVE_SHA='2b03f719a9a48a7edc0fefccacda06458a69b80c4a64fdc9b326acb86806baf5'
PROJECTION_PATH='config/skill-configuration/empty-script-table-defaults.v1.json'
PROJECTION_SHA='77dd15ec68cf0fe207dc10b9156f1bfa4073552cca4db60f23485c83593145ca'
SOURCE_COMMIT='5988037fa7f800370581c30c23d3b12a37655a9c'
AUTHORITY='empty-level-script-default-table-assignment-diagnostic-not-runtime-admission'
EXPECTED_IDS=(18,19,20,171,263,309,349,466,467,468,469,470,471,472,473,474,475,476,478,479,480,481,482,669,773,831,837,839,842,852,853,870,871,890,1390,1652,1662,2006,2160,2161,30177)
UNKNOWN_IDS=(18,19,20,669,2006)

class IntegrityError(ValueError):pass
def check(value,reason):
    if not value:raise IntegrityError(reason)
def sha(data):return hashlib.sha256(data).hexdigest()
def unique(pairs):
    out={}
    for k,v in pairs:
        check(k not in out,'duplicate_json_key');out[k]=v
    return out
def parse(raw):
    return json.loads(raw,object_pairs_hook=unique,parse_constant=lambda _:(_ for _ in ()).throw(IntegrityError('nonfinite_json')))
def pinned(root,path,expected,cap):
    full=root/path
    check(not full.is_symlink() and full.is_file(),'missing_or_nonregular_input:'+path)
    with full.open('rb') as f:raw=f.read(cap+1)
    check(len(raw)<=cap and sha(raw)==expected,'input_pin_or_budget:'+path)
    return raw

def scalar_value(raw,default=0):
    """Only the canonical Int32 subset present in this pinned projection, not all atoi."""
    check(type(raw) is str,'value_type')
    if raw=='':return default,'native-blank-cell-default'
    check(re.fullmatch(r'-?(0|[1-9][0-9]{0,9})',raw) is not None and raw!='-0','noncanonical_value')
    n=int(raw);check(-2147483648<=n<=2147483647,'value_out_of_int32')
    return n,'source-cell-value'

def assignments(slots,schema):
    check(type(slots) is list and len(slots)<=20,'slot_count')
    observed=[];final={};last_slot=0
    for slot in slots:
        number=slot['slot'];check(type(number) is int and last_slot<number<=20,'slot_order');last_slot=number
        name=slot['rawAttribute'];raw=slot['rawValue']
        check(type(name) is str and type(raw) is str,'slot_string_type')
        # Pinned source names fit the native 32-byte buffer. Do not broaden to
        # truncated names, locale-dependent atoi input, or unseen source rows.
        check(name.isascii() and len(name)<32,'attribute_outside_bounded_projection')
        result=dict(slot=number,rawAttribute=name,rawValue=raw)
        if name=='':result['status']='empty-name-skipped'
        elif name not in schema:result['status']='unrecognized-exact-name-no-scalar-write'
        else:
            value,origin=scalar_value(raw)
            native=schema[name]
            result.update(status='native-scalar-cell-assignment',value=value,valueOrigin=origin,category=native['category'],categoryTableIndex=native['categoryTableIndex'],nativeFieldIndex=native['nativeFieldIndex'])
            final[native['nativeFieldIndex']]=dict(attribute=name,value=value,winningSourceSlot=number,category=native['category'],categoryTableIndex=native['categoryTableIndex'],nativeFieldIndex=native['nativeFieldIndex'])
        observed.append(result)
    return observed,[final[k] for k in sorted(final)]

def project(master,index,native):
    check(master['source']['commit']==index['source']['commit']==SOURCE_COMMIT,'source_commit')
    check(master['runtimeAdmissionChanged'] is False,'master_admission')
    columns=master['columns'];check(len(columns)==61 and columns[2]=='MaxLevel' and columns[46]=='LvlSetScript','master_columns')
    check(columns[48:56]==[s for n in range(1,5) for s in ('DefaultAttrib'+str(n),'DefaultValue'+str(n))],'default_columns')
    check(not any('DefaultAttrib'+str(n) in columns or 'DefaultValue'+str(n) in columns for n in range(5,21)),'unexpected_additional_default_columns')
    check('MaxExpandLevel' not in columns,'unexpected_expand_level_column')
    schema={x['attribute']:x for x in native['scalarAttributeSchema']};check(len(schema)==87,'native_schema')
    refs={r['sourceSkillId']:r for r in index['references']}
    selected=[r for r in master['skills'] if r['costs']['levelScript']=='']
    check(tuple(r['sourceSkillId'] for r in selected)==EXPECTED_IDS,'empty_script_cohort_identity')
    rows=[]
    for row in selected:
        sid=row['sourceSkillId'];fields={x['columnIndex']:x['raw'] for x in row['fields']}
        check(len(row['fields'])==len(fields)==61 and fields[46]=='' and refs[sid]['status']=='no-level-script' and refs[sid]['sourcePath']=='','empty_script_identity')
        maximum=row['maxLevel'];check(maximum is None and fields[2]=='' or type(maximum) is int and str(maximum)==fields[2],'raw_maximum_identity')
        native_max,origin=scalar_value(fields[2],20)
        slots=[dict(slot=n,rawAttribute=fields[48+(n-1)*2],rawValue=fields[49+(n-1)*2]) for n in range(1,5)]
        observed,final=assignments(slots,schema)
        rows.append(dict(sourceSkillId=sid,sourceLine=row['sourceLine'],rawRowSha256=row['rawRowSha256'],sourceTypeRaw=fields[7],originalRawLevelScript='',originalRawMaxLevel=fields[2],originalMaxLevel=maximum,nativeManagerMaximumReadDiagnostic=dict(maxLevel=native_max,maxExpandLevel=native_max,maxLevelOrigin=origin,maxExpandLevelOrigin='absent-column-defaults-to-native-MaxLevel-read',changesSourceMaximum=False,authorizesLevelEnumeration=False),sourceDefaultSlots=observed,finalDefaultTableCells=final,emptyScriptControlFlow=dict(defaultAssignmentsPrecedeScriptCheck=True,luaLookupSkipped=True,scriptTailAdjustmentsSkipped=True),levels=[],levelMaterialization='not-performed',completeSkillConfiguration=False,grantsRuntimeAdmission=False))
    unknown=[r['sourceSkillId'] for r in rows if r['originalMaxLevel'] is None];check(tuple(unknown)==UNKNOWN_IDS,'unknown_maximum_cohort')
    check(sum(bool(r['finalDefaultTableCells']) for r in rows)==6 and sum(len(r['finalDefaultTableCells']) for r in rows)==11,'default_assignment_coverage')
    return dict(schemaVersion=1,authority=AUTHORITY,sourceRepository='balbalbal-tech/gs',sourceCommit=SOURCE_COMMIT,masterSourceSha256=master['source']['sha256'],masterCoverageSha256=MASTER_SHA,sourceIndexSha256=INDEX_SHA,nativeEvidenceSha256=NATIVE_SHA,projectionScope='only DefaultAttrib/DefaultValue scalar assignments; excludes table scalar seeds, magic records, cast/learn readiness and complete native state',coverage=dict(masterRows=41,knownSourceMaximumRows=36,unknownSourceMaximumRows=5,knownSourceMaximumRowLevels=356,rowsWithDefaultAssignments=6,rowsWithoutDefaultAssignments=35,defaultAssignments=11,enumeratedLevels=0),nativeDefaultSlotCount=20,sourcePresentDefaultSlots=[1,2,3,4],sourceAbsentDefaultSlots=list(range(5,21)),rows=rows,runtimeAdmissionChanged=False,literalArtifactsChanged=False,combinedQueryDefaultsChanged=False)

def load(root,derived_elf=None):
    root=Path(root)
    stored=pinned(root,MASTER_PATH,MASTER_SHA,512*1024)
    obj=zlib.decompressobj(31);raw=obj.decompress(stored,12*1024*1024+1)
    check(len(raw)==10482609 and obj.eof and not obj.unconsumed_tail and not obj.unused_data and sha(raw)==MASTER_CANONICAL_SHA,'master_canonical_pin')
    master=parse(raw);index=parse(pinned(root,INDEX_PATH,INDEX_SHA,1024*1024))
    native=parse(pinned(root,NATIVE_PATH,NATIVE_SHA,128*1024))
    pinned(root,native['disassembly']['path'],native['disassembly']['sha256'],1024*1024)
    document=parse(pinned(root,PROJECTION_PATH,PROJECTION_SHA,256*1024))
    expected=project(master,index,native);check(document==expected,'projection_content')
    code_verified=False
    if derived_elf is not None:
        path=Path(derived_elf)
        check(path.is_file() and not path.is_symlink(),'derived_elf_nonregular')
        with path.open('rb') as f:data=f.read(26589961)
        check(len(data)==native['derived']['bytes'] and sha(data)==native['derived']['sha256'],'derived_elf_identity')
        for item in native['codeRanges']:
            a=int(item['start'],16)-0x400000;b=int(item['endExclusive'],16)-0x400000
            check(b-a==item['bytes'] and sha(data[a:b])==item['sha256'],'native_code_range')
        for item in native['scalarAttributeSchema']:
            a=int(item['stringAddress'],16)-0x400000;raw=data[a:a+item['stringSlotBytes']]
            check(sha(raw)==item['stringSlotSha256'] and raw.split(b'\0')[0].decode('ascii')==item['attribute'],'native_schema_string')
        for item in native['strings']:
            a=int(item['address'],16)-0x400000;raw=data[a:a+item['bytes']]
            check(sha(raw)==item['sha256'] and raw[:-1].decode('ascii')==item['value'],'native_field_string')
        for item in native['virtualPointers']:
            check(struct.unpack_from('<Q',data,int(item['pointerAddress'],16)-0x600000)[0]==int(item['functionAddress'],16),'native_virtual_pointer')
        code_verified=True
    return dict(status='EMPTY_SCRIPT_DEFAULT_TABLE_DIAGNOSTIC_PASS',coverage=expected['coverage'],projectionSha256=PROJECTION_SHA,nativeCodeBytesReverified=code_verified,originalOrLuaExecuted=False,gameplayExecuted=False,runtimeAdmissionChanged=False)

def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('root',type=Path);parser.add_argument('--derived-elf',type=Path);args=parser.parse_args()
    try:print(json.dumps(load(args.root,args.derived_elf),separators=(',',':')));return 0
    except (IntegrityError,OSError,KeyError,TypeError,ValueError) as e:
        print(json.dumps(dict(status='configuration-integrity-rejected',reason=str(e))),file=sys.stderr);return 2
if __name__=='__main__':raise SystemExit(main())
