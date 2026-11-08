"""Static ordinary-entry evidence; archived published-head comparison, no network."""
import collections
import gzip
import hashlib
import json
from pathlib import Path
import subprocess
import sys

HERE = Path(__file__).resolve().parent

def main(repo):
    manifest = json.loads((HERE / 'inputs.json').read_text())
    def read(commit, path):
        return subprocess.check_output(['git', '-C', repo, 'show', commit + ':' + path])
    raw = {p:read(manifest['baseline'],p) for p in manifest['files']}
    checks = {'sha256:'+p:hashlib.sha256(v).hexdigest()==manifest['files'][p] for p,v in raw.items()}
    def has(path, text):
        checks[text] = text in raw[path].decode('utf-8-sig')
    has('client/Business/BusinessMain.cs', 'AddChild(new NewConfiguredWorldMain()); return;')
    has('client/Business/New_ConfiguredWorldMain.SourceHud.cs', 'equipped-skill wire is absent')
    has('client/UI/NewConfiguredSourceHudView.cs', 'button.Disabled=true;')
    has('client/Business/New_ConfiguredWorldMain.BasicAttack.cs', '没有技能学习、装备授予或原版公式。')
    has('client/Business/New_ConfiguredWorldMain.BasicAttack.cs', 'AttackAll31Monster(entity);')
    has('server-business/Online/New_ConfiguredWorldHost.cs', 'result=all31.Attack(request)')
    has('server-business/Online/New_ConfiguredManualLevelCombatSession.cs', 'core.AttackAtRuntimePose(owner,intent,r.RuntimePoseRevision!.Value)')
    has('server-business/All31Combat/core/TrainingDamagePolicy.cs', 'NewOrdinarySourceDamagePolicy.Resolve(rootHash,target,weapon)')
    has('server-business/All31Combat/core/SourceDamagePolicy.cs', 'PhysicalDamageResolver.Resolve(input,')
    has('server-business/All31Combat/core/SourceDamagePolicy.cs', 'NEW-hit100-dodge1-coefficients10-10-cap5-95;')
    has('server-business/All31Combat/core/SourceDamagePolicy.cs', 'not-original-full-actor-or-dual-sampler;no-native-RNG-claim')
    has('server-business/Online/ActiveSkills/SourceSkillConfiguration.cs', 'configuration.Coverage = coverage;')
    has('server-business/Online/Jianxia2.BusinessHost.csproj', 'LogicalName="SourceSkills.ConfigurationCoverage"')
    has('docs/original-skill-journal/README.md', 'F5 and the skill HUD entry still open the existing crafting panel.')
    wire = raw['shared/New_ConfiguredAll31CombatProtocol.cs'].decode()
    record = wire.split('public sealed record NewConfiguredAll31Attack(',1)[1].split('public sealed record NewConfiguredAll31AttackResult',1)[0]
    checks['attack_record_has_no_skill_id_level'] = all(x not in record for x in ['SkillId','SkillLevel'])
    checks['attack_record_has_scoped_target'] = all(x in record for x in ['MapEpoch','WorldRevision','EntityId','Generation','TargetRevision','RuntimePoseRevision'])
    data = json.loads(gzip.decompress(raw['config/skill-configuration/all-source-skills.v1.json.gz']))
    checks['config_is_not_admission'] = data['authority']=='source-config-coverage-only-not-runtime-admission' and data['runtimeAdmissionChanged'] is False
    checks['config_2895_rows'] = len(data['skills']) == data['coverage']['masterRows'] == 2895
    snapshot = json.loads((HERE/'published-heads.json').read_text())
    groups = collections.defaultdict(list)
    for item in snapshot['heads']:
        # Only tree entries for five explicit paths; no excluded branch content.
        tree = subprocess.check_output(['git','-C',repo,'ls-tree',item['commit'],'--',*snapshot['paths']]).decode()
        groups[tree].append(item['ref'])
    baseline_tree = subprocess.check_output(['git','-C',repo,'ls-tree',manifest['baseline'],'--',*snapshot['paths']]).decode()
    checks['archived_heads_same_or_absent'] = set(groups) == {'',baseline_tree}
    output = dict(kind='static_entry_and_configuration_audit_not_gameplay_test', baseline=manifest['baseline'], passed=all(checks.values()), checks=checks,
        skill_configuration_coverage=data['coverage'], source_provenance=data['source'], execution_scope=data['executionScope'],
        published_snapshot=dict(scanned_heads=len(snapshot['heads']),excluded=len(snapshot['excluded_without_reading']),paths=snapshot['paths'],same_as_main=len(groups[baseline_tree]),absent=len(groups['']),other=len(snapshot['heads'])-len(groups[baseline_tree])-len(groups['']),limit='Exact paths only; other entry modes, files, unpushed work and later publications are outside this scan.'))
    print(json.dumps(output,ensure_ascii=False,indent=2))
    return 0 if output['passed'] else 1

if __name__=='__main__':
    sys.exit(main(sys.argv[1]))
