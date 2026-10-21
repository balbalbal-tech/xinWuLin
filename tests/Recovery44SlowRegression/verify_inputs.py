#!/usr/bin/env python3
from pathlib import Path
import hashlib,json,sys
if len(sys.argv)!=7:raise SystemExit('Require explicit ROOT HOST NETWORKING MAPS LUA CLIENT directory arguments')
D=Path(__file__).resolve().parent;root,host,network,maps,lua,client=map(Path,sys.argv[1:])
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def exact(p,r):
 if not p.is_file() or p.is_symlink() or p.stat().st_size!=r['bytes'] or sha(p)!=r['sha256']:raise RuntimeError('pin_mismatch:'+str(p))
for x in json.loads((D/'PORTABLE_SOURCE_PINS.json').read_text())['files']:exact(D/x['path'],x)
for x in json.loads((D/'PRODUCTION55_PINS.json').read_text())['files']:exact(root/x['path'],x)
networkPins=json.loads((D/'NETWORKING123_PINS.json').read_text())['files']
if {str(p.relative_to(network)) for p in network.rglob('*.cs')}!={x['path'] for x in networkPins}:raise RuntimeError('networking_source_set_mismatch')
for x in networkPins:exact(network/x['path'],x)
for x in json.loads((D/'VERIFIED_BINARY_PINS.json').read_text())['files']:exact((host if x['side']=='host' else client)/x['fileName'],x)
if sha(maps)!='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585':raise RuntimeError('original_maps_mismatch')
if sha(lua/'libbusiness_lua.so')!='eb841484c3723fe772e7d1be3e810dc2806174c7f3560ed95e4ff9d71448f9d2':raise RuntimeError('native_lua_bridge_mismatch')
print('PORTABLE44_SOURCE_INPUTS_EXACT_NOT_GAMEPLAY_RESULT')
