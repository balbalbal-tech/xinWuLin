#!/usr/bin/env python3
"""Independent read-only local-Roslyn/source/PE-body/dependency identity check."""
import pathlib,sys,json,hashlib,shlex,re,importlib.util
P=pathlib.Path(__file__).resolve().parent;R=P.parent;C=R/'gs-inplace-callers-candidate-20261013';L=C/'local-build/logs'
sys.path.insert(0,str(R/'gs-byte-count-helper-review-20261013'))
from pe_methods import read_assembly

def sha(b):return hashlib.sha256(b).hexdigest()
def check(d):
 p=pathlib.Path(d['path']);p=p if p.is_absolute() else R/p;b=p.read_bytes();assert len(b)==d['bytes'] and sha(b)==d['sha256'],str(p);return p

def verify_body(m,d):
 # Independent ECMA-335 encoding constants. Token text resolves in the audited
 # deterministic reflection dumper; raw token bytes are bound by method-body SHA.
 codes={'call':0x28,'callvirt':0x6f,'ret':0x2a,'br.s':0x2b,'brfalse.s':0x2c,'brtrue.s':0x2d,'beq.s':0x2e,'bge.s':0x2f,'bgt.s':0x30,'ble.s':0x31,'blt.s':0x32,'bne.un.s':0x33,'br':0x38,'beq':0x3b,'switch':0x45,'ldind.u1':0x47,'ldind.u2':0x49,'ldind.i4':0x4a,'stind.i1':0x52,'stind.i4':0x54,'stind.i8':0x55,'add':0x58,'sub':0x59,'div':0x5b,'and':0x5f,'shl':0x62,'shr.un':0x64,'conv.i1':0x67,'conv.i2':0x68,'conv.i8':0x6a,'conv.u8':0x6e,'ldstr':0x72,'newobj':0x73,'throw':0x7a,'ldsfld':0x7e,'stobj':0x81,'conv.ovf.u2.un':0x87,'newarr':0x8d,'stelem.i1':0x9c,'conv.ovf.u2':0xb6,'conv.ovf.u4':0xb8,'conv.ovf.u8':0xba,'ldtoken':0xd0,'conv.u2':0xd1,'conv.u1':0xd2,'add.ovf':0xd6,'add.ovf.un':0xd7,'mul.ovf':0xd8,'mul.ovf.un':0xd9,'sub.ovf':0xda,'ldarg.s':0x0e,'ldarga.s':0x0f,'ldloc.s':0x11,'ldloca.s':0x12,'stloc.s':0x13,'ldc.i4.s':0x1f,'ldc.i4':0x20,'ldc.i8':0x21,'ldnull':0x14,'dup':0x25,'pop':0x26}
 for stem,start,n in [('ldarg.',2,4),('ldloc.',6,4),('stloc.',10,4),('ldc.i4.',0x16,9)]:codes.update({stem+str(i):start+i for i in range(n)})
 sizes={'call':4,'callvirt':4,'ldstr':4,'newobj':4,'stobj':4,'ldsfld':4,'ldtoken':4,'newarr':4,'ldarg.s':1,'ldarga.s':1,'ldloc.s':1,'ldloca.s':1,'stloc.s':1,'ldc.i4.s':1,'ldc.i4':4,'ldc.i8':8}
 b=m['code'];at=0
 for i in d['instructions']:
  assert i['offset']==at,('gap',d['signature'],at,i);op=i['opcode'];val=i['operand']
  if op=='initobj':assert b[at:at+2]==b'\xfe\x15';at+=2;n=4
  else:assert op in codes,op;assert b[at]==codes[op],(op,at,b[at]);at+=1;n=sizes.get(op,0)
  if op=='switch':
   cnt=int.from_bytes(b[at:at+4],'little');end=at+4+4*cnt;assert val==[end+int.from_bytes(b[at+4+4*j:at+8+4*j],'little',signed=True) for j in range(cnt)];at=end;continue
  if op.startswith(('br','beq','bge','bgt','ble','blt','bne')):
   n=1 if op.endswith('.s') else 4;assert val==at+n+int.from_bytes(b[at:at+n],'little',signed=True)
  elif op in ['ldarg.s','ldarga.s','ldloc.s','ldloca.s','stloc.s']:assert val==int.from_bytes(b[at:at+n],'little')
  elif op in ['ldc.i4.s','ldc.i4','ldc.i8']:assert val==int.from_bytes(b[at:at+n],'little',signed=True)
  at+=n
 assert at==len(b),('coverage',at,len(b))

def bind(p, relocated=None):
 d=json.loads(p.read_text());pe=read_assembly(relocated or d['assembly']);assert pe['sha256']==d['assemblySha256'] and pe['mvid']==d['mvid']
 for m in d['methods']:
  name=m['signature'].split('(')[0].split()[-1]
  a=[x for x in pe['methods'] if x['type']==m['type'] and x['name']==name and x['rawIlSha256']==m['rawIlSha256']];assert len(a)==1,(name,len(a));verify_body(a[0],m)
 return d

def norm(method):
 ins=method['instructions'];s=json.dumps(ins,sort_keys=True)
 for name in ['GsInplaceCallers.Candidate','GsInplaceCallers.Baseline','GsByteCountHelpers.Candidate']:
  s=s.replace(name+', Version=','GsVerifiedBinding, Version=')
 return json.loads(s)

try:
 man=json.loads((L/'compile-final.json').read_text());assert man['route']=='Explicit offline Roslyn, not standard csproj/MSBuild build'
 dot=check(man['sdk']);compiler=check(man['compiler']);refsman=check(man['referencesManifest']);sdkfiles=json.loads(refsman.read_text())['files']
 for d in sdkfiles:
  p=R/d['workspacePath'];assert sha(p.read_bytes())==d['sha256'] and p.stat().st_size==d['bytes']
 refs=sorted([str(R/d['workspacePath']) for d in sdkfiles if '/ref/net8.0/' in d['path']]);assert len(refs)==163
 commands=[];sourcepaths=[]
 for cmd in man['commands']:
  rsp=check(cmd['responseFile']);sources=[check(x) for x in cmd['sources']];references=[check(x) for x in cmd['references']];output=check(cmd['output']);sourcepaths+=sources
  assert cmd['command']==[str(dot),'exec',str(compiler),'/noconfig','@'+str(rsp)]
  opts=shlex.split(rsp.read_text())
  for flag in ['/nostdlib+','/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output']:assert flag in opts
  assert [x[11:] for x in opts if x.startswith('/reference:')]==refs+list(map(str,references))
  assert [x for x in opts if x.endswith('.cs')]==list(map(str,sources));assert '/out:'+str(output) in opts
  assert not any(x.startswith(('/analyzer:','/additionalfile:')) for x in opts)
  for source in sources:assert not re.search(r'^\s*#\s*(if|elif|define)\b',source.read_text(),re.M),source
  if references:
   assert len(references)==1 and references[0].name=='GsInplaceCallers.Candidate.dll'
   assert json.loads(output.with_suffix('.runtimeconfig.json').read_text())=={'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}}
  commands.append(dict(output=output.name,sha256=sha(output.read_bytes()),source_count=len(sources)))
 assert len(commands)==9
 dep=json.loads((C/'overlay/docs/gs-inplace-callers-20261013/DEPENDENCIES.json').read_text())
 for d in dep['files']:
  p=R/d['workspacePath'];assert p.stat().st_size==d['bytes'] and sha(p.read_bytes())==d['sha256'],p
 # All 52 preexisting static methods are instruction-identical modulo the two actual assembly identities.
 candidate=bind(L/'candidate.il.json');base=bind(L/'baseline.il.json');helper=bind(R/'gs-byte-count-helpers-candidate-20261013/logs/production-il.json',P/'recovered_helper.production.dll')
 assert helper['assemblySha256']=='61a2d69020acff890341e5ac29c6005f2af11d5b7252c2beed31ecca35939a3a'
 idx={(m['type'],m['signature']):m for m in candidate['methods']}
 old=[]
 for m in base['methods']:
  assert norm(m)==norm(idx[(m['type'],m['signature'])]),m['signature'];old.append(m['type']+'::'+m['signature'])
 assert len(old)==52
 dependencies=[]
 for m in helper['methods']:
  assert norm(m)==norm(idx[(m['type'],m['signature'])]),('helper changed',m['signature']);dependencies.append(m['signature'])
 assert len(dependencies)==20
 new=[m for m in candidate['methods'] if m['type'].endswith('.Recovered_InplaceAttributeCallers')];assert len(new)==11
 calls=[]
 for m in new:
  for i in m['instructions']:
   assert i['opcode'] not in ('stobj','stind.i1','stind.i4','stind.i8','stelem.i1','newarr'),('direct state write or copy',m['signature'],i)
   if i['opcode'] in ('call','callvirt'):
    name=i['operand'];assert not any(x in name for x in ['ToArray','CopyTo','Array.Copy','MemoryMarshal','Int32 ByRef','Slot1AttributeCaller','Slot2AttributeCaller','Slot3AttributeCaller','Slot4AttributeCaller','Slot5AttributeCaller','Slot6AttributeCaller']),name
    if '::Int32 Recovered_Append' in name:
     assert name.endswith('System.Span`1[System.Byte])'),name;calls.append(dict(caller=m['signature'].split('(')[0],target=name))
 assert len(calls)==59,len(calls)
 # SDK manual usings equal the previously actual SDK generated baseline content.
 usings=(C/'local-build/ImplicitUsings.g.cs').read_text().splitlines();sdkbaseline=(R/'gs-byte-count-helpers-candidate-20261013/verification/Baseline/obj/Release/net8.0/GsByteCountHelpers.Baseline.GlobalUsings.g.cs').read_text(encoding='utf-8-sig')
 assert usings==[x.replace('global::','') for x in sdkbaseline.splitlines() if x.startswith('global using')]
 out=dict(result='PASS',route=man['route'],standard_csproj_build_verified=False,framework_ref_files=163,commands=commands,dependency_files=67,legacy_static_methods_identical=52,helper_methods_identical=20,new_methods_pe_bound=11,new_caller_helper_calls=calls,candidate=dict(sha256=candidate['assemblySha256'],mvid=candidate['mvid']),helper=dict(sha256=helper['assemblySha256'],mvid=helper['mvid']),raw_token_resolution='Reviewed deterministic reflection dumper; every offset/opcode/immediate/branch and method byte bound independently from real PE',legacy_methods=old)
 rc=0
except Exception as e:
 import traceback
 out=dict(result='FAIL',error=repr(e),traceback=traceback.format_exc());rc=1
(P/'BUILD_IDENTITY_REVIEW.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps({k:v for k,v in out.items() if k not in ['legacy_methods','new_caller_helper_calls']},indent=2));sys.exit(rc)
