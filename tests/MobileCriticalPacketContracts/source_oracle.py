#!/usr/bin/env python3
"""Pinned mobile source-order oracle. It does NOT implement or enable opcode 48."""
import argparse, json, struct
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('fixtures',type=Path);a=p.parse_args()
cases={x['name']:x for x in json.loads(a.fixtures.read_text())['cases']}
v=(1.,2.,3.);d=(0.,0.,1.);t=(8.,9.,10.);points=(*t,14.,15.,16.)
prefix=struct.pack('<I6f',7,*v,*d);guid=struct.pack('<Q',0x1234000b01020304)
start=prefix+struct.pack('<4fII6f',*t,.5,3,2,*points)
expected={
 'path-start-c2s':(47,start,76,True),'path-start-s2c':(47,guid+start,84,False),
 'path-sync-c2s':(48,prefix+struct.pack('<I',4),32,False),
 'path-sync-s2c':(48,guid+prefix+struct.pack('<I',4),40,False),
 'path-stop-c2s':(49,prefix+b'\0',29,True),'path-stop-s2c':(49,guid+prefix,36,True),
 'speed-sync':(56,struct.pack('<IIf',7,99,2.5),12,True),'speed-ack':(57,struct.pack('<II',7,99),8,True)}
for name,(op,data,length,supported) in expected.items():
 f=cases[name];assert f['opcode']==op and f['payloadBytes']==length and len(data)==length,name
 assert bytes.fromhex(f['payloadHex'])==data,name
 assert bytes.fromhex(f['frameHex'])==struct.pack('<HH',length+4,op)+data,name
print(json.dumps({'status':'PASS','source_oracles':len(expected),'implemented_codec_directions':sum(x[3] for x in expected.values()),'unsupported_oracle_only':[n for n,x in expected.items() if not x[3]],'scope':'independent Python bytes vs pinned source-order synthetic fixtures, not production runtime'}))
