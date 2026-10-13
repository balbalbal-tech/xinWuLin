#!/usr/bin/env python3
"""Independent original reset raw-memory boundary from frozen source write sets."""
import json,struct
from pathlib import Path
SPEC=json.loads((Path(__file__).resolve().parent/'RESET_SPEC.json').read_text())
def reset(memory_hex,operation,owner=0):
    m=bytearray.fromhex(memory_hex);assert len(m)==448
    if operation=='original_partial_reset_boundary':
        stores=SPEC['partial_stores']
    else:
        assert operation=='original_full_reset_boundary'
        stores=SPEC['full_stores']
        o=SPEC['full_owner_store'];struct.pack_into('<Q',m,int(o['offset'],16),owner)
    for s in stores:
        off=int(s['offset'],16);m[off:off+s['width']]=s['value'].to_bytes(s['width'],'little')
    if operation=='original_full_reset_boundary':
        m[0x158:0x160]=m[0x150:0x158]
        for z in SPEC['full_bulk_zero']:
            off=int(z['offset'],16);m[off:off+z['size']]=bytes(z['size'])
    return m.hex()
