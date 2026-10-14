#!/usr/bin/env python3
"""Static-only objdump/readelf orchestration. Never loads or executes the GS ELF."""
import hashlib,json,pathlib,re,subprocess,zipfile
root=pathlib.Path(__file__).resolve().parent
elf=pathlib.Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf')
expected='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
assert hashlib.sha256(elf.read_bytes()).hexdigest()==expected
ranges={
 'task_construct_reset':(0x7e6104,0x7e61e2),
 'task_get':(0x7e61e2,0x7e6212),
 'task_configured_access_write':(0x7e6c44,0x7e6c96),
 'config_singleton_ctor_dtor':(0x7e6cd4,0x7e6da4),
 'config_load':(0x7e6da4,0x7e7044),
 'config_reset_ff':(0x7e70b4,0x7e70d8),
 'config_access_getters':(0x7ed03c,0x7ed086),
 'player_ctor_entry':(0x4d9010,0x4d903d),
 'player_task_construct_call':(0x4d9217,0x4d923b),
 'player_task_owner_bind':(0x4d950a,0x4d9519),
 'config_load_callsite':(0x4b0d3b,0x4b0d48),
 'config_clear_callsite':(0x4b122e,0x4b123b),
 'persisted_task_input_boundary':(0x522654,0x522a02),
 'persisted_task_caller_fragment':(0x51f0e0,0x51f105),
 'table_smartptr':(0x4baace,0x4bab58),
 'table_smartptr_release':(0x4bba54,0x4bba96),
 'table_open_factory':(0xf5a0d4,0xf5a22f),
 'table_factory_select':(0xf5a37e,0xf5a394),
 'table_height':(0xf5a89a,0xf5a8ac),
 'table_named_integer':(0xf5ae5c,0xf5af1a),
 'table_cell_string':(0xf5b6f0,0xf5b7f4),
 'table_find_column':(0xf5b918,0xf5b9ac),
}
checks=[]
for name,(start,end) in ranges.items():
    out=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True)
    (root/'source'/f'{name}.asm').write_text(out)
    seen={}
    for line in out.splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}(?:\s+|$))+)',line)
        if m:
            addr=int(m[1],16)
            for i,b in enumerate(bytes.fromhex(m[2])):seen[addr+i]=b
    assert set(seen)==set(range(start,end)),(name,len(seen),end-start)
    checks.append({'file':f'source/{name}.asm','start':hex(start),'endExclusive':hex(end),'verifiedContiguousBytes':len(seen),'decodedBytesSha256':hashlib.sha256(bytes(seen[a] for a in range(start,end))).hexdigest()})
for name,start,end in [('config_strings',0x1401e18,0x1401e73),('tab_vtable',0x1c269a0,0x1c26a08)]:
    out=subprocess.check_output(['objdump','-s',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True)
    (root/'source'/f'{name}.txt').write_text(out)
(root/'ASM_RANGES.json').write_text(json.dumps(checks,indent=2)+'\n')
print(json.dumps({'elfSha256':expected,'ranges':len(checks),'bytes':sum(x['verifiedContiguousBytes'] for x in checks)}))
