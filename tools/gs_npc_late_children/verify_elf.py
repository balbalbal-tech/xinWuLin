#!/usr/bin/env python3
"""Static decoding + bounded abstract address/constant facts. Does not execute GS or emulate native code."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATHS_SHA='e533dee4f61e862bb1053e7f98902e12aebdb268485f81add7fb1fb6fec7b6c3'
INVENTORY_SHA='a8b69284e9361bdff5d576d95266a8922c1382e8b29a2de773f12b91d119d794'
_DECODE_CACHE={}

def analyze_fresh(functions,seed_unknown=None):
    mem={};provenance={};writes=[];reads=[];branches=[];calls=[];paths={};cache={}
    def put(off,n,val,site,record=True):
     assert 0<=off and off+n<=0xa0,(off,n)
     for i in range(n):mem[off+i]=((val>>(8*i))&255) if isinstance(val,int) else ('symbolbyte',val,i);provenance[off+i]=site
     if record:writes.append(dict(site=site,offset=off,width=n,value=val))
    initial=dict(mem)
    if seed_unknown is not None:
     for i in range(0xa0):
      if i not in mem:mem[i]=(seed_unknown+i)%256;provenance[i]=-1

    def deref(ptr,n,site):
     assert isinstance(ptr,tuple) and ptr[0]=='child',('nonlocal read',ptr,hex(site))
     off=ptr[1];v=[mem.get(off+i) for i in range(n)];assert None not in v,('unknown field read',hex(off),n,hex(site))
     if all(isinstance(x,int) for x in v):x=sum(b<<(8*i) for i,b in enumerate(v))
     else:
      assert all(isinstance(b,tuple) and b[0]=='symbolbyte' and b[1]==v[0][1] and b[2]==i for i,b in enumerate(v)),('partial pointer',v)
      x=v[0][1]
     reads.append(dict(site=site,offset=off,width=n,value=x,lastStores=sorted(set(provenance[off+i] for i in range(n)))))
     return x
    alias={'eax':'rax','ax':'rax','al':'rax','edi':'rdi','esi':'rsi','edx':'rdx','ecx':'rcx','ebx':'rbx','dl':'rdx','cl':'rcx','r12d':'r12','r13d':'r13'}
    def width(s):return 8 if s.startswith('QWORD') or (s.startswith('r') and not s.endswith('d')) else 4 if s.startswith('DWORD') or s.startswith('e') or s.endswith('d') else 2 if s.startswith('WORD') or s=='ax' else 1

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
       regs[base]=v & ((1<<(8*width(r)))-1) if isinstance(v,int) else v
     def addr(src):
      m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',src);assert m,('address',src)
      if m[1]=='rbp':return ('stack',m[2] or '0')
      a=rr(m[1]);d=int(m[2],16) if m[2] else 0
      assert isinstance(a,tuple) and a[0]=='child',('address base',a,src,hex(pc))
      return ('child',a[1]+d)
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
      elif mn=='movsxd':
       v=val(ops[1]);assert isinstance(v,int);save(ops[0],v if v<0x80000000 else v-0x100000000)
      elif mn=='shl':
       v=val(ops[0]);assert isinstance(v,int);save(ops[0],v<<int(ops[1],0))
      elif mn=='lea':save(ops[0],addr(ops[1][ops[1].index('[')+1:ops[1].index(']')]))
      elif mn in ('add','sub'):
       if ops[0]!='rsp':
        a,d=val(ops[0]),val(ops[1]);assert a is not None and d is not None
        if isinstance(a,int) and isinstance(d,int):result=a+d if mn=='add' else a-d
        elif isinstance(a,tuple) and isinstance(d,int):result=(a[0],a[1]+d*(1 if mn=='add' else -1))
        elif isinstance(a,int) and isinstance(d,tuple) and mn=='add':result=(d[0],d[1]+a)
        else:raise ValueError('unsupported pointer arithmetic')
        save(ops[0],result)
      elif mn in ('cmp','test'):
       a,b=map(val,ops);assert a is not None and b is not None,('unknown comparison',hex(pc),ops)
       if mn=='test':
        assert a==b or isinstance(a,int) and isinstance(b,int)
        flags=(a==0 if a==b else (a&b)==0,False)
       else:
        bits=8*width(ops[0]);signed=lambda x:x-(1<<bits) if isinstance(x,int) and x>=(1<<(bits-1)) else x
        flags=(a==b,signed(a)<signed(b) if isinstance(a,int) and isinstance(b,int) else False)
      elif mn in ('sete','setne','setle'):
       assert flags is not None;save(ops[0],int(flags[0] if mn=='sete' else not flags[0] if mn=='setne' else flags[0] or flags[1]))
      elif mn in ('je','jne','jmp'):
       target=int(ops[0].split()[0],16)
       if mn=='jmp':nxt=target
       else:
        assert flags is not None;take=flags[0] if mn=='je' else not flags[0]
        branches.append(dict(entry=entry,site=pc,target=target,taken=take,zeroFlag=flags[0],contextThis=args.get('rdi'),next=target if take else nxt))
        if take:nxt=target
      elif mn=='call':
       assert h.startswith('e8') and len(h)==10,('indirect call reached',hex(pc))
       target=pc+5+int.from_bytes(bytes.fromhex(h)[1:],'little',signed=True)
       args2={k:rr(k) for k in ['rdi','rsi','rdx','rcx','r8','r9']}
       calls.append(dict(site=pc,target=target,entry=entry,thisValue=args2['rdi'],secondValue=args2['rsi']))
       if target==0x44b268:
        assert args2['rdi'][0]=='child' and args2['rsi']==0 and isinstance(args2['rdx'],int)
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

    analyze(0xcc1df8,{'rdi':('child',0)})
    return dict(functionEntries=sorted(paths),calls=calls,branches=branches,reads=reads,writes=writes,
     unknownOffsets=[i for i in range(0xa0) if provenance.get(i,-1)==-1],initialUnknownOffsets=[i for i in range(0xa0) if i not in initial],
     finalByteFacts=[{'offset':i,'value':v} for i,v in sorted(mem.items())])

def load_module(name,path):
    spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def verify_paths(elf,elf_path,functions):
    allowed={'push','pop','leave','ret','nop','mov','movzx','movsxd','shl','lea','add','sub','cmp','test','sete','setne','setle','je','jne','jmp','call'}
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

def verify_inventory(e):
    p=ROOT/'docs/gs-foundation/npc-late-children/evidence/14d8-and-root-inventory.json';raw=p.read_bytes();assert hashlib.sha256(raw).hexdigest()==INVENTORY_SHA,'late inventory pin';d=json.loads(raw)
    assert d['sourceElfSha256']==PIN
    for x in d['codeSpans']:
        assert e.read(x['start'],x['end']-x['start']).hex()==x['bytes'],'inventory code span'
    def direct(site,target):
        b=e.read(site,5);assert b[0]==0xe8 and site+5+struct.unpack('<i',b[1:])[0]==target,'inventory direct call'
    c=d['child14d8']
    for x in c['normalDirectChildConstructors']+c['postIndexCalls']:
        direct(x['site'],x['entry'])
        assert e.read(x['site']-9,9)==b'\x48\x05'+struct.pack('<I',x['thisOffset'])+b'\x48\x89\xc7','inventory this offset'
    i=c['indexInitialization'];direct(i['site'],i['entry']);direct(i['calleeAllocationSite'],i['nativeBoundary'])
    assert e.read(0x6b2b25,14)==bytes.fromhex('480538020000be400000004889c7'),'index argument 64'
    assert e.read(0xf60fff,4)==bytes.fromhex('48c1e003'),'index allocation scale 8'
    assert i['requestedEntries']==64 and i['bytesIfAllocationBranchTaken']==64*8,'conditional request size'
    assert e.read(0x6b2b38,4)==bytes.fromhex('488b45e8') and i['resultIgnoredAtRoot'],'return value not tested at root'
    assert e.read(0x6b2b72,10)==bytes.fromhex('c780d802000000000000'),'last direct child scalar'
    assert [(x['offset'],x['length']) for x in c['rootMemsets']]==[(0x34,512),(0x14,32),(4,16)]
    for x in c['rootMemsets']:
        direct(x['site'],0x44b268)
        assert e.read(x['site']-17,17)==b'\x48\x83\xc0'+bytes([x['offset']])+b'\xba'+struct.pack('<I',x['length'])+b'\xbe\x00\x00\x00\x00\x48\x89\xc7','memset argument block'
    assert e.read(i['sourceNullResultBranch'],2)==bytes.fromhex('745d'),'null allocation branch'
    for x in d['rootTransition']['order'][:2]:
        assert e.read(x['site']-9,9)==b'\x48\x05'+struct.pack('<I',x['thisOffset'])+b'\x48\x89\xc7','root child this offset'
    for x in d['rootTransition']['order']:
        if 'entry' in x:direct(x['site'],x['entry'])
    for x in d['rootTransition']['resetFirstCalls']:direct(x['site'],x['entry'])
    assert e.read(0x5a906f,11)==bytes.fromhex('48c780281a000000000000'),'root +1a28 store'
    assert not c['transitiveClosureComplete'] and not c['ownedFootprintProven'] and not c['managedImplementationPresent'],'inventory not completion'
    assert not d['rootTransition']['rootStoreApplied'] and not d['rootTransition']['resetApplied'],'no root action applied'
    return d

def verify_dependencies(root):
    d=json.loads((ROOT/'docs/gs-foundation/npc-late-children/evidence/source-manifest.json').read_text())
    for x in d['dependencies']:assert hashlib.sha256((root/x['path']).read_bytes()).hexdigest()==x['sha256'],'dependency hash: '+x['path']
    return d

def build(elf_path,reader_path,dependency_root):
    verify_dependencies(dependency_root)
    r=load_module('late_child_reader',reader_path);assert r.PIN==PIN;e=r.Elf(elf_path);verify_inventory(e)
    raw=(ROOT/'docs/gs-foundation/npc-late-children/evidence/1928-normal-paths.json').read_bytes();assert hashlib.sha256(raw).hexdigest()==PATHS_SHA,'1928 path catalog pin'
    fs={f['entry']:f['path'] for f in json.loads(raw)};verify_paths(e,elf_path,fs);p=analyze_fresh(fs)
    assert p['functionEntries']==sorted(fs),'full closure used'
    assert len(p['writes'])==39 and len(p['reads'])==3 and len(p['unknownOffsets'])==52,'finite child effects'
    assert [(c['target'],c['thisValue'][1]) for c in p['calls'] if c['entry']==0xcc1df8]==[(0xcc893e,o) for o in [0x10,0x40,0x70]]+[(0xcc89d6,o) for o in [0x10,0x40,0x70]],'construct all then clear ascending'
    assert all(x['value']==0 and x['lastStores']==[0xcca7b1] for x in p['reads']),'constructor root null provenance'
    for site in [0xcc1e37,0xcc1ebc]:assert [x['taken'] for x in p['branches'] if x['site']==site]==[True,True,True,False],'actual signed/count loop proof'
    assert all(not x['taken'] for x in p['branches'] if x['site']==0xcc8fa5),'skip only proved empty erase'
    baseline=json.loads((dependency_root/'docs/gs-foundation/attribute-construction/evidence/attribute-construction-contract.json').read_text())
    shape=next(c['orderedLocalWrites'] for c in baseline['children'] if c['entry']==0x4f3ebe)
    canonical=[[w['offset'],w['width'],w['value']] for w in shape]
    def normalize(rows,base):
      return [[w['offset']-base,w['width'],['constant',w['value']] if isinstance(w['value'],int) else ['this',w['value'][1]-base]] for w in rows]
    for i,base in enumerate([0x10,0x40,0x70]):
      assert normalize(p['writes'][i*9:i*9+9],base)==canonical,'independent nine-store shape match'
      assert normalize(p['writes'][27+i*4:31+i*4],base)==[[24,8,['this',8]],[16,8,['constant',0]],[32,8,['this',8]],[40,8,['constant',0]]],'same-sentinel clear writes'
    assert all(0x10<=w['offset'] and w['offset']+w['width']<=0xa0 for w in p['writes']),'first16 and sibling preservation'
    assert all(not('rip' in op or 'fs:' in op or 'gs:' in op) for f in fs.values() for _,_,op in f),'no globals/TLS'
    names={f'{a:x}':[x['symbol'] for x in e.symbols if x['address']==a and x['symbolType']==2] for a in fs}
    return json.dumps(dict(schemaVersion=1,elfSha256=PIN,entry=0xcc1df8,npcOffset=0x1928,authority='GS_STATIC_FRESH_CHILD_WITH_EXACT_WRITE_AND_BRANCH_PROOF',
      representedExtent=0xa0,nativeSizeofClaimed=False,exactEntrySymbols=names,proof=p,
      preservation=dict(first16Unknown=True,threeDistinctSentinels=True,sameInstancesAcrossAscendingClears=True,earlierSiblingsUntouchedByThisLocalClosure=True),
      boundaries=dict(child14d8Complete=False,root1a28StoreApplied=False,npcResetApplied=False,npcComplete=False,poolReady=False,arbitraryNonemptyClearImplemented=False,nativeOrLuaExecuted=False,worlddbUsed=False)),indent=2)+'\n'
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',ROOT));p.add_argument('--write',action='store_true');a=p.parse_args()
 if a.elf is None:p.error('--elf or GS_ELF required')
 out=build(a.elf,a.dependency_root/'tools/gs_network/verify_elf.py',a.dependency_root);dest=ROOT/'docs/gs-foundation/npc-late-children/evidence/1928-construction-contract.json'
 if a.write:dest.write_text(out)
 else:assert dest.read_text()==out,'contract mismatch'
 print('PASS complete fresh +1928 local closure; three constructors then three clears; 39 stores / 52 bounded unknown bytes')
if __name__=='__main__':main()
