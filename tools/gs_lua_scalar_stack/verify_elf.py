#!/usr/bin/env python3
"""Verify finite scalar-stack effects from original bytes; do not execute native/error/Lua code."""
import argparse, hashlib, json, re, struct, subprocess
from pathlib import Path
SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
SPANS=[(0xf85237,0xf8528a,'lua_settop',[0xf88dd9]),(0xf859b2,0xf85a04,'lua_pushnil',[0xf88cca]),
       (0xf85a04,0xf85a6a,'lua_pushnumber',[0xf88cca]),(0xf88cca,0xf88d78,'luaD_checkstack',[0xf89a75,0xf89a38]),
       (0xf88dd9,0xf88e6e,'luaD_adjusttop',[0xf88cca])]
def verify(path):
    data=Path(path).read_bytes();assert hashlib.sha256(data).hexdigest()==SHA
    off=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54)
    segments=[struct.unpack_from('<IIQQQQQQ',data,off+i*size)for i in range(count)]
    def take(address,n):
        for kind,flags,offset,v,physical,filesz,memsz,align in segments:
            if kind==1 and v<=address and address+n<=v+filesz:return data[offset+address-v:offset+address-v+n]
        raise AssertionError('unmapped source address')
    frames=subprocess.check_output(['readelf','--debug-dump=frames',str(path)],text=True)
    symbols=subprocess.check_output(['readelf','--wide','--dyn-syms',str(path)],text=True)
    rows=[]
    for start,end,alias,calls in SPANS:
        assert f'pc={start:016x}..{end:016x}' in frames
        dis=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),str(path)],text=True)
        actual=[int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\b',dis)];assert actual==calls,alias+' call mismatch'
        assert not any(int(line.split()[1],16)==start for line in symbols.splitlines()if re.match(r'^\s*\d+:',line)), 'unreviewed exact symbol provenance'
        raw=take(start,end-start);assert raw[-1]==0xc3
        rows.append(dict(entry=hex(start),endExclusive=hex(end),size=end-start,semanticAliasOnly=alias,exactFunctionName=None,
                         bytesHex=raw.hex(),sha256=hashlib.sha256(raw).hexdigest(),calls=[hex(x)for x in calls]))
    witnesses={0xf859c5:'c70001000000',0xf85a20:'48895008',0xf85a2b:'c70002000000',0xf859dd:'7511',0xf85a43:'7511',
               0xf85a65:'488910',0xf859ff:'488910',0xf85272:'4863d2',0xf85275:'4883c201',0xf85285:'488910',
               0xf88e0c:'29c1',0xf88e17:'7f19',0xf88e2d:'488910',0xf88e4c:'c70001000000',0xf88e5a:'488910',
               0xf88d03:'7f71',0xf88d2f:'83e801',0xf88d37:'7e13',0xf88d3d:'be05000000',0xf88d54:'488d9080020000',0xf88d5f:'48895010'}
    for address,raw in witnesses.items():assert take(address,len(bytes.fromhex(raw))).hex()==raw,hex(address)+' source semantic witness'
    assert take(0x157f3bc,15)==b'stack overflow\0'
    return dict(originalElfSha256=SHA,fullFunctionBytes=sum(b-a for a,b,_,_ in SPANS),functions=rows,
                exactSemanticWitnesses={hex(k):v for k,v in witnesses.items()},errorMessageLiteral=dict(address='0x157f3bc',text='stack overflow'),
                unimplementedCallBoundaries=[dict(call='0xf88d45',target='0xf89a75',argument=5),dict(call='0xf88d71',target='0xf89a38',argument='source diagnostic literal')],
                originalErrorBodiesAnalyzedHere=False,originalNativeOrLuaExecuted=False,stdioOrGlobalRehashDependency=False)
def main():
    p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--expected');p.add_argument('--output',required=True);a=p.parse_args();d=verify(a.elf)
    if a.expected:assert d==json.loads(Path(a.expected).read_text()),'frozen source evidence mismatch'
    out=Path(a.output);out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(d,indent=2)+'\n')
    print('PASS: 590 exact bytes / 5 full FDE ranges / source store and branch witnesses; error calls remain unexecuted boundaries')
if __name__=='__main__':main()
