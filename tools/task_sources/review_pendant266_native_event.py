#!/usr/bin/env python3
"""Read pinned ELF bytes only; never load or execute original code."""
import argparse, hashlib, json, struct
from pathlib import Path
PINS = Path(__file__).with_name('pendant266-native-event-pins.json')
def require(ok, why):
    if not ok: raise ValueError(why)
def verify_window(w, p):
    require(hashlib.sha256(w).hexdigest() == p['windowSha256'], 'function bytes')
    require(w.hex() == p['windowHex'], 'complete FDE window')
    def at(pc, h): require(w[pc-p['start']:pc-p['start']+len(bytes.fromhex(h))].hex()==h, hex(pc))
    at(0xe09b59,'c745ec00000000')
    at(0xe09bc2,'e8ad3bf6ff')
    at(0xe09bc7,'8b45ec')
    at(0xe09bd2,'c3')
    require(0xe09bc7+struct.unpack('<i',w[0xe09bc3-p['start']:0xe09bc7-p['start']])[0]==0xd6d774,'event call target')
    return 6
def main():
    a=argparse.ArgumentParser();a.add_argument('--elf',type=Path,required=True);args=a.parse_args()
    p=json.loads(PINS.read_text());b=args.elf.read_bytes()
    require(hashlib.sha256(b).hexdigest()==p['elfSha256'],'ELF identity')
    phoff=struct.unpack_from('<Q',b,32)[0];size,count=struct.unpack_from('<HH',b,54)
    segments=[struct.unpack_from('<IIQQQQQQ',b,phoff+i*size) for i in range(count)]
    def read(va,n):
        ps=[s for s in segments if s[0]==1 and s[3]<=va and va+n<=s[3]+s[5]]
        require(len(ps)==1,'unique file-backed address');s=ps[0];off=s[2]+va-s[3];return b[off:off+n]
    w=read(p['start'],p['endExclusive']-p['start']);checks=verify_window(w,p)
    for name in ('event','format'):
        require(read(p[name+'Address'],len(bytes.fromhex(p[name+'Hex']))).hex()==p[name+'Hex'],name+' literal');checks+=1
    require(read(p['eventAddress'],15)==b'event_npc_talk\0','exact event');checks+=1
    for index in (0,0x17,0x80,0x85,len(w)-1):
        damaged=bytearray(w);damaged[index]^=1
        try: verify_window(damaged,p)
        except ValueError: checks+=1
        else: raise AssertionError('changed native function accepted')
    require(not p['globalTaskHookProved'] and not p['rewardAuthorized'],'fail-closed scope');checks+=1
    print(json.dumps(dict(status='PASS',checks=checks,originalExecuted=False,globalTaskHookProved=False,rewardAuthorized=False),sort_keys=True))
if __name__=='__main__': main()
