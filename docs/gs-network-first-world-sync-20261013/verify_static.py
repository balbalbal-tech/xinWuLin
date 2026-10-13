#!/usr/bin/env python3
"""Verify static evidence only. Never execute or load the GS ELF."""
import argparse,hashlib,json,pathlib,struct
P=argparse.ArgumentParser();P.add_argument('elf',type=pathlib.Path);A=P.parse_args()
R=pathlib.Path(__file__).parent;M=json.loads((R/'EVIDENCE.json').read_text());B=A.elf.read_bytes()
assert hashlib.sha256(B).hexdigest()==M['elf_sha256'],'ELF identity mismatch'
assert B[:6]==b'\x7fELF\x02\x01','not ELF64 little-endian'
p=struct.unpack_from('<Q',B,32)[0];z,n=struct.unpack_from('<HH',B,54)
S=[struct.unpack_from('<IIQQQQQQ',B,p+i*z)for i in range(n)]
def va(a,n):
 for t,f,o,v,_,fs,ms,al in S:
  if t==1 and v<=a and a+n<=v+fs:return B[o+a-v:o+a-v+n]
 raise AssertionError(('unmapped VA',hex(a),n))
for F in M['functions']:
 s,e=int(F['start'],16),int(F['end'],16)
 assert hashlib.sha256(va(s,e-s)).hexdigest()==F['sha256'],F['start']
for k,W in M['byte_witnesses'].items():
 d=bytes.fromhex(W['hex']);assert va(int(W['va'],16),len(d))==d,k
T=M['tables'];a=int(T['notify_subtype0']['base'],16)
assert a+struct.unpack('<i',va(a,4))[0]==int(T['notify_subtype0']['target'],16)
assert list(struct.unpack('<18I',va(int(T['sync_types']['va'],16),72)))==T['sync_types']['values']
for key in ['knpc_vtable','kplayer_vtable']:
 assert list(struct.unpack('<6Q',va(int(T[key]['va'],16),48)))==[int(x,16)for x in T[key]['values']]
# Recalculate each named direct-call/cross-jump address independently of SQLite.
ncalls=0
for entry in M['call_index']:
 for c in entry['direct_index']:
  s=int(c['site'],16);b=va(s,5)
  assert b[0] in (0xe8,0xe9),(c,'unexpected direct opcode')
  assert s+5+struct.unpack('<i',b[1:])[0]==int(c['target'],16),c
  ncalls+=1
# Packet bounds described here, not an emulator nor network conformance test.
assert 9+18*4==81
assert 10+4*3+1==23
print(f"PASS: ELF SHA256, {len(M['functions'])} function SHA256s, {len(M['byte_witnesses'])} byte witnesses, 4 tables, {ncalls} direct edges, 2 packet-size identities. Static only.")
