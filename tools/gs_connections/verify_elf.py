#!/usr/bin/env python3
"""Read-only GS connection evidence verifier; --write regenerates local artifacts. Never executes GS."""
import argparse, hashlib, importlib.util, json, os, struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
LABELS=['PlayerBegin','PlayerInputPassword','PlayerSyncEnd','PlayerPlaying','PlayerExchangingServer']
FUNCTIONS=[(0x485fd8,0x4862f2,'outer initialization; external services omitted'),(0x49b4ea,0x49b640,'base pool initialization'),(0x49b640,0x49b6f6,'base pool cleanup'),(0x49c282,0x49c552,'OnConnected diagnostic-supported'),(0x49c00e,0x49c282,'native disconnect including unimplemented role side effects'),(0x49bb9c,0x49bbca,'raw state load'),(0x49bbf8,0x49bc2c,'raw player index store'),(0x49bc2c,0x49bc60,'raw state store'),(0x45b788,0x45b7b6,'raw player index load'),(0x4862f2,0x4862fc,'no-op boundary'),(0x4862fc,0x48637e,'outer cleanup'),(0xf60fc2,0xf6108e,'index permutation initialization'),(0xf6108e,0xf611be,'index swap removal'),(0xf61386,0xf613ea,'index allocation'),(0x49beb6,0x49c00e,'raw field reset'),(0x6487b8,0x6488d0,'preexisting player identity comparison; not implemented')]
CHECKS={
0x4862f2:'554889e548897df8c9c3',
0x49b502:'837dc400',0x49b521:'8d5001',0x49b58b:'4981c788000000',0x49b629:'895008',
0x49c321:'8d50ff',0x49c34b:'c7406000000000',0x49c373:'c7405c00000000',
0x49c3f5:'83c05a894348',0x49c41c:'c7404c05000000',0x49c4e8:'488902',
0x49bbc5:'8b4060',0x49bc26:'89425c',0x49bc5a:'894260',0x45b7b1:'8b405c',
0x49c25e:'48c70000000000',0x49bedf:'c7406000000000',0x49bf04:'c7405c00000000',
0xf6104c:'8902',0xf61066:'894204',0xf613c2:'8b00',0xf613db:'89500c',
0xf61120:'8902',0xf6113c:'8902',0xf6115a:'894204',0xf61186:'894204',0xf61197:'89500c',
0x648812:'8b80fc020000',0x648818:'83f8ff',0x648880:'8990fc020000',0x64888d:'899004030000',
}
CALLS={0x485ff6:0x49b4ea,0x49b519:0x49b640,0x49b531:0xf60fc2,0x49c2bf:0xf61386,
0x49c04d:0xf6108e,0x49c271:0x49beb6,0x486326:0x49b640,0x49b6dd:0xf60f78,
0x48631a:0x4ab472,0x49c10b:0x67c778,0x49c1ec:0x67521e,0x49c0da:0x49c78c,
0x64884d:0x44c098,0x648870:0x44c098,0x47f855:0x67d6b6,0x47f9eb:0x673f24,0x488245:0x67b924,0x67b967:0x6487b8}

def load_parser(path):
    spec=importlib.util.spec_from_file_location('gs_static_network_parser',path)
    module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);return module

def build(elf_path, parser_path):
    parser=load_parser(parser_path);elf=parser.Elf(elf_path)
    require=parser.require
    for va,code in CHECKS.items():require(elf.read(va,len(bytes.fromhex(code)))==bytes.fromhex(code),f'instruction mismatch {va:x}')
    for va,target in CALLS.items():
        code=elf.read(va,5);require(code[0]==0xe8 and va+5+struct.unpack('<i',code[1:])[0]==target,f'call mismatch {va:x}')
    strings=[]
    for i,va in enumerate(struct.unpack('<5Q',elf.read(0x1e8f140,40))):
        name=elf.read(va,64).split(b'\0')[0].decode('ascii');require(name==LABELS[i],'diagnostic state label mismatch');strings.append(dict(rawState=i,address=va,label=name))
    require(elf.read(0x135cdb8,12)==b'OnConnected\0','OnConnected diagnostic')
    funcs=[]
    for start,end,meaning in FUNCTIONS:
        funcs.append(dict(address=start,endExclusive=end,description=meaning,exactDynamicSymbols=[s['symbol'] for s in elf.symbols if s['address']==start],sha256=hashlib.sha256(elf.read(start,end-start)).hexdigest()))
    report=dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=PIN,
      functions=funcs,diagnosticStateLabels=dict(table=0x1e8f140,entries=strings,notAnEnumSymbol=True),
      verifiedInstructionBytes=[dict(address=va,bytes=b) for va,b in CHECKS.items()],verifiedDirectCalls=[dict(address=va,target=t) for va,t in CALLS.items()],
      record=dict(stride=136,connectionPointerOffset=0,stateOffset=96,playerIndexOffset=92,rawClockPlus90Offset=72,rawFiveOffset=76,fieldNamesRecovered=False),
      transportVirtualCalls=[dict(address=0x49c312,vtableSlotOffset=80,argument=999999,name='unresolved',implemented=False),dict(address=0x49c50f,vtableSlotOffset=80,argument='rawLinkId',name='unresolved',implemented=False),dict(address=0x486424,vtableSlotOffset=16,name='unresolved',implemented=False)],
      permutationTrace={'capacity':4,'operations':['allocate','allocate','allocate','allocate','release rawId1','release rawId0','allocate','allocate'],'allocatedRawIds':[0,1,2,3,0,1],'usedAfterFirstRelease':[0,3,2],'usedAfterSecondRelease':[2,3],'finalUsedOrder':[2,3,0,1]},
      unresolved=['Exact pool/record/function symbols','Transport virtual method names and ownership','Clock units','Authentication/ticket schema and gateway trust','Native per-state role/exchange cleanup','Complete login transitions and Unity compatibility'])
    code='// Generated from fixed GS ELF diagnostic strings; these are not recovered enum symbols.\nnamespace Jianxia2.Server.GS;\npublic static class Recovered_LinkEvidence\n{\n'
    code+=f'    public const string ElfSha256 = "{PIN}";\n    public const int NativeRecordStride = 0x88;\n'
    code+='    private static readonly string[] Labels = ['+', '.join('"'+s+'"' for s in LABELS)+'];\n    public static ReadOnlySpan<string> DiagnosticStateLabels => Labels;\n}\n'
    return code,json.dumps(report,ensure_ascii=False,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
    p.add_argument('--write',action='store_true');args=p.parse_args()
    if args.elf is None:p.error('--elf or GS_ELF required')
    code,report=build(args.elf,args.network_verifier)
    for path,content in [(ROOT/'server/GS/Connections/Recovered_LinkEvidence.g.cs',code),(ROOT/'docs/gs-foundation/connections/evidence/connection-evidence.json',report)]:
        if args.write:path.write_text(content)
        elif path.read_text()!=content:raise ValueError('generated artifact mismatch: '+path.name)
    print(f'PASS pinned ELF: {len(FUNCTIONS)} bounded function ranges, {len(CHECKS)} instruction sites, {len(CALLS)} direct calls, 5 original diagnostic labels; no-op and cleanup distinguished')
if __name__=='__main__':main()
