#!/usr/bin/env python3
"""Source/asset assertions only. Does not compile or execute the C# client."""
from pathlib import Path
import hashlib,json,sys
root=Path(__file__).resolve().parents[2]
base=root.parent/'candidate-ordinary-combat-20261008'
checks=[]
def check(value,name):
    if not value: raise AssertionError(name)
    checks.append(name)
def source(path): return (root/path).read_text()
def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
view=source('client/Business/AdventureView.ActiveSkill.cs')
novice=source('client/Business/NoviceHuntingView.cs')
main=source('client/Business/BusinessMain.OrdinaryCombat.cs')
envelope=source('client/Business/ActiveSkillEnvelope.cs')
check('_activeSkillBorrowsRabbit?LuohanImpactPlacement.ForRabbit():LuohanImpactPlacement.FromProject()' in view,'borrowed rabbit selects separately reviewed NEW rabbit placement')
placement=json.loads(source('client/SkillVisual/Presentation/luohan-rabbit-impact-placement-v1.json'))
check(placement['Id']=='new-monster10025-hit-anchor-v1' and placement['Model']=='res://assets/characters/monster_10025.gltf' and placement['Socket']=='$hit/0' and placement['RootTranslation']==[-0.7100001,-0.37,0.050000012],'NEW rabbit-only root placement preserves original source socket')
check('target.IsAncestorOf(socket)' in source('client/SkillVisual/LuohanImpactPlacement.cs') and 'RabbitProjectionUp' in source('client/SkillVisual/LuohanImpactPlacement.cs'),'NEW placement guards real actor socket scale and projection')
clear=view.split('internal void ClearActiveSkill()',1)[1]
check('ReleaseScene(_activeSkillPracticeMonster)' in clear and 'ReleaseScene(_activeSkillMonster)' not in view,'skill retirement frees only its owned practice actor')
check('if(_activeSkillBorrowsRabbit)ClearActiveSkill();' in novice and 'foreach(var target in _rabbitTargets.Values)ReleaseScene(target.Actor)' in novice,'novice view detaches loan then owns rabbit destruction')
check('borrowed=shown.Actor' in view and 'shown.Actor.EntityId!=ActiveSkillEnvelope.RenderId(target)' in view,'binding reuses exact existing novice actor')
check('910000+r.LocalId' in envelope,'authority to rendering ID mapping stays explicit')
check('Admission279Revision' in envelope and 'Kind:"owned-novice-rabbit"' in envelope and 'GsMap:100,ClientMap:10025' in envelope,'typed scope names owner admission and map')
check('current.NextCastSequence==_ordinaryPressedSequence' in main and 'current.PlayerRevision==_ordinaryPressedPlayerRevision' in main and '?.Revision==_ordinaryPressedTargetRevision' in main,'gesture freezes cast and canonical target revisions')
check('!_ordinaryRepeatedDown&&!mouse.DoubleClick' in main and 'current.PendingCastId.Length==0' in main,'repeated-down double-click and pending-cast input gates exist')
check('AttackNoviceHuntingTarget(pressed.LocalId);' in main and 'else if(_adventure.PrepareActiveSkill(current,pressed))' in main,'basic and selection are mutually exclusive gesture branches')
check('RabbitStatusOnlyAdvance' in envelope and 'a.Kind=="FetterApplied"' in envelope,'status-only revision advance requires prior matching application')
check('_rabbitSkillHandoff=new(' in source('client/Business/BusinessMain.NoviceHunting.cs') and 'acknowledged.AfterRevision==state.PlayerRevision' in main,'reply-first basic revision handoff is present')
check('else if(state.Saved||_ordinaryRabbitSelection is null)' in source('client/Business/BusinessMain.ActiveSkills.cs'),'rabbit live receipt effects are durable-only while practice remains compatible')
check('RecoveryMatches(recovery,pending.Character' in source('client/Business/BusinessMain.NoviceHunting.cs') and 'ConnectionLost("普通攻击的保存结果待核对' in source('client/Business/BusinessMain.NoviceHunting.cs'),'matched uncertain basic outcome retires whole connection without retry')
check('parsed.RequestOpcode!=NoviceHuntingOp.Attack' in source('client/Business/NoviceHuntingEnvelope.cs') and 'parsed.Saved||parsed.State is not null||parsed.Code!=RecoveryCode' in source('client/Business/NoviceHuntingEnvelope.cs'),'exceptional recovery envelope cannot assert saved HP')
check('shown.Actor.ReconcileActiveSkillLife(true)' in novice,'historical rabbit death reconciles terminal pose')
for rel,expected in [
 ('client/assets/characters/monster_10025.gltf','36a4fb4549ffee5ca39a829c7b0b1de9e350b861a91230113dbe9ee714eb9f13'),
 ('client/assets/characters/monster_10025.bin','d11412d293de69666a503e9b932bc18f448ca0512252c25573b7c3901c5efd04'),
 ('client/assets/characters/textures/9e62509d28bf11aa.png','9e62509d28bf11aa3139b82a0aee405b12a26f3cdcea9a4ffb6cd8bca5ac821b')]:
 check(sha(root/rel)==expected and sha(base/rel)==expected,'original rabbit asset bytes unchanged: '+rel)
gltf=json.loads(source('client/assets/characters/monster_10025.gltf'));nodes=gltf['nodes'];hits=[n for n in nodes if n.get('name')=='$hit']
check(len(hits)==1,'exact original rabbit hit parent exists')
anchors=[nodes[i] for i in hits[0].get('children',[]) if nodes[i].get('name')=='0']
check(len(anchors)==1 and anchors[0].get('translation')==[0.0,0.0076,-0.0255] and anchors[0].get('scale',[1,1,1])==[1,1,1],'original rabbit hit0 local translation and scale unchanged')
expected_changed={
 'client/Business/ActiveSkillEnvelope.cs','client/Business/ActiveSkillEventReceipts.cs','client/Business/AdventureView.ActiveSkill.cs',
 'client/Business/NoviceHuntingView.cs','client/Business/NoviceHuntingEnvelope.cs','client/Business/BusinessMain.ActiveSkills.cs',
 'client/Business/BusinessMain.OrdinaryCombat.cs','client/Business/BusinessMain.NoviceHunting.cs','client/UI/GameUi.OrdinaryCombat.cs','client/SkillVisual/LuohanImpactPlacement.cs','client/SkillVisual/LuohanMeshImpact.cs'}
changed={str(f.relative_to(root)) for f in (root/'client').rglob('*.cs') if 'QA' not in f.relative_to(root).parts and (not (base/f.relative_to(root)).exists() or sha(f)!=sha(base/f.relative_to(root)))}
check(changed==expected_changed,'exact disjoint eleven production client source files including NEW placement')
result={'passed':True,'checkCount':len(checks),'checks':checks,'scope':'Static source/asset assertions only. C# compilation, host wire execution, Godot and native visuals were not run by this check.',
 'changedProductionFiles':[{'path':r,'baselineSha256':sha(base/r),'candidateSha256':sha(root/r)} for r in sorted(changed)]}
path=Path(sys.argv[1]) if len(sys.argv)>1 else Path(__file__).with_name('static-report.json')
path.write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n')
print('LIVE_RABBIT_CLIENT_STATIC_PASS',len(checks))
