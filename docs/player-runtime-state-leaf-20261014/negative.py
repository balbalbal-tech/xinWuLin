from pathlib import Path
import subprocess,json,hashlib,os
r=Path(__file__).resolve().parent;p=r/'source/server/GS/PlayerRuntimeStateLeaf/Recovered_PlayerRuntimeStateLeaf.cs';original=p.read_bytes()
mutations=[
 ('reject-pool-zero','if(index<0)return 0;','if(index<=0)return 0;','pool slot0 is a real eligible entry'),
 ('unsigned-count','int count=Signed32(checked(pool+8));','long count=memory.Read32(checked(pool+8));','pool signed negative count rejects without table read'),
 ('inclusive-pool-bound','if(count<=index)return 0;','if(count<index)return 0;','pool index equal count is excluded'),
 ('pool-stride4','checked(table+(ulong)index*8)','checked(table+(ulong)index*4)','pool positive index uses8 byte stride without membership checks'),
 ('null-table-shortcut','return memory.Read64(checked(table+(ulong)index*8));','if(table==0)return 0;\n        return memory.Read64(checked(table+(ulong)index*8));','zero table adds no null guard before actual pointer read'),
 ('cache-first-index','if(Signed32(checked(player+0x178))<=0)return 0;\n        int index=Signed32(checked(player+0x178));','int index=Signed32(checked(player+0x178));\n        if(index<=0)return 0;','resolver uses fresh second positive index instead of first'),
 ('second-index-early-guard','ulong pool=memory.Read64(checked(Global()+0x12a9e8));','if(index<=0)return 0;\n        ulong pool=memory.Read64(checked(Global()+0x12a9e8));','resolver second negative index still reads global and pool pointer'),
 ('mask-bit-index','HasMask4d48e2(npc,0x8)','HasMask4d48e2(npc,0x100)','scalar mask0x8 skips both coefficients and level'),
 ('noncanonical-mask','=>(memory.Read32(checked(npc+0x1448))&mask)!=0?1:0;','=>unchecked((int)(memory.Read32(checked(npc+0x1448))&mask));','flag mask helper returns canonical0 and1'),
 ('skip-zero-mask-read','=>(memory.Read32(checked(npc+0x1448))&mask)!=0?1:0;','=>mask==0?0:((memory.Read32(checked(npc+0x1448))&mask)!=0?1:0);','zero mask still performs flags DWORD read'),
 ('cache-coefficient-global','int basis=Signed32(checked(Global()+0x126f54));\n        int scale=Signed32(checked(Global()+0x126f58));','ulong capturedGlobal=Global();\n        int basis=Signed32(checked(capturedGlobal+0x126f54));\n        int scale=Signed32(checked(capturedGlobal+0x126f58));','scalar exact trace retains two fresh coefficient globals and WORD level'),
 ('scale-before-base','int basis=Signed32(checked(Global()+0x126f54));\n        int scale=Signed32(checked(Global()+0x126f58));','int scale=Signed32(checked(Global()+0x126f58));\n        int basis=Signed32(checked(Global()+0x126f54));','scalar exact trace retains two fresh coefficient globals and WORD level'),
 ('unsigned-level','short level=unchecked((short)memory.Read16(checked(npc+0xd6)));','int level=memory.Read16(checked(npc+0xd6));','scalar negative division boundaries preserve signed16'),
 ('wide-level-read','memory.Read16(checked(npc+0xd6))','memory.Read32(checked(npc+0xd6))','scalar exact trace retains two fresh coefficient globals and WORD level'),
 ('reresolve-level-npc','memory.Read16(checked(npc+0xd6))','memory.Read16(checked(ResolveNpc4e3452(player)+0xd6))','scalar retains resolved NPC without a third Player index read'),
 ('negative-floor','(level/5)*scale','((int)Math.Floor(level/5.0))*scale','scalar negative small levels truncate toward zero'),
 ('checked-scalar','return unchecked(basis+(level/5)*scale);','return checked(basis+(level/5)*scale);','scalar multiplication and addition wrap32 without clamp'),
 ('clamp-scalar','return unchecked(basis+(level/5)*scale);','return Math.Max(0,unchecked(basis+(level/5)*scale));','scalar multiplication and addition wrap32 without clamp'),
]
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(r/'dotnet-home'),NUGET_PACKAGES=str(r/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
d='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet';results=[]
try:
 for name,before,after,failure in mutations:
  source=original.decode();assert source.count(before)==1,(name,source.count(before));p.write_text(source.replace(before,after))
  with (r/f'logs/negative-{name}-build.log').open('w') as f:
   build=subprocess.run([d,'build','source/tests/GsPlayerRuntimeStateLeaf/GsPlayerRuntimeStateLeaf.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  assert build==0,(name,'build failed')
  dll=r/'source/tests/GsPlayerRuntimeStateLeaf/bin/Debug/net8.0/GsPlayerRuntimeStateLeaf.dll';module=dll.parent/'GsFoundation.PlayerRuntimeStateLeaf.dll'
  with (r/f'logs/negative-{name}-run.log').open('w') as f:code=subprocess.run([d,str(dll)],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code!=0 and f'FAIL {failure}:' in log,(name,code,log)
  results.append({'mutation':name,'buildExit':build,'runExit':code,'expectedFailure':failure,'sourceSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'testDllSha256':hashlib.sha256(dll.read_bytes()).hexdigest(),'mutatedModuleDllSha256':hashlib.sha256(module.read_bytes()).hexdigest()})
  print('KILLED',name,flush=True)
finally:p.write_bytes(original)
(r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print('killed',len(results),'mutations; original source restored')
