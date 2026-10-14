from pathlib import Path
import subprocess,json,hashlib,os
r=Path(__file__).resolve().parent;p=r/'source/server/GS/PlayerPreCheckerSegments/Recovered_PlayerPreCheckerSegments.cs';original=p.read_bytes()
mutations=[
 ('daily-wrong-offset','context.RegionTimeSeconds - 0xb6d0L','context.RegionTimeSeconds - 0xb6d1L','daily exact negative multiple reaches boundary'),
 ('daily-unsigned-link','Signed32(At(p, 0x2fc)) >= 0','memory.Read32(At(p, 0x2fc)) != 0','daily negative guard preserves latch'),
 ('daily-cache-link','int link = Signed32(At(p, 0x2fc)); // second read BEFORE GF GOT','int link = 7; // MUTATION loses fresh second read','daily second link precedes function GOT'),
 ('daily-GF-first','int link = Signed32(At(p, 0x2fc)); // second read BEFORE GF GOT\n            ulong sourceThis = Functions();','ulong sourceThis = Functions();\n            int link = Signed32(At(p, 0x2fc));','daily second link precedes function GOT'),
 ('daily-clear-before-call','calls.Call64f77a(sourceThis, link, 0x22, 0);\n            memory.Write8(At(p, 0xbc), 0);','memory.Write8(At(p, 0xbc), 0);\n            calls.Call64f77a(sourceThis, link, 0x22, 0);','daily call failure preserves latch and counter'),
 ('daily-cache-global','uint next = unchecked(memory.Read32(At(Global(), 0x172ce0)) + 1);\n            memory.Write32(At(Global(), 0x172ce0), next);','ulong g = Global();\n            uint next = unchecked(memory.Read32(At(g, 0x172ce0)) + 1);\n            memory.Write32(At(g, 0x172ce0), next);','daily counter reads and writes fresh global aliases'),
 ('prefix-reload-local','if (value == 0) _ = tasks.SetSaveVal7e6212(Task(p), 0x33a, 0, 1, 0);','if (tasks.GetSaveVal7e61e2(Task(p), 0x339) == 0) _ = tasks.SetSaveVal7e6212(Task(p), 0x33a, 0, 1, 0);','local zero survives callback rewriting339'),
 ('prefix-zero-return-exit','_ = tasks.SetSaveVal7e6212(Task(p), 0x339, value, 1, 0);','if (tasks.SetSaveVal7e6212(Task(p), 0x339, value, 1, 0) == 0) return;','local zero after denied339 still resets33a'),
 ('prefix-decrement-checked','value = unchecked(value - 1);','value = checked(value - 1);','decrement339 wraps int minimum'),
 ('workA-GF-first','int raw = Signed32(At(Global(), 0x24)); // raw -> link -> GF\n            int link = Signed32(At(p, 0x2fc));\n            ulong sourceThis = Functions();','ulong sourceThis = Functions();\n            int raw = Signed32(At(Global(), 0x24));\n            int link = Signed32(At(p, 0x2fc));','WorkA raw link function argument preparation order'),
 ('workA-early-flag-exit','queue.Run4e72c0(p, queueBudget);','queue.Run4e72c0(p, queueBudget);\n        if (Flag(p, 0x10)) return;','queue flag10 outer gate waits for manager and timed tail'),
 ('workA-retest-byte','calls.Call4e6ea8(p, context.RegionTimeSeconds); // do not retest byte','if (memory.Read8(At(p, 0x144)) != 0) calls.Call4e6ea8(p, context.RegionTimeSeconds);','WorkA timed first callback does not recheck byte'),
 ('workA-queue-after-chat','queue.Run4e72c0(p, queueBudget);\n        ulong chat = leaves.GetChatController4ba3c7();','ulong chat = leaves.GetChatController4ba3c7();\n        queue.Run4e72c0(p, queueBudget);','WorkA queue manager timed calls preserve source order'),
 ('level-unsigned','unchecked((short)memory.Read16(At(savedNpc, 0xd6))) > 54','memory.Read16(At(savedNpc, 0xd6)) > 54','WorkB level comparison is exact signed16 greater54'),
 ('upper-new-npc','int oldLevel = unchecked((short)memory.Read16(At(savedNpc, 0xd6)));','int oldLevel = unchecked((short)memory.Read16(At(runtime.ResolveNpc4e3452(p), 0xd6)));','saved upper NPC differs from freshly resolved scalar NPC'),
 ('upper-unsigned','int oldLevel = unchecked((short)memory.Read16(At(savedNpc, 0xd6)));','int oldLevel = memory.Read16(At(savedNpc, 0xd6));','saved NPC level is read fresh at upper call'),
 ('upper-wrong-this','ulong sourceThis = At(Global(), 0x28);','ulong sourceThis = Global();','saved upper NPC differs from freshly resolved scalar NPC'),
 ('scalar-zero-exit','int scalar = runtime.Scalar4e4864(p);','int scalar = runtime.Scalar4e4864(p);\n            if (scalar == 0) return;','scalar zero still stores and clamps existing counter'),
 ('cancel-factor100','int increment = product / 100;','int increment = unchecked(scalar * (Signed32(At(p, 0x92a98)) + 1));','factor multiplication wraps before signed division100'),
 ('factor-checked','int factor = unchecked((Signed32(At(p, 0x92a98)) + 1) * 100);','int factor = checked((Signed32(At(p, 0x92a98)) + 1) * 100);','factor plus1 wraps before multiply100'),
 ('clamp-stale-read','int fresh = Signed32(At(p, 0x92a90));','int fresh = unchecked(prior + increment);','clamp uses fresh post store read'),
 ('lower-clamp','unchecked((uint)(prior + increment))','unchecked((uint)Math.Max(0, unchecked(prior + increment)))','counter addition wraps with no lower clamp'),
 ('date-late-old-read','int oldDate = tasks.GetSaveVal7e61e2(Task(p), 0xa26);\n            ulong tm = date.Localtime44b868(context.RegionTimeSeconds);','ulong tm = date.Localtime44b868(context.RegionTimeSeconds);\n            int oldDate = tasks.GetSaveVal7e61e2(Task(p), 0xa26);','date old task is captured before localtime callback'),
 ('date-month-first','int day = Signed32(At(tm, 0xc));\n            int month = unchecked(Signed32(At(tm, 0x10)) + 1);','int month = unchecked(Signed32(At(tm, 0x10)) + 1);\n            int day = Signed32(At(tm, 0xc));','date exact calls and day month year read order'),
 ('date-buffer-eight','stackalloc byte[9]','stackalloc byte[8]','date exact calls and day month year read order'),
 ('date-wrong-format','public const ulong DateFormatAddress = 0x136351d;','public const ulong DateFormatAddress = 0x136351e;','date exact calls and day month year read order'),
 ('date-unsigned-compare','if (currentDate > oldDate)','if (unchecked((uint)currentDate) > unchecked((uint)oldDate))','date positive advances over signed negative old value'),
 ('date-first-zero-exit','_ = tasks.SetSaveVal7e6212(Task(p), 0xa26, currentDate, 1, 0);','if (tasks.SetSaveVal7e6212(Task(p), 0xa26, currentDate, 1, 0) == 0) return;','date first setter normal zero still runs second and notify'),
 ('final-wrong-cadence','if (Frame() % 90 == 0 && !Flag(p, 0x8000))','if (Frame() % 91 == 0 && !Flag(p, 0x8000))','final cadence reads fresh frame after date'),
 ('final-fresh-task-value','memory.Write32(At(p, 0x683c), unchecked((uint)value));','memory.Write32(At(p, 0x683c), unchecked((uint)tasks.GetSaveVal7e61e2(Task(p), 0xa25)));','final field uses captured value after task callback changes'),
 ('outer-resolver-positive-guard','ulong pool = memory.Read64(At(Global(), 0x12a9e8));\n        return runtime.PoolPointer4bb42e(pool, index);','if (index <= 0) return 0;\n        ulong pool = memory.Read64(At(Global(), 0x12a9e8));\n        return runtime.PoolPointer4bb42e(pool, index);','outer NPC pool index0 is valid'),
 ('adapter-skip-save','saves.Run51ec10(At(Player(context, true), 0x47120)); break;','_ = Player(context, true); break;','ordinary save callback uses actual persistent queue'),
]
# Every expected failure is an independently asserted semantic requirement.
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(r/'dotnet-home'),NUGET_PACKAGES=str(r/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
d='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet';results=[]
try:
 for name,before,after,failure in mutations:
  source=original.decode();assert source.count(before)==1,(name,source.count(before));p.write_text(source.replace(before,after))
  with (r/f'logs/negative-{name}-build.log').open('w') as f:
   build=subprocess.run([d,'build','source/tests/GsPlayerPreCheckerSegments/GsPlayerPreCheckerSegments.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  assert build==0,(name,'build failed')
  dll=r/'source/tests/GsPlayerPreCheckerSegments/bin/Debug/net8.0/GsPlayerPreCheckerSegments.dll';module=dll.parent/'GsFoundation.PlayerPreCheckerSegments.dll'
  with (r/f'logs/negative-{name}-run.log').open('w') as f:code=subprocess.run([d,str(dll)],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code==1 and f'FAIL {failure}:' in log,(name,code,log)
  results.append({'mutation':name,'buildExit':build,'runExit':code,'expectedFailure':failure,'sourceSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'testDllSha256':hashlib.sha256(dll.read_bytes()).hexdigest(),'mutatedModuleDllSha256':hashlib.sha256(module.read_bytes()).hexdigest()})
  (r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n')
  print('KILLED',name,flush=True)
finally:p.write_bytes(original)
(r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print('killed',len(results),'mutations; original source restored')
