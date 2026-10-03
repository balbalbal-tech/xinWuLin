#!/usr/bin/env python3
"""Static decoding + bounded abstract address/constant facts. Does not execute GS or emulate native code."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATHS_SHA='bc2be83adeca13cf8938f020e1fa7491d886da307472e5cf1adeec02a94d907c'

_DECODE_CACHE={}

def analyze_fresh(functions,summaries,relocations,seed_unknown=None):
    mem={};provenance={};writes=[];reads=[];branches=[];calls=[];paths={};allocations=[];returns=[];events=[];summaryUses=[]
    def put(off,n,val,site,record=True,region="npc"):
     assert 0<=off and off+n<=0x1a30,(region,off,n)
     assert region=='npc';flat=off
     for i in range(n):mem[flat+i]=((val>>(8*i))&255) if isinstance(val,int) else val[1] if val[0]=='fill' else ('symbolbyte',val,i);provenance[flat+i]=site
     if record:
      w=dict(site=site,region=region,offset=off,width=n,value=val);writes.append(w);events.append(dict(kind='write',**w))
    initial=dict(mem)
    if seed_unknown is not None:
     for i in range(0x1a30):
      if i not in mem:mem[i]=(seed_unknown+i)%256;provenance[i]=-1

    def deref(ptr,n,site):
     assert isinstance(ptr,tuple) and ptr[0]=='npc',('nonlocal read',ptr,hex(site))
     off=ptr[1];flat=off;v=[mem.get(flat+i) for i in range(n)];assert None not in v,('unknown field read',hex(off),n,hex(site))
     if all(isinstance(x,int) for x in v):x=sum(b<<(8*i) for i,b in enumerate(v))
     else:
      assert all(isinstance(b,tuple) and b[0]=='symbolbyte' and b[1]==v[0][1] and b[2]==i for i,b in enumerate(v)),('partial pointer',v)
      x=v[0][1]
     reads.append(dict(site=site,region=ptr[0],offset=off,width=n,value=x,lastStores=sorted(set(provenance[flat+i] for i in range(n)))))
     return x
    alias={'eax':'rax','ax':'rax','al':'rax','edi':'rdi','esi':'rsi','edx':'rdx','ecx':'rcx','ebx':'rbx','dl':'rdx','cl':'rcx','r12d':'r12','r13d':'r13'}
    def width(s):return 8 if s.startswith('QWORD') or (s.startswith('r') and not s.endswith('d')) else 4 if s.startswith('DWORD') or s.startswith('e') or s.endswith('d') else 2 if s.startswith('WORD') or s=='ax' else 1

    def decode(entry):
     if entry not in functions:raise ValueError(f'Unclosed fresh-path callee {entry:x}')
     return {site:(h,op) for site,h,op in functions[entry]}

    def analyze(entry,args,depth=0):
     assert depth<16,'call budget'
     regs=dict(args);stack={};flags=None;pc=entry;path=[]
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
      if src in ['rax+rdx*2+0x8','rax+rdx*2+0xc','rax+rdx*2+0x10','rax+rdx*4+0xc']:
       a,d=rr('rax'),rr('rdx');assert a[0]=='npc' and isinstance(d,int);scale=4 if '*4' in src else 2;tail=int(src.rsplit('+',1)[1],16);return ('npc',a[1]+d*scale+tail)
      if src in ['rdx+rax*1','rcx+rax*1']:
       a,d=rr(src[:3]),rr('rax');assert isinstance(a,int) and isinstance(d,int);return (a+d)&0xffffffffffffffff
      if src.startswith('rip+'):
       slot=pc+len(bytes.fromhex(h))+int(src[4:],16);rel=relocations[slot];assert rel['type']==6 and rel['addend']==0 and rel['symbol'].startswith('_ZTV');return ('got-symbol',rel['symbol'])
      m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',src);assert m,('address',src)
      if m[1]=='rbp':return ('stack',m[2] or '0')
      a=rr(m[1]);d=int(m[2],16) if m[2] else 0
      assert isinstance(a,tuple) and (a[0]=='npc' or a[0].startswith('symbol:')),('address base',a,src,hex(pc))
      return (a[0],a[1]+d)
     def val(s):
      if re.fullmatch(r'(0x[0-9a-f]+|[0-9]+)',s):return int(s,0)
      if '[' not in s:return rr(s)
      p=addr(s[s.index('[')+1:s.index(']')])
      if p[0]=='stack':return stack.get(p[1])
      if p[0]=='got-symbol':return ('symbol:'+p[1],0)
      return deref(p,width(s),pc)
     def save(dst,v):
      if '[' not in dst:wr(dst,v);return
      p=addr(dst[dst.index('[')+1:dst.index(']')])
      if p[0]=='stack':stack[p[1]]=v
      else:
       assert v is not None,('unknown write',hex(pc));put(p[1],width(dst),v,pc,region=p[0])
     for _ in range(4000):
      assert pc in decode(entry),('branch left proved fresh path',hex(entry),hex(pc))
      h,op=decode(entry)[pc];path.append([pc,h,op]);mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')];nxt=pc+len(bytes.fromhex(h))
      if mn in ('push','pop','leave','nop'):pass
      elif mn=='ret':break
      elif mn in ('mov','movabs'):
       if ops!=['rbp','rsp']:save(ops[0],val(ops[1]))
      elif mn=='movzx':save(ops[0],val(ops[1]))
      elif mn=='cdqe':
       x=rr('eax');assert isinstance(x,int);wr('rax',x if x<0x80000000 else x-0x100000000)
      elif mn=='movsxd':
       v=val(ops[1]);assert isinstance(v,int);save(ops[0],v if v<0x80000000 else v-0x100000000)
      elif mn=='sar':
       x=val(ops[0]);assert isinstance(x,int);bits=8*width(ops[0]);x=x-(1<<bits) if x>=(1<<(bits-1)) else x;save(ops[0],x>>int(ops[1],0))
      elif mn=='imul':
       a,b=val(ops[0]),val(ops[1]);assert isinstance(a,int) and isinstance(b,int);save(ops[0],a*b)
      elif mn=='shl':
       v=val(ops[0]);assert isinstance(v,int);save(ops[0],v<<int(ops[1],0))
      elif mn=='lea':save(ops[0],addr(ops[1][ops[1].index('[')+1:ops[1].index(']')]))
      elif mn in ('add','sub'):
       if ops[0]!='rsp':
        a,d=val(ops[0]),val(ops[1]);assert a is not None and d is not None
        if isinstance(a,int) and isinstance(d,int):result=a+d if mn=='add' else a-d
        elif isinstance(a,tuple) and isinstance(d,int):result=(a[0],a[1]+d*(1 if mn=='add' else -1))
        elif isinstance(a,int) and isinstance(d,tuple) and mn=='add':result=(d[0],d[1]+a)
        elif isinstance(a,tuple) and isinstance(d,tuple) and mn=='sub':
         assert a[0]==d[0],'cross-region pointer difference';result=a[1]-d[1]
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
      elif mn in ('sete','setne','setle','setg'):
       assert flags is not None;save(ops[0],int(flags[0] if mn=='sete' else not flags[0] if mn=='setne' else flags[0] or flags[1] if mn=='setle' else not flags[0] and not flags[1]))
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
       events.append(dict(kind='call',site=pc,entry=target,thisValue=args2['rdi'],secondValue=args2['rsi']))
       if target in summaries:
        summaryUses.append(dict(site=pc,entry=target,thisValue=args2['rdi']))
        if target==0x591bf9:
         assert args2['rdi']==12,'proved element width';result=512//args2['rdi']
        else:
         base=args2['rdi'];assert base[0]=='npc';sumdata=summaries[target]
         for read in sumdata.get('reads',[]):
          wanted=read['value'];wanted=('npc',wanted[1]+base[1]) if isinstance(wanted,(tuple,list)) and wanted[0] in ['attr','child','local','this'] else tuple(wanted) if isinstance(wanted,list) else wanted
          assert deref(('npc',base[1]+read['offset']),read['width'],read['site'])==wanted,('summary prerequisite not preserved',hex(target),read)
         for w in sumdata['writes']:
          value=w['value']
          if isinstance(value,(tuple,list)):
           if value[0] in ['attr','child','local','this']:value=('npc',value[1]+base[1])
           elif value[0]=='constant':value=value[1]
           elif value[0]=='symbol':value=('symbol:'+value[1],value[2])
           else:value=tuple(value)
          put(base[1]+w['offset'],w['width'],value,w['site'])
         result=None
       elif target==0x44b268:
        assert args2['rdi'][0]=='npc' and isinstance(args2['rsi'],int) and isinstance(args2['rdx'],int)
        put(args2['rdi'][1],args2['rdx'],('fill',args2['rsi']&255),pc);result=args2['rdi']
       else:result=analyze(target,args2,depth+1)
       events.append(dict(kind='return',site=pc,entry=target))
       for r in ['rax','rcx','rdx','rdi','rsi','r8','r9']:
        wr(r,None)
       wr('rax',result);flags=None
      else:raise ValueError(('unsupported transfer',hex(entry),hex(pc),op))
      pc=nxt
     else:raise ValueError('instruction proof budget')
     old=paths.get(entry)
     assert old is None or old==path,('path differs',hex(entry))
     paths[entry]=path
     returns.append(dict(entry=entry,lowByte=rr('al')))
     return rr('rax')

    analyze(0x5a8f9c,{'rdi':('npc',0)})
    return dict(functionEntries=sorted(paths),summaryUses=summaryUses,events=events,returns=returns,calls=calls,branches=branches,reads=reads,writes=writes,
     unknownOffsets=[i for i in range(0x1a30) if provenance.get(i,-1)==-1],initialUnknownOffsets=[i for i in range(0x1a30) if i not in initial],
     finalByteFacts=[{'offset':i,'value':v} for i,v in sorted(mem.items())])

def load_module(name,path):
    spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def verify_paths(elf,elf_path,functions,summaries):
    allowed={'push','pop','leave','ret','nop','mov','movabs','movzx','movsxd','cdqe','sar','imul','shl','lea','add','sub','cmp','test','sete','setne','setle','setg','je','jne','jmp','call'}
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
                assert target in functions or target==0x44b268 or target in summaries,'unclosed reachable direct call'
            addresses={x[0] for x in path};fall=site+len(b)
            if mn=='jmp':assert int(op.split()[1],16) in addresses,'jump PC'
            elif mn in ('je','jne'):assert fall in addresses or int(op.split()[1],16) in addresses,'conditional successor'
            elif mn!='ret':assert fall in addresses,'fallthrough PC'
        assert not saved,'callee-saved restore'

def verify_dependencies(dependency_root):
    m=json.loads((ROOT/'docs/gs-foundation/npc-fresh-construction/evidence/source-manifest.json').read_text())
    changes={x['path']:x for x in m['sharedChanges']}
    for x in m['dependencies']:
        actual=hashlib.sha256((dependency_root/x['path']).read_bytes()).hexdigest()
        allowed=[x['sha256']]
        if x['path'] in changes:allowed.append(changes[x['path']]['afterSha256'])
        assert actual in allowed,'dependency drift: '+x['path']
    for x in m['sharedChanges']:
        assert hashlib.sha256((ROOT/x['path']).read_bytes()).hexdigest()==x['afterSha256'],'staged shared delta changed'
    return m

def derive(functions,summaries,relocations):
    p=analyze_fresh(functions,summaries,relocations)
    assert len(p['functionEntries'])==86 and len(p['summaryUses'])==8
    assert (len(p['writes']),len(p['reads']),len(p['branches']),len(p['calls']),len(p['unknownOffsets']))==(714,53,23,115,1353),'normal closure counts'
    assert [x['value'] for x in p['writes'] if x['offset']==0]==[('symbol:_ZTV11KCoreObject',16),('symbol:_ZTV10KCharacter',16),('symbol:_ZTV4KNpc',16)],'virtual-type source order'
    calls=[x for x in p['calls'] if x['entry']==0x5a8f9c]
    assert [x['target'] for x in calls]==[0x5ff9f8,0x60633c,0x58af20,0x5f0830,0x4f501a,0x5e0904,0x5d7bbe,0x5da9e8,0x6b2a58,0xcc1df8,0x5a998c,0x58b040,0x5e1756],'complete ctor including post-reset calls'
    assert [x['target'] for x in p['calls'] if x['entry']==0x5a998c][:3]==[0x606ee2,0x5ffada,0x5dab2a],'attribute before Character before queue'
    for pc,count in [(0x5a9d34,2),(0x5a9ea3,11)]:assert [x['taken'] for x in p['branches'] if x['site']==pc]==[True]*count+[False],'finite signed source loop'
    for pc,want in [(0x58b1dd,True),(0x58b217,False),(0x5aa05b,True),(0x591c5c,False)]:assert [x['taken'] for x in p['branches'] if x['site']==pc]==[want],'fresh-only branch proof'
    assert all(not x['taken'] for x in p['branches'] if x['site'] in [0x4f62a7,0x69bcc1,0x6bbe3d,0x4bb559]),'all four fresh tree roots skip nonempty branches'
    assert next(x['value'] for x in p['reads'] if x['site']==0x58b1d3)==0
    assert next(x['value'] for x in p['reads'] if x['site']==0x5aa051)==0
    assert next(x['lowByte'] for x in p['returns'] if x['entry']==0x5926b3)==0,'actual signed iterator arithmetic returns zero'
    w=p['writes'];assert w[-4:]==[dict(site=pc,region='npc',offset=o,width=n,value=0) for pc,o,n in [(0x5a90cc,0x174,1),(0x5a90d7,0x164,4),(0x5a90e5,0x168,4),(0x5a90f3,0x1925,1)]]
    assert next(x for x in w if x['site']==0x58b23e)['value']==('npc',0)
    assert next(x for x in w if x['site']==0x5e176a)['value']==('npc',0)
    assert all(0<=x['offset'] and x['offset']+x['width']<=0x1a30 for x in w)
    assert not any('fs:' in op or 'gs:' in op for f in functions.values() for _,_,op in f),'no new TLS'
    return p

def build(elf_path,dependency_root,write=False):
    verify_dependencies(dependency_root)
    reader=load_module('npc_root_elf_reader',dependency_root/'tools/gs_network/verify_elf.py');assert reader.PIN==PIN;elf=reader.Elf(elf_path)
    raw=(ROOT/'docs/gs-foundation/npc-fresh-construction/evidence/normal-root-paths.json').read_bytes();assert hashlib.sha256(raw).hexdigest()==PATHS_SHA,'root catalog pin'
    functions={x['entry']:x['path'] for x in json.loads(raw)}
    sm=load_module('root_summaries',ROOT/'tools/gs_npc_fresh_construction/dependency_summaries.py');summaries=sm.build_summaries(dependency_root)
    artifact=json.loads((ROOT/'docs/gs-foundation/npc-fresh-construction/evidence/dependency-summaries.json').read_text());assert all(dict(entry=e,**x)==a for (e,x),a in zip(summaries.items(),artifact)) and len(summaries)==len(artifact),'dependency summary regeneration'
    verify_paths(elf,elf_path,functions,summaries);proof=derive(functions,summaries,elf.relocations)
    generator=load_module('root_plan_generator',ROOT/'tools/gs_npc_fresh_construction/render_plan.py');rendered=generator.render_plan(proof)
    assert (ROOT/'server/GS/NpcFreshConstruction/Recovered_NpcInitializationPlan.g.cs').read_text()==rendered,'compiled managed plan differs from independently derived source effects'
    # Check every new global read is vtable metadata, never a clock or runtime/session value.
    globals=[]
    for path in functions.values():
        for pc,h,op in path:
            m=re.search(r'\[rip\+0x([0-9a-f]+)\]',op)
            if m:
                slot=pc+len(bytes.fromhex(h))+int(m[1],16);rel=elf.relocations[slot];assert rel['type']==6 and rel['addend']==0 and rel['symbol'].startswith('_ZTV')
                globals.append(dict(site=pc,gotSlot=slot,symbol=rel['symbol'],metadataOnly=True))
    assert any(x['site']==0x5a8fbb and x['symbol']=='_ZTV4KNpc' for x in globals)
    proof.pop('events');proof.pop('finalByteFacts');proof.pop('initialUnknownOffsets')
    result=dict(schemaVersion=1,elfSha256=PIN,authority='GS_FRESH_NORMAL_LOCAL_STATE_WITH_EXPLICIT_NEW_MANAGED_ALLOCATION',entry=0x5a8f9c,normalReturnAt=0x5a9102,representedExtent=0x1a30,nativeSizeofClaimed=False,proof=proof,
      exactEntrySymbols={f'{a:x}':[x['symbol'] for x in elf.symbols if x['address']==a and x['symbolType']==2] for a in functions},metadataReads=globals,
      evidenceAccounting=dict(localFunctions=86,pinnedDependencySummaries=8,mixedWritesAndFinalFacts=714,ef8HeaderFinalFacts=20,sourceReads=53,conditionalDecisions=23),
      finalFacts=dict(unknownBytes=1353,identityAt08=0,indexAt0c=0,kindAt15c=0,frameStampAt18e8=0,ef8OwnerAtFb0='same root',ownerAt12e8='same root',attributeResetBeforeCharacter=True),
      managedPolicies=dict(singlePrivateBuilder=True,noExternalMutationWindow=True,sameAttributeInstance=True,currentKnownnessIsAuthoritative=True,logicalRequests=9,cumulativeLogicalBytes=2776,peakLogicalBytes=1696,heldLogicalBytes=1644,newFailureCleanup=True,nativeNullAllocationBehaviorEquivalent=False),
      boundaries=dict(originalNativeCodeExecuted=False,originalAllocatorHooksExecuted=False,originalUnwindImplemented=False,reusedOrNonemptyResetImplemented=False,worlddbUsed=False,networkOrAuthenticationImplemented=False,poolMaterializationGranted=False,worldRegistrationPerformed=False))
    out=json.dumps(result,indent=2)+'\n';dest=ROOT/'docs/gs-foundation/npc-fresh-construction/evidence/root-contract.json'
    if write:dest.write_text(out)
    else:assert dest.read_text()==out,'root contract differs'
    return result

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',ROOT));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    build(a.elf,a.dependency_root,a.write)
    print('PASS full fresh local root through 5a9102: 714 mixed effects/facts, 53 reads, 23 decisions, 1353 bounded unknown bytes; no native execution')
if __name__=='__main__':main()
