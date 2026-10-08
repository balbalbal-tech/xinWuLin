#!/usr/bin/env python3
"""Static bytes from the already-indexed1228/Type3 chain; never execute GS."""
from pathlib import Path
import hashlib,json,struct,subprocess,csv,re
ROOT=Path(__file__).resolve().parents[1]
ELF=Path('/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked')
B=ELF.read_bytes(); EXPECTED='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
assert hashlib.sha256(B).hexdigest()==EXPECTED
H=struct.unpack_from('<16sHHIQQQIHHHHHH',B);SEGMENTS=[]
for i in range(H[10]):
    t,flags,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',B,H[5]+i*H[9])
    if t==1:SEGMENTS.append((va,off,size))
def read(va,size):
    for start,off,length in SEGMENTS:
        if start<=va and va+size<=start+length:return off+va-start,B[off+va-start:off+va-start+size]
    raise ValueError(hex(va))

RANGES=[
 ('effective_level_complete',0x6b57ee,0x6b5917),('modifier_lookup_complete',0xcb5912,0xcb597f),
 ('maximum_level_complete',0x6c3fbc,0x6c40c3),('signed_minimum_complete',0x5d816b,0x5d8193),
 ('level_cap_source_column_defaults',0x6bf210,0x6bf394),('skill_type_style_weapon_field_loads',0x6a5ac0,0x6a5cde),
 ('skill_basic_level_getters',0x6b13e4,0x6b1441),('skill_level_attribute_modifier',0x6ab57e,0x6ab5f7),
 ('native_probability_complete',0x4d4a00,0x4d4a20),('native_lcg_complete',0xf628c6,0xf62903),
 ('self_dispatch_entry_and_same_actor',0x6a2804,0x6a29ec),('dispatch_before_type_branch',0x6a2d2a,0x6a2de5),
 ('type3_dispatch',0x6a2f43,0x6a2f7a),('passive_apply_wrapper',0x6a7b5c,0x6a7bee),
 ('dispatch_effect_callback_tail',0x6a312a,0x6a325f),('receiver_prefix',0x5b4484,0x5b48c2),
 ('receiver_type3_effect_and_tail',0x5b52a9,0x5b55b6),('skill_black_white_filters',0xcd336a,0xcd34fa),
 ('receiver_effect_lists_complete',0x5b5dfc,0x5b6276),('base_attack_helper_complete',0x5c372a,0x5c3a54),
 ('state_value_and_probability_evaluation',0x5b5670,0x5b5dfc),('state_receive_known4_6_path',0x5c4904,0x5c5d52),
 ('state_filter_prefix_same_actor',0x710f22,0x710fee),('state_filter_dispatch_for4_6',0x711413,0x711474),
 ('state_filter_common_tail',0x712aee,0x712dff),('state_modifier_lookup',0xcc2040,0xcc214e),
 ('state_modifier_apply',0xcc214e,0xcc21ce),('item_proc_wrapper',0x4e03b2,0x4e0455),
 ('trigger_clear_wrapper',0x4e0456,0x4e04a8),('trigger_clear_empty_branch',0x86959e,0x8696db),
 ('trigger_iterator_reset',0x8707f8,0x870810),('trigger_iterator_next',0x870848,0x8708f1),
 ('trigger_index_query',0x4a2746,0x4a27ac),('equipped_item_query',0x76997c,0x769a05),
 ('skill_combo_zero_gate',0x6c2ae6,0x6c2b2d),('skill_combo_skip_tail',0x6c320b,0x6c3228),
 ('actor_small_getters',0x4b9eca,0x4b9f1c),('player_binding_getter',0x5ffb94,0x5ffbe0),
 ('common_skill_callback_complete',0x6c124a,0x6c1886),('attenuation_loader',0x70ef04,0x70f2a7),
 ('exact_state_name_lookup',0x70f2d4,0x70f3a4),('modifier_map_iterator_operations',0x4f4fc8,0x4f5002)
]
out=ROOT/'evidence/verified-disassembly';out.mkdir(parents=True,exist_ok=True); records=[]
for name,start,end in RANGES:
    offset,data=read(start,end-start);(out/(name+'.bin')).write_bytes(data)
    asm=subprocess.check_output(['objdump','-d','-C',f'--start-address={start:#x}',f'--stop-address={end:#x}',str(ELF)],text=True)
    (out/(name+'.asm')).write_text(asm)
    records.append(dict(name=name,start=hex(start),end_exclusive=hex(end),file_offset=offset,bytes=len(data),sha256=hashlib.sha256(data).hexdigest()))

DATA=[('skill_vtable',0x1c228a0,72),('skill_field_names',0x13b4170,94),('level_cap_column_names',0x13c1df9,64),
      ('attenuation_file_path',0x13d92a8,38),('callback_function_names',0x13c1c60,128),('callback_script_path',0x13c1fd8,44)]
for name,start,size in DATA:
    offset,data=read(start,size);(out/(name+'.bin')).write_bytes(data)
    records.append(dict(name=name,start=hex(start),end_exclusive=hex(start+size),file_offset=offset,bytes=size,sha256=hashlib.sha256(data).hexdigest(),hex=data.hex()))
assert read(0x13c1fd8,44)[1] == b'\\script\\global\\skill_process_callback_s.lua\0'

# Verify newly fetched resources and reused sources against actual original Git blobs.
source=ROOT/'evidence/source';manifest=json.loads((source/'manifest.json').read_text())
for entry in manifest:
    data=(source/entry['name']).read_bytes()
    assert len(data)==entry['bytes'] and hashlib.sha256(data).hexdigest()==entry['sha256']
    assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==entry['git_blob']
text=(source/'skills.txt').read_bytes().decode('gb18030')
rows=csv.DictReader(text.splitlines(),delimiter='\t');headers=rows.fieldnames
assert all(name not in headers for name in ['MaxLevelBeforeReborn']+[f'MaxLevel_Reborn_{n}'for n in range(1,6)])
row=next(r for r in rows if r['ID']=='1228')
assert {k:row[k]for k in ['MaxLevel','Type','Style1','Style2','DamageType','WeaponLimit']}==dict(MaxLevel='8',Type='3',Style1='15',Style2='1',DamageType='',WeaponLimit='4096')

# Exact name lookup used by70f2d4. Only the seven used names and the two known
# regeneration names are captured, not a broad scan of unrelated GS behavior.
name_table={}
for index in range(642):
    address=0x13db100+index*64 if index<578 else 0x13e4180+(index-578)*64
    _,data=read(address,64); name=data.split(b'\0',1)[0].decode('ascii',errors='strict')
    if name and name not in name_table:name_table[name]=(index,address,data)
atten=list(csv.DictReader((source/'magic_attenuation.txt').read_text().splitlines(),delimiter='\t'))
mapping=[]
for name in [r['magic']for r in atten]+['state_life_per10s_anytime','state_life_percent_per10s_anytime']:
    index,address,data=name_table[name];mapping.append(dict(name=name,id=index,address=hex(address),sha256=hashlib.sha256(data).hexdigest()))
    path=out/f'state_name_{index}.bin';path.write_bytes(data)
    records.append(dict(name=f'state_name_{index}',start=hex(address),end_exclusive=hex(address+64),file_offset=read(address,64)[0],bytes=64,sha256=hashlib.sha256(data).hexdigest(),hex=data.hex()))
assert [x['id']for x in mapping[-2:]]==[4,6]
assert not {4,6}.intersection(x['id']for x in mapping[:-2])
callback=(source/'skill_process_callback_s.lua').read_bytes().decode('gb18030')
code='\n'.join(line.split('--',1)[0]for line in callback.splitlines())
assert not re.search(r'skill_id\s*=\s*1228\b',code)
assert re.search(r'skill_type\s*=\s*3\s*,\s*events\s*=\s*\{\s*"effect"\s*\}',code)
assert re.search(r'function\s+do_skill_effect\([^)]*\)\s*end\b',code)
helpers=(source/'skillfunctions.lua').read_bytes().decode('gb18030')
assert re.search(r'"probability_factor_d"\s*,\s*100',helpers) and re.search(r'"probability_factor_x"\s*,\s*100',helpers)

(ROOT/'evidence/binary-evidence.json').write_text(json.dumps(dict(elf=str(ELF),sha256=EXPECTED,original_gs_executed=False,method='PT_LOAD byte mapping and static objdump only; nearest exported symbol labels are not function identities; only described finite branches implemented',ranges=records),indent=2)+'\n')
(ROOT/'evidence/source-derived-facts.json').write_text(json.dumps(dict(skill_id=1228,source_row=row,cap_for_every_reborn_selector=8,
    cap_reason='MaxLevel8 plus explicit native loader defaults for absent reborn columns; not guessed absent0',attenuation_name_ids=mapping,
    attenuation_affects4_or6=False,type3_effect_callback='do_skill_effect, empty body',id1228_callback_registered=False,
    state_probability_default=100,source_resources_git_blob_verified=True,original_gs_executed=False),ensure_ascii=False,indent=2)+'\n')
print(json.dumps(dict(ranges=len(records),bytes=sum(r['bytes']for r in records),original_gs_executed=False,source_resources='PASS',attenuation_ids=[x['id']for x in mapping[:-2]])))
