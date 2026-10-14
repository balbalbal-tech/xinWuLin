"""One intentional source mutation per serial Debug build; restore before final builds."""
from pathlib import Path
import hashlib, json, os, subprocess
R=Path(__file__).resolve().parent
P=R/'source/server/GS/PlayerLocalQueueConsumer/Recovered_PlayerLocalQueueConsumer.cs'
original=P.read_bytes()
mutations=[
 ('unsigned-gate','if (unchecked((int)(now - prior)) <= 29)','if (unchecked(now - prior) <= 29u)','signed low32 gate 80000000-00000000'),
 ('strict29-gate','<= 29) return;','< 29) return;','entry flag40 gate at exact29 retains node'),
 ('eager-entry-flags','Flag4d49b8(player, 0x10) || Flag4d49b8(player, 0x40)','Flag4d49b8(player, 0x10) | Flag4d49b8(player, 0x40)','entry flag10 short-circuits flag40, even empty'),
 ('wrong-tag3-queue','AttemptDistinctQueue(playerIndex, 0x130af0)','AttemptDistinctQueue(playerIndex, 0x130ac0)','tag3 exact NPC routing and effects order'),
 ('npc-pool-for-player','checked(Global() + 0x12a9e0)','checked(Global() + 0x12a9e8)','tag1 exact NPC routing and effects order'),
 ('skip-remove-unlink','node.Recovered_UnlinkAt4f2344(); // 4e7525','/* omitted unlink */ // 4e7525','tag0 unlinks before fresh signed index, ignores normal failure'),
 ('counter-before-first','node = First(player);\n            uint fresh = RawGlobal24();','uint fresh = RawGlobal24();\n            node = First(player);','fresh First capture occurs before timestamp memory callbacks'),
 ('saved-next-instead-of-first','node = First(player);\n            uint fresh = RawGlobal24();','node = node.Recovered_NextAt4f230c();\n            uint fresh = RawGlobal24();','callback reorder uses fresh head, no saved Next or snapshot'),
 ('cached-entry-gate-per-iteration','int tag = Tag(node); // Fresh dispatch','if (completed > 0 && Flag4d49b8(player, 0x10)) return;\n            int tag = Tag(node); // Fresh dispatch','entry gate never repeats after effects set flag10'),
 ('refetch-saved-npc','boundaries.SetNpcFlag5a9398(savedNpc, 0x200, 1);','boundaries.SetNpcFlag5a9398(boundaries.ResolveNpc4bb42e(npcPool, npcIndex), 0x200, 1);','tag1 preserves saved NPC and original Player across pool mutation'),
 ('swap-sideeffects','boundaries.SetNpcFlag5a9398(savedNpc, 0x200, 1);\n                            boundaries.SetPlayerFlag4dcea8(player, 0x10, 1);','boundaries.SetPlayerFlag4dcea8(player, 0x10, 1);\n                            boundaries.SetNpcFlag5a9398(savedNpc, 0x200, 1);','tag1 exact NPC routing and effects order'),
 ('unknown-unlink','throw new New_UnsupportedPlayerEventException(tag, payloads.Address(node));','node.Recovered_UnlinkAt4f2344();\n                    throw new New_UnsupportedPlayerEventException(tag, payloads.Address(node));','NEW unsupported tag -1 retains node without First or timestamp'),
 ('budget-one-extra','if (completed == newIterationBudget)','if (completed > newIterationBudget)','same node reinsertion is visible and NEW explicit budget preserves prefix'),
 ('permit-list-replacement','if (!ReferenceEquals(list, objects.List(address)))','if (false && !ReferenceEquals(list, objects.List(address)))','stable queue identity replacement is NEW binding error after committed prefix'),
]
env=dict(os.environ,DOTNET_CLI_HOME=str(R/'dotnet-home'),NUGET_PACKAGES=str(R/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true')
D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
results=[]
try:
 for name,before,after,expected in mutations:
    text=original.decode(); assert text.count(before)==1,(name,text.count(before))
    P.write_text(text.replace(before,after))
    with (R/f'logs/negative-{name}-build.log').open('w') as out:
        build=subprocess.run([D,'build','source/tests/GsPlayerLocalQueueConsumer/GsPlayerLocalQueueConsumer.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT)
    assert build.returncode==0,(name,'mutation must compile')
    with (R/f'logs/negative-{name}-run.log').open('w') as out:
        run=subprocess.run([D,'source/tests/GsPlayerLocalQueueConsumer/bin/Debug/net8.0/GsPlayerLocalQueueConsumer.dll'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT,timeout=30)
    log=(R/f'logs/negative-{name}-run.log').read_text()
    assert run.returncode==1 and 'FAIL '+expected+':' in log,(name,run.returncode,log)
    results.append(dict(mutation=name,buildExit=build.returncode,runExit=run.returncode,requiredFailure=expected,mutatedSha256=hashlib.sha256(P.read_bytes()).hexdigest(),failedTests=[x for x in log.splitlines() if x.startswith('FAIL ')]))
    print('REJECTED',name,flush=True)
finally:
 P.write_bytes(original)
 with (R/'logs/negative-shutdown.log').open('w') as out:
    subprocess.run([D,'build-server','shutdown'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT)
 assert P.read_bytes()==original
(R/'logs/negatives.json').write_text(json.dumps({'originalSha256':hashlib.sha256(original).hexdigest(),'restoredSourceMatches':True,'mutations':results},indent=2)+'\n')
print('PASS',len(results),'negative controls; original source restored')
