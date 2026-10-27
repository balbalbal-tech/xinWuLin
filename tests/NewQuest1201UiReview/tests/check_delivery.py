from pathlib import Path
import hashlib,json
D=Path(__file__).resolve().parents[1]; W=D.parent
s=(D/'overlay/scripts/Start-ConfiguredWorld.ps1').read_text();base=(D/'launcher-base.ps1').read_text();c=(W/'new-world-quest1201-host-20261026/overlay/client/Business/New_ConfiguredQuest1201Client.cs').read_text();m=(W/'new-world-quest1201-host-20261026/overlay/client/Business/New_ConfiguredWorldMain.cs').read_text();h=(W/'new-world-quest1201-host-20261026/overlay/server-business/Online/New_ConfiguredQuest1201Session.cs').read_text();checks=[]
def ck(n,v):
 assert v,n
 checks.append(n)
ck('Quest switch is opt-in', '[switch]$Quest1201' in s and '$Quest1201 =' not in s)
ck('native-only incompatible before file access',s.index('if ($Quest1201 -and $NativeOnly)')<s.index('Test-Path'))
ck('default readonly save unchanged', "else { 'runtime/new-configured-world-road168-170-v1-save' }" in s)
ck('native-only save unchanged',"elseif ($NativeOnly) { 'runtime/new-configured-world-v1-save' }" in s)
ck('quest separate fresh save',"if ($Quest1201) { 'runtime/new-world-quest1201-fresh-v1-save' }" in s)
ck('same single quest argument array both ends',s.count('$QuestArguments = @(')==2 and '$arguments += $QuestArguments' in s and '@QuestArguments\nexit $LASTEXITCODE' in s)
ck('explicit pinned mode policy',"'--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',$QuestPolicy" in s)
ck('quest token separate',"if ($Quest1201) { 'quest1201.access-token' } else { 'new-configured-world.access-token' }" in s)
ck('both NPC source flags preserved',s.count('--configured-world-npc-source')==2)
ck('native29/default31 count accurate','$IntegratedMaps = if ($NativeOnly) { 29 } else { 31 }' in s)
ck('no destructive operations',all(x not in s for x in ['Remove-Item','Move-Item','Set-Content','WriteAllText','Delete(']))
ck('original Godot lookup/build unchanged',s[s.index('# Read only'):s.index('& $Godot --path')]==base[base.index('# Read only'):base.index('& $Godot --path')])
ck('temporary commit bound explicit','MaximumCommitCount=4096' in s and 'world position saves consume the same budget' in s and 'At exhaustion writes are denied' in s)
ck('Windows execution limit explicit','Windows execution NOT_RUN' in s)
ck('current snapshot receipt, not historical receipt', 'var last=s.Quest.Receipts.LastOrDefault();' in h)
ck('invalid Ack delivery tombstone retained','Keep deliveryRequest tombstone' in h)
ck('strict pending request correlation','value.RequestId!=issued.RequestId' in c)
ck('pending invalidation before close','pending=null;lastIssued=null;scope=null;snapshot=null;' in c)
ck('close sends bounded cancellation','CancelThroughRequestId=old.RequestId' in c)
ck('stale readonly response cannot cancel quest','if(npcClient.Pending is null&&npcClient.Menu is null)CloseReadOnlyNpc()' in m)
ck('M world map invalidates quest','CloseNpc();worldMap.Toggle();GetViewport().SetInputAsHandled();' in m)
ck('move and travel invalidate','private void Move' in m and 'private void SelectPortal' in m and m.count('CloseNpc();')>=8)
ck('authenticated join reset wired','questClient.ResetSession();' in m[m.index('case NewConfiguredWorldContract.JoinResult:'):m.index('case NewConfiguredWorldContract.State:')])
ck('reset preserves monotonic request sequence','sequence=0' not in c and 'sequence = 0' not in c)
ck('reset closes without sending prior session cancel','Invalidate(false)' in c[c.index('public void ResetSession'):c.index('public void ResetSession')+400])
ck('receipt scope consistency checks','snap.Receipt is not{PersistenceAcknowledged:true}' in c and 'snap.Receipt.Action!=expected' in c)
ck('execution mode guarded','options?.QuestPolicy is not null&&key is' in m)
r={'status':'PASS','checks':checks,'count':len(checks),'scope':'source-static only; pure-model tests separate; actual Godot and Windows NOT_RUN by this reviewer','sha256':{str(p.relative_to(W)):hashlib.sha256(p.read_bytes()).hexdigest() for p in [D/'overlay/scripts/Start-ConfiguredWorld.ps1',W/'new-world-quest1201-host-20261026/overlay/client/Business/New_ConfiguredQuest1201Client.cs',W/'new-world-quest1201-host-20261026/overlay/client/Business/New_ConfiguredWorldMain.cs',W/'new-world-quest1201-host-20261026/overlay/server-business/Online/New_ConfiguredQuest1201Session.cs']}}
(D/'static-review.json').write_text(json.dumps(r,ensure_ascii=False,indent=2)+'\n');print(len(checks),'PASS')
