#!/usr/bin/env python3
"""Static ELF64 extractor/verifier. Reads GS bytes; never loads or executes them."""
from __future__ import annotations
import argparse, hashlib, json, os, re, struct, subprocess
from pathlib import Path

PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ROOT = Path(__file__).resolve().parents[2]

def require(ok, message):
    if not ok: raise ValueError(message)

class Elf:
    def __init__(self, path):
        self.data = path.read_bytes()
        require(hashlib.sha256(self.data).hexdigest() == PIN, 'unrecognized ELF SHA-256')
        require(self.data[:6] == b'\x7fELF\x02\x01', 'requires little-endian ELF64')
        require(struct.unpack_from('<H', self.data, 18)[0] == 62, 'requires x86-64')
        phoff, shoff = struct.unpack_from('<QQ', self.data, 32)
        phsize, phcount, shsize, shcount = struct.unpack_from('<HHHH', self.data, 54)
        self.segments = [struct.unpack_from('<IIQQQQQQ', self.data, phoff+i*phsize) for i in range(phcount)]
        self.sections = [struct.unpack_from('<IIQQQQIIQQ', self.data, shoff+i*shsize) for i in range(shcount)]
        self.symbol_tables = {}
        for i,s in enumerate(self.sections):
            if s[1] not in (2,11): continue
            strings=self.sections[s[6]]; names=self.data[strings[4]:strings[4]+strings[5]]
            entries=[]
            for off in range(s[4],s[4]+s[5],s[9]):
                name,info,other,ndx,value,size=struct.unpack_from('<IBBHQQ',self.data,off)
                raw=names[name:names.find(b'\0',name)].decode()
                entries.append(dict(symbol=raw,address=value,size=size,symbolType=info&15))
            self.symbol_tables[i]=entries
        self.symbols = [x for rows in self.symbol_tables.values() for x in rows]
        self.relocations={}
        for s in self.sections:
            if s[1] != 4: continue
            symbols=self.symbol_tables[s[6]]
            for off in range(s[4],s[4]+s[5],s[9]):
                va,info,addend=struct.unpack_from('<QQq',self.data,off)
                self.relocations[va]=dict(type=info&0xffffffff,addend=addend,**symbols[info>>32])
    def read(self,va,length):
        candidates=[p for p in self.segments if p[0]==1 and p[3]<=va and va+length<=p[3]+p[5]]
        require(len(candidates)==1,f'VA not uniquely file-backed: {va:x}/{length}')
        p=candidates[0];off=p[2]+va-p[3]
        return self.data[off:off+length]
    def named(self,name):
        found=[s for s in self.symbols if s['symbol']==name]
        require(len(found)==1,f'symbol not unique: {name}')
        return found[0]

def demangle(symbols):
    result=subprocess.run(['c++filt'],input='\n'.join(symbols)+'\n',text=True,capture_output=True,check=True)
    return result.stdout.splitlines()

def build(elf_path,evidence_dir):
    elf=Elf(elf_path)
    size_symbol=elf.named('g_nProtocolSize'); process=elf.named('g_ProtocolProcess')
    require((size_symbol['address'],size_symbol['size'])==(0x1e98620,340),'size table symbol changed')
    require((process['address'],process['size'])==(0x2669340,0x740),'process global changed')
    sizes=list(struct.unpack('<85i',elf.read(size_symbol['address'],340)))
    require(all(n==-1 or 1<=n<=65535 for n in sizes[1:]),'unexpected size table domain')
    relocation=elf.relocations[0x1e8df10]
    require(relocation['symbol']=='g_nProtocolSize' and relocation['type']==6 and relocation['addend']==0,'size GOT mismatch')
    # Verify the operand-width/range instructions, not just prose from prior reports.
    checks={0x67b84c:'0fb600',0x67b852:'807def73',0x67b858:'807def1f',
            0x67b87d:'8d50e1',0x67b88d:'83f8ff',0x67b89a:'0fb70083c001668945ec',
            0x67b8ba:'668945ec0fb745ec3b45cc',0x67b917:'b801000000',
            0x663134:'ba40070000be00000000',0x486a90:'488b04c598b03501'}
    for va,hexbytes in checks.items(): require(elf.read(va,len(bytes.fromhex(hexbytes)))==bytes.fromhex(hexbytes),f'instruction mismatch {va:x}')
    for va in (0x67b880,0x67b8ad):
        instruction=elf.read(va,7)
        require(instruction[:3]==bytes.fromhex('488b05') and va+7+struct.unpack('<i',instruction[3:])[0]==0x1e8df10,'size table RIP target')
    # Each complete constructor block loads this, reads a relocated member pointer,
    # writes it at opcode*16 and writes a zero adjustment at opcode*16+8.
    start,end=0x663146,0x663a6d
    code=elf.read(start,end-start)
    pattern=re.compile(rb'\x48\x8b\x45\xf8\x48\x8b\x15(.{4})\x48\x89\x90(.{4})\x48\x8b\x45\xf8\x48\xc7\x80(.{4})(.{4})',re.S)
    handlers=[]
    matches=list(pattern.finditer(code))
    require(len(matches)==71,'expected 71 complete constructor blocks')
    require([m.start() for m in matches]==list(range(0,71*33,33)), 'constructor blocks not contiguous')
    for m in matches:
        instruction=start+m.start()+4
        got=instruction+7+struct.unpack('<i',m[1])[0]
        offset,adjustment_offset,adjustment=struct.unpack('<i',m[2])[0],struct.unpack('<i',m[3])[0],struct.unpack('<i',m[4])[0]
        require(offset%16==0 and adjustment_offset==offset+8 and adjustment==0,'invalid member layout')
        r=elf.relocations[got]; require(r['type']==6 and r['addend']==0,'constructor relocation')
        require(r['symbol'].startswith('_ZN16KProtocolProcess'),'handler class symbol')
        handlers.append(dict(opcode=offset//16,address=r['address'],symbol=r['symbol'],constructorStore=instruction+7,got=got,adjustment=adjustment))
    handlers.sort(key=lambda h:h['opcode'])
    require(len({h['opcode'] for h in handlers})==71,'duplicate opcode')
    for h,name in zip(handlers,demangle([h['symbol'] for h in handlers])): h['name']=name
    prior_frames=json.loads((evidence_dir/'network-opcodes-framing.json').read_text())
    prior_handlers=json.loads((evidence_dir/'network-dispatch-table.json').read_text())
    require(len(prior_frames)==84 and len(prior_handlers)==71,'prior evidence count')
    require([r['opcode'] for r in prior_frames]==list(range(0x20,0x74)),'prior opcode ordering')
    by_opcode={h['opcode']:h for h in handlers}
    for row in prior_frames:
        require(row['framing_size']==sizes[row['opcode']-0x1f],'ELF/table evidence length disagreement')
        require(('name' in row)==(row['opcode'] in by_opcode),'ELF/table evidence handler disagreement')
    for row in prior_handlers:
        h=by_opcode[row['opcode']]
        require(h['name']==row['name'] and h['address']==row['address'] and h['got']==int(row['got'],16) and h['constructorStore']==int(row['constructor_store'],16),'ELF/handler evidence disagreement')
    session=json.loads((evidence_dir/'network-session-state-table.json').read_text())
    table=int(session['table'],16)
    branches=list(struct.unpack('<5Q',elf.read(table,40)))
    require(branches==[int(r['target'],16) for r in session['entries']],'session branch table mismatch')
    report=dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=PIN,
      table=dict(symbol='g_nProtocolSize',address=size_symbol['address'],sentinelIndex=0,values=sizes),
      process=dict(symbol='g_ProtocolProcess',address=process['address'],nativeSize=process['size']),
      functions=[dict(address=va,originalSymbols=[s['symbol'] for s in elf.symbols if s['address']==va],sha256=hashlib.sha256(elf.read(va,n)).hexdigest()) for va,n in [(0x67b834,0xf0),(0x663124,0x94c),(0x663a7a,0x15a)]],
      instructionChecks=[dict(address=va,bytes=b) for va,b in checks.items()],handlers=handlers,
      sessionEvidenceOnly=dict(table=table,branchAddresses=branches,implemented=False),
      priorEvidenceSha256={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in sorted(evidence_dir.glob('network-*.json')) if p.name in ('network-opcodes-framing.json','network-dispatch-table.json','network-session-state-table.json')})
    header='// Generated by tools/gs_network/verify_elf.py from the pinned GS ELF; no client database input.\nnamespace Jianxia2.Server.GS;\n\n'
    source=header+'public static partial class Recovered_ProtocolCatalog\n{\n'
    source+='    // Original symbol g_nProtocolSize; index = opcode - 0x1f. Index 0 is the original sentinel.\n'
    source+='    public static ReadOnlySpan<int> g_nProtocolSize => [\n'
    for i in range(0,85,10):source+='        '+', '.join(map(str,sizes[i:i+10]))+',\n'
    source+='    ];\n\n    private static readonly Recovered_HandlerMetadata[] Entries = [\n'
    for h in handlers:
        source+=f'        new(0x{h["opcode"]:02x}, 0x{h["address"]:x}, "{h["symbol"]}", "{h["name"]}", 0x{h["constructorStore"]:x}, 0x{h["got"]:x}, 0),\n'
    source+='    ];\n}\n'
    return source,json.dumps(report,ensure_ascii=False,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'),help='Approved local ELF path; alternatively GS_ELF')
    p.add_argument('--evidence',type=Path,default=os.environ.get('GS_EVIDENCE',ROOT/'docs/gs-static-recovery/evidence'),help='Existing GS static evidence directory; alternatively GS_EVIDENCE')
    p.add_argument('--write',action='store_true',help='Explicitly regenerate only catalog and proof; default verifies read-only')
    args=p.parse_args()
    if args.elf is None:p.error('--elf or GS_ELF is required; the original GS is never executed')
    source,report=build(args.elf,args.evidence)
    for path,content in [(ROOT/'server/GS/Network/Recovered_ProtocolCatalog.g.cs',source),(ROOT/'docs/gs-foundation/network/evidence/elf-verification.json',report)]:
        if args.write:path.write_text(content)
        else:require(path.read_text()==content,f'generated artifact mismatch: {path.name}')
    print('PASS: pinned ELF, 85 size entries, 71 constructor/GOT/symbol bindings, 5 session branches, instruction widths and prior evidence; original GS never executed')
if __name__=='__main__': main()
