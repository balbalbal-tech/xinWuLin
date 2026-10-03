#!/usr/bin/env python3
"""Static decoding + bounded abstract address/constant facts. Does not execute GS or emulate native code."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATHS_SHA='4d9421faf4776c21fc946174b6276c644477fddfb9d2a1822175f771abf923f5'
_DECODE_CACHE={}

def analyze_fresh(functions,seed_unknown=None):
    mem={};provenance={};writes=[];reads=[];branches=[];calls=[];paths={};cache={}
    def put(off,n,val,site,record=True):
     assert 0<=off and off+n<=0xba,(off,n)
     for i in range(n):mem[off+i]=((val>>(8*i))&255) if isinstance(val,int) else ('symbolbyte',val,i);provenance[off+i]=site
     if record:writes.append(dict(site=site,offset=off,width=n,value=val))
    initial=dict(mem)
    if seed_unknown is not None:
     for i in range(0xba):
      if i not in mem:mem[i]=(seed_unknown+i)%256;provenance[i]=-1

    def deref(ptr,n,site):
     assert isinstance(ptr,tuple) and ptr[0]=='local',('nonlocal read',ptr,hex(site))
     off=ptr[1];v=[mem.get(off+i) for i in range(n)];assert None not in v,('unknown field read',hex(off),n,hex(site))
     if all(isinstance(x,int) for x in v):x=sum(b<<(8*i) for i,b in enumerate(v))
     else:
      assert all(isinstance(b,tuple) and b[0]=='symbolbyte' and b[1]==v[0][1] and b[2]==i for i,b in enumerate(v)),('partial pointer',v)
      x=v[0][1]
     reads.append(dict(site=site,offset=off,width=n,value=x,lastStores=sorted(set(provenance[off+i] for i in range(n)))))
     return x
    alias={'eax':'rax','ax':'rax','al':'rax','edi':'rdi','esi':'rsi','edx':'rdx','ecx':'rcx','ebx':'rbx','dl':'rdx','cl':'rcx'}
    def width(s):return 8 if s.startswith('QWORD') or s.startswith('r') else 4 if s.startswith('DWORD') or s.startswith('e') else 2 if s.startswith('WORD') or s=='ax' else 1

    def decode(entry):
     if entry not in functions:raise ValueError(f'Unclosed fresh-path callee {entry:x}')
     return {site:(h,op) for site,h,op in functions[entry]}
    serial=0

    def analyze(entry,args,depth=0):
     nonlocal serial
     assert depth<16,'call budget'
     serial+=1;cid=serial;regs=dict(args);stack={};flags=None;pc=entry;path=[];localreads=len(reads)
     def rr(r):
      if r in regs:return regs[r]
      v=regs.get(alias.get(r,r));return v & ((1<<(8*width(r)))-1) if isinstance(v,int) else v
     def wr(r,v):
      base=alias.get(r,r)
      if r in ('al','ax','dl','cl'):
       old=regs.get(base);regs[base]=((old & ~((1<<(8*width(r)))-1))|v) if isinstance(old,int) and isinstance(v,int) else None;regs[r]=v
      else:
       for a,b in alias.items():
        if b==base:regs.pop(a,None)
       regs[base]=v & 0xffffffff if width(r)==4 and isinstance(v,int) else v
     def addr(src):
      m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',src);assert m,('address',src)
      if m[1]=='rbp':return ('stack',m[2] or '0')
      a=rr(m[1]);d=int(m[2],16) if m[2] else 0
      assert isinstance(a,tuple) and a[0]=='local',('address base',a,src,hex(pc))
      return ('local',a[1]+d)
     def val(s):
      if re.fullmatch(r'(0x[0-9a-f]+|[0-9]+)',s):return int(s,0)
      if '[' not in s:return rr(s)
      p=addr(s[s.index('[')+1:s.index(']')])
      if p[0]=='stack':return stack.get(p[1])
      return deref(p,width(s),pc)
     def save(dst,v):
      if '[' not in dst:wr(dst,v);return
      p=addr(dst[dst.index('[')+1:dst.index(']')])
      if p[0]=='stack':stack[p[1]]=v
      else:
       assert v is not None,('unknown write',hex(pc));put(p[1],width(dst),v,pc)
     for _ in range(1000):
      assert pc in decode(entry),('branch left proved fresh path',hex(entry),hex(pc))
      h,op=decode(entry)[pc];path.append([pc,h,op]);mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')];nxt=pc+len(bytes.fromhex(h))
      if mn in ('push','pop','leave','nop'):pass
      elif mn=='ret':break
      elif mn=='mov':
       if ops!=['rbp','rsp']:save(ops[0],val(ops[1]))
      elif mn=='movzx':save(ops[0],val(ops[1]))
      elif mn=='lea':save(ops[0],addr(ops[1][ops[1].index('[')+1:ops[1].index(']')]))
      elif mn in ('add','sub'):
       if ops[0]!='rsp':
        a=val(ops[0]);d=val(ops[1])*(1 if mn=='add' else -1);assert a is not None
        save(ops[0],a+d if isinstance(a,int) else (a[0],a[1]+d))
      elif mn in ('cmp','test'):
       a,b=map(val,ops);assert a is not None and b is not None,('unknown comparison',hex(pc),ops)
       if mn=='test':
        assert a==b or isinstance(a,int) and isinstance(b,int),('test',a,b)
        flags=(a==0 if a==b else (a&b)==0)
       else:flags=a==b
      elif mn in ('sete','setne'):
       assert flags is not None;save(ops[0],int(flags if mn=='sete' else not flags))
      elif mn in ('je','jne','jmp'):
       target=int(ops[0].split()[0],16)
       if mn=='jmp':nxt=target
       else:
        assert flags is not None;take=flags if mn=='je' else not flags
        branches.append(dict(entry=entry,site=pc,target=target,taken=take,zeroFlag=flags,contextThis=args.get('rdi'),next=target if take else nxt))
        if take:nxt=target
      elif mn=='call':
       assert h.startswith('e8') and len(h)==10,('indirect call reached',hex(pc))
       target=pc+5+int.from_bytes(bytes.fromhex(h)[1:],'little',signed=True)
       args2={k:rr(k) for k in ['rdi','rsi','rdx','rcx','r8','r9']}
       calls.append(dict(site=pc,target=target,entry=entry,thisValue=args2['rdi'],secondValue=args2['rsi']))
       if target==0x44b268:
        assert args2['rdi'][0]=='local' and args2['rsi']==0 and isinstance(args2['rdx'],int)
        put(args2['rdi'][1],args2['rdx'],0,pc);result=args2['rdi']
       else:result=analyze(target,args2,depth+1)
       for r in ['rax','rcx','rdx','rdi','rsi','r8','r9']:
        wr(r,None)
       wr('rax',result);flags=None
      else:raise ValueError(('unsupported transfer',hex(entry),hex(pc),op))
      pc=nxt
     else:raise ValueError('instruction proof budget')
     old=paths.get(entry)
     assert old is None or old==path,('path differs',hex(entry))
     paths[entry]=path
     return rr('rax')

    analyze(0x4f501a,{'rdi':('local',0)})
    analyze(0x5e0904,{'rdi':('local',0x18)})
    return dict(functionEntries=sorted(paths),calls=calls,branches=branches,reads=reads,writes=writes,
     unknownOffsets=[i for i in range(0xba) if provenance.get(i,-1)==-1],initialUnknownOffsets=[i for i in range(0xba) if i not in initial],
     finalByteFacts=[{'offset':i,'value':v} for i,v in sorted(mem.items())])

def load_module(name,path):
    spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def verify_paths(elf,elf_path,functions):
    allowed={'push','pop','leave','ret','nop','mov','movzx','lea','add','sub','cmp','test','sete','setne','je','jne','jmp','call'}
    for entry,path in functions.items():
        assert path and path[0][0]==entry and path[-1][2]=='ret','fresh path boundary'
        end=max(site+len(bytes.fromhex(h)) for site,h,_ in path);key=(str(elf_path),entry,end)
        if key not in _DECODE_CACHE:
            raw=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={entry}',f'--stop-address={end}',str(elf_path)],text=True);decoded={}
            for line in raw.splitlines():
                m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)\s*([^ ].*)?',line)
                if m and m[3]:decoded[int(m[1],16)]=(bytes.fromhex(m[2]).hex(),m[3].split('#')[0].strip())
            _DECODE_CACHE[key]=decoded
        saved=[]
        for k,(site,h,op) in enumerate(path):
            b=bytes.fromhex(h);assert elf.read(site,len(b))==b,f'source bytes {site:x}'
            assert _DECODE_CACHE[key].get(site)==(h,op),f'operand annotation {site:x}'
            mn=op.split()[0];assert mn in allowed,('unproved transfer',mn)
            if mn=='push' and op.split()[1]!='rbp':saved.append(op.split()[1])
            if mn=='pop':assert saved.pop()==op.split()[1],'callee-saved balance'
            if mn=='call':
                assert b[0]==0xe8 and len(b)==5,'indirect call on fresh path'
                target=site+5+struct.unpack('<i',b[1:])[0]
                assert target in functions or target==0x44b268,'unclosed reachable direct call'
            if k+1<len(path):
                nextpc=path[k+1][0];fall=site+len(b)
                if mn=='jmp':assert nextpc==int(op.split()[1],16),'jump PC'
                elif mn in ('je','jne'):assert nextpc in (fall,int(op.split()[1],16)),'conditional PC'
                else:assert nextpc==fall,'fallthrough PC'
        assert not saved,'callee-saved restore'

def verify_dependencies(dependency_root):
    m=json.loads((ROOT/'docs/gs-foundation/npc-child-1240/evidence/source-manifest.json').read_text())
    changed={x['path']:x for x in m['changedSharedFiles']}
    for row in m['publishedDependencies']:
        allowed={row['sha256']}
        if row['path'] in changed:allowed.add(changed[row['path']]['newSha256'])
        assert hashlib.sha256((dependency_root/row['path']).read_bytes()).hexdigest() in allowed,'dependency hash: '+row['path']
    return m

def build(elf_path,reader_path,dependency_root):
    verify_dependencies(dependency_root)
    reader=load_module('child1240_reader',reader_path);assert reader.PIN==PIN;e=reader.Elf(elf_path)
    raw=(ROOT/'docs/gs-foundation/npc-child-1240/evidence/normal-paths.json').read_bytes()
    assert hashlib.sha256(raw).hexdigest()==PATHS_SHA,'normal path pin'
    data=json.loads(raw);functions={f['entry']:f['path'] for f in data['functions']};assert len(functions)==21
    verify_paths(e,elf_path,functions)
    proof=analyze_fresh(functions)
    assert proof['functionEntries']==sorted(functions),'complete finite closure'
    assert len(proof['calls'])==39,'expanded call count'
    assert len(proof['writes'])==38 and len(proof['branches'])==2 and len(proof['reads'])==2,'write/branch/read counts'
    assert all(not x['taken'] and x['site']==0x5e8c11 for x in proof['branches']),'null-root erase loop skipped'
    assert all(x['value']==0 and x['lastStores']==[0x5e9a75] for x in proof['reads']),'constructor proves both root reads null'
    direct=[c for c in proof['calls'] if c['entry']==0x5e0904]
    assert [(c['target'],c['thisValue'][1]-0x18) for c in direct]==[(0x5e8802,0x18),(0x5e8802,0x48),(0x5e2022,0),(0x5e889a,0x48),(0x5e889a,0x18)],'source phase order'
    assert all(c['target']!=0x44b828 for c in proof['calls']),'unwind excluded'
    b=e.read(0x44b268,6);got=0x44b268+6+struct.unpack('<i',b[2:])[0]
    assert b[:2]==b'\xff\x25' and e.relocations[got]['symbol']=='memset','memset import'
    for site,target in [(0x5a900c,0x4f501a),(0x5a901e,0x5e0904)]:
        b=e.read(site,5);assert b[0]==0xe8 and site+5+struct.unpack('<i',b[1:])[0]==target,'NPC source-order call'
    # Exact instruction operands identify the NPC-relative argument offsets.
    assert e.read(0x5a8fff,18)==bytes.fromhex('488b45e84805281200004889c7e809c0f4ff'),'NPC +1228 argument block'
    assert e.read(0x5a9011,18)==bytes.fromhex('488b45e84805401200004889c7e8e1780300'),'NPC +1240 argument block'
    known={x['offset']:x['value'] for x in proof['finalByteFacts']}
    expected_unknown=list(range(0x29,0x30))+list(range(0x30,0x38))+list(range(0x3c,0x40))+list(range(0x60,0x68))+list(range(0x6c,0x70))
    assert proof['unknownOffsets']==expected_unknown and len(expected_unknown)==31,'bounded unknown bytes'
    # Independently match each fresh helper's ordered stores to the published shape proof.
    dep=dependency_root/'docs/gs-foundation/attribute-construction/evidence/attribute-construction-contract.json'
    baseline=json.loads(dep.read_text())
    tree=next(c for c in baseline['children'] if c['entry']==0x4f3ebe)['orderedLocalWrites']
    vector=next(c for c in baseline['children'] if c['entry']==0x4f501a)['orderedLocalWrites']
    def shape(rows,base):
        out=[]
        for x in rows:
            v=x['value'];v=['this',v[1]-base] if isinstance(v,(tuple,list)) else ['constant',v]
            out.append([x['offset']-base,x['width'],v])
        return out
    def canonical(rows):return [[x['offset'],x['width'],x['value']] for x in rows]
    assert shape(proof['writes'][:3],0)==canonical(vector),'same vector helper stores'
    assert shape(proof['writes'][3:12],0x30)==canonical(tree),'first tree full ordered shape'
    assert shape(proof['writes'][12:21],0x60)==canonical(tree),'second independent tree full ordered shape'
    assert [w['site'] for w in proof['writes'][21:30]]==[0x5e2032,0x5e203d,0x5e2048,0x5e2050,0x5e205a,0x5e2076,0x5e2092,0x5e20ae,0x5e20ca],'scalar helper order'
    for base,rows in [(0x60,proof['writes'][30:34]),(0x30,proof['writes'][34:38])]:
        assert shape(rows,base)==[[24,8,['this',8]],[16,8,['constant',0]],[32,8,['this',8]],[40,8,['constant',0]]],'clear exact writes, same sentinel'
    assert all(w['offset']>=0 and w['offset']+w['width']<=0xba for w in proof['writes']),'local write bounds'
    assert all(c['thisValue'][0]=='local' for c in proof['calls']),'no foreign object argument'
    assert all(not ('rip' in op or 'fs:' in op or 'gs:' in op) for f in functions.values() for _,_,op in f),'no global/TLS access'
    names={f'{entry:x}':[x['symbol'] for x in e.symbols if x['address']==entry and x['symbolType']==2] for entry in functions}
    return json.dumps(dict(schemaVersion=1,elfSha256=PIN,authority='GS_STATIC_FRESH_ONLY_LOCAL_CONSTRUCTION',
        roots=[dict(npcOffset=0x1228,entry=0x4f501a,extent=24),dict(npcOffset=0x1240,entry=0x5e0904,extent=0xa2)],
        groupExtent=0xba,nativeSizeofClaimed=False,exactEntrySymbols=names,proof=proof,
        preservation=dict(allReadsKnownLocal=True,allWritesLocal=True,noGlobalOrAllocatorOrCallbackReached=True,
            earlierCharacterAttributeEf8NotWritten=True,unknownCountWithinBoundedChildPrefix=31),
        boundaries=dict(arbitraryResetImplemented=False,nonemptyClearImplemented=False,destructionImplemented=False,
            npcComplete=False,poolReady=False,nativeOrLuaExecuted=False,worlddbUsed=False)),indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',ROOT));p.add_argument('--network-verifier',type=Path);p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    out=build(a.elf,a.network_verifier or a.dependency_root/'tools/gs_network/verify_elf.py',a.dependency_root)
    dest=ROOT/'docs/gs-foundation/npc-child-1240/evidence/child-construction-contract.json'
    if a.write:dest.write_text(out)
    else:assert dest.read_text()==out,'frozen contract mismatch'
    print('PASS 21 normal function paths, 38 ordered writes, two constructor-proved null-root branches, 31 bounded unknown bytes')
if __name__=='__main__':main()
