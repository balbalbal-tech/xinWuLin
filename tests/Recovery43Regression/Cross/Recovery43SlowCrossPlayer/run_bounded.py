#!/usr/bin/env python3
"""Source-only until scheduler grant. No state, seed, clock or packet mutation."""
from pathlib import Path
import hashlib, json, os, subprocess, sys

ROOT, MAPS, HOST, CLIENT, NATIVE, OUT, DOTNET = map(Path, sys.argv[1:])
HERE = Path(__file__).resolve().parent
# Budget is explicit: up to three initial natural-lease attempts in independent
# fresh worlds, plus exactly one existing observer's same-lease cast in the
# first trial that creates an actual lease. The latter is never retried.
MAX_INITIAL_TRIALS = 3
EXPECTED_SOURCE = '05cd2b0094b46aa2015a947b49f92e9346ac7837a08a4d8742811989bbf02cd0'
MISS_GATE = 'first natural1069 did not create an eligible lease; this fresh nonrefresh scene is uncovered and will not retry'
HOST_SHA = 'e8a73156e9b2cc67181e11e0f11fd7162b6aa7bf743ff3007015c38ea70d3044'
SHARED_SHA = '1f0a23eb9df87c4a9dd177305726058f13211b385014ad58efffa00e633109a7'

def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def write(p, value): p.write_text(json.dumps(value, ensure_ascii=False, indent=2)+'\n')
def need(value, reason):
    if not value: raise RuntimeError(reason)
def pins():
    need(sha(HOST/'Jianxia2.BusinessHost.dll') == HOST_SHA, 'frozen_host_pin_changed')
    need(sha(HOST/'Jianxia2.Shared.dll') == SHARED_SHA, 'frozen_shared_pin_changed')
def impacts(c):
    return [{ 'ordinal':i['Ordinal'], 'source':i['SourceSkillId'],
        'elapsedMs':i['ElapsedFromAcceptanceMs'], 'frame':i['Impact']['Frame'],
        'targetCreation':i['Impact']['TargetCreation'], 'targetSession':i['Impact']['TargetSessionEpoch'],
        'trace':{k:i['Impact']['Trace'][k] for k in
            ['Outcome','Damage','HpBefore','HpAfter','HitRate','HitDraw','SeedBefore','SeedAfter','DrawCount']},
        'externalDrawCount':i['Impact']['Trace']['PhysicalAttack']['ExternalDrawCount'],
        'externalSeedBefore':i['Impact']['Trace']['PhysicalAttack']['ExternalSeedBefore'],
        'externalSeedAfter':i['Impact']['Trace']['PhysicalAttack']['ExternalSeedAfter'] }
        for i in c['LieyangTwo']['Impacts']]
def all_casts(state):
    return [(character,c) for character,ledger in state['MobileTumoCasts'].items() for c in ledger['Casts']]
def wire_facts(trial):
    paths=sorted(trial.glob('*-wire.safe-derived.jsonl'))
    need(paths, 'actual_wire_missing')
    unique={}
    for path in paths:
        role='B' if path.name=='observer-wire.safe-derived.jsonl' else 'A'
        for line in path.read_text().splitlines():
            if not line.strip(): continue
            x=json.loads(line)
            if x['Opcode'] not in (84,187,188,65535): continue
            need('payloadBase64' in x, 'required_budget_frame_is_not_original_bytes')
            key=(role,x['Upload'],x['Timestamp'],x['Opcode'],x['payloadBase64'])
            unique[key]=x
    requests=[(key[0],x) for key,x in unique.items() if x['Upload'] and x['Opcode']==187]
    payloads=sorted({(role,hashlib.sha256(x['payloadBase64'].encode()).hexdigest()) for role,x in requests})
    return {'capturedFiles':[p.name for p in paths], 'uploaded187IncludingExactReplays':len(requests),
        'uploaded187ByActualConnectionRole':{role:sum(r==role for r,_ in requests) for role in ('A','B')},
        'actual84Count':sum(not x['Upload'] and x['Opcode']==84 for x in unique.values()),
        'uniqueIssued187ByActualConnectionRole':len(payloads),
        'unique187PayloadFingerprints':[{'role':role,'base64Sha256':digest} for role,digest in payloads],
        'response188Count':sum(not x['Upload'] and x['Opcode']==188 for x in unique.values()),
        'fault65535Count':sum(x['Upload'] and x['Opcode']==65535 for x in unique.values())}
def classify_natural_initial_miss(trial, rc):
    need(rc == 134, 'not_expected_explicit_miss_exit')
    need((trial/'failure-wire.safe-derived.jsonl').is_file() and (trial/'observer-wire.safe-derived.jsonl').is_file(), 'both_actual_failure_captures_required')
    failure=(trial/'failure.txt').read_text()
    need(failure.startswith('System.Exception: '+MISS_GATE+'\n'), 'not_exact_initial_miss_failure')
    state=json.loads((trial/'save/business-world.json').read_text())
    casts=all_casts(state)
    need(len(casts)==1, 'not_exactly_one_actual_cast')
    character,c=casts[0]
    need(c['Status']=='resolved' and c['SourceSkillId']==1056 and c['DisplaySkillId']==11931,
         'wrong_resolved_root')
    need(c['DefinitionId']=='gs1056-mobile11931-l1-two-impact-aggregated-slow-recovery-v1', 'wrong_recovery_definition')
    need(c['LieyangSlowPlan']['ChaseEnabledAtAcceptance'] is True and 'LieyangSlowAudit' not in c,
         'wrong_plan_or_existing_slow_audit')
    ii=c['LieyangTwo']['Impacts']; need(len(ii)==2 and [i['SourceSkillId'] for i in ii]==[1056,1069], 'wrong_source_ordinals')
    t=ii[1]['Impact']['Trace']
    need(t['Outcome']=='miss' and t['Damage']==0 and t['HpBefore']==t['HpAfter'] and t['HpAfter']>0,
         'not_live_target_natural_miss')
    need(t['HitDraw']['Passed'] is False and t['HitDraw']['Draw']>=t['HitRate'] and t['DrawCount']==1,
         'not_exact_natural_hit_draw_miss')
    need(t['PhysicalAttack']['ExternalDrawCount']==0 and t['PhysicalAttack']['ExternalSeedBefore']==t['PhysicalAttack']['ExternalSeedAfter'],
         'miss_external_stream_changed')
    qi=state['MobileAggregatedQiRecovery'][character]
    need(qi['OpeningCurrent']==1 and qi['OpeningRevision']==0 and qi['Current']==0 and qi['Revision']==1, 'actual_initial_cost_not_exact_one')
    need(len(qi['Receipts'])==1, 'one_actual_resource_receipt_required')
    receipt=qi['Receipts'][0]
    need(receipt['CurrentBefore']==1 and receipt['CurrentAfter']==0 and receipt['RequestedDelta']==-1 and receipt['AppliedDelta']==-1 and receipt['RevisionBefore']==0 and receipt['RevisionAfter']==1, 'exact_actual_cost_receipt_required')
    need(receipt['Parent']['OperationId']==c['OperationId'] and receipt['Parent']['ParentSequence']==c['Sequence'] and receipt['Parent']['ParentDefinitionId']==c['DefinitionId'], 'cost_receipt_wrong_parent')
    need(c['MpBefore']==c['MpAfter'] and c['GasBefore']==c['GasAfter'], 'foreign_resource_changed')
    need(c['AggregatedQiRecovery'] is not None, 'actual_recovery_stamp_missing')
    wf=wire_facts(trial)
    need(wf['fault65535Count']==0, 'fault_stage_already_reached')
    need(wf['actual84Count']==0 and wf['uploaded187ByActualConnectionRole']=={'A':2,'B':0}, 'first_miss_must_have_no84_noB_and_exact_A_replay')
    need(wf['uniqueIssued187ByActualConnectionRole']==1 and wf['uploaded187IncludingExactReplays']==2 and wf['response188Count']==1, 'actual_first_root_request_or_replay_budget_mismatch')
    return {'status':'INITIAL_NATURAL_MISS_COVERAGE_NOT_REACHED','exit':rc,
        'character':character,'acceptedSequence':c['Sequence'],'actualAcceptedMs':c['AcceptedMs'],
        'cooldown':c['Cooldown'],'cooldownReadyAtMs':c['CooldownReadyAtMs'],
        'actualQiCurrent':qi['Current'],'actualQiRevision':qi['Revision'],
        'actualMpBefore':c['MpBefore'],'actualMpAfter':c['MpAfter'],
        'actualGasBefore':c['GasBefore'],'actualGasAfter':c['GasAfter'],
        'actualQiReceipt':receipt,'actualQiStamp':c['AggregatedQiRecovery'],
        'sourceImpacts':impacts(c),'acceptedCastCount':1,'fault65535Sent':False,'actualWireBudget':wf,
        'privateSaveSha256':sha(trial/'save/business-world.json')}

need(not OUT.exists() and not Path(str(OUT)+'.log').exists(), 'fresh_bounded_output_required')
need(sha(HERE/'Program.cs')==EXPECTED_SOURCE,'fixture_source_changed')
need(os.environ.get('QI24_MODE')=='endurance','fresh_endurance_required')
need(not os.environ.get('QI24_PRIOR23') and not os.environ.get('QI28_PRIOR27'),'historical_input_forbidden')
pins(); OUT.mkdir(parents=True)
env=os.environ.copy(); env['DOTNET_ROOT']=str(DOTNET.parent);env['LD_LIBRARY_PATH']=str(NATIVE)+(':'+env['LD_LIBRARY_PATH'] if env.get('LD_LIBRARY_PATH') else '')
build=[str(DOTNET),'build',str(HERE/'Recovery43SlowCrossPlayer.csproj'),'-m:1','--disable-build-servers',
    '-p:UseSharedCompilation=false','-p:BuildInParallel=false','--source',env['NUGET_PACKAGES'],
    '-p:NuGetAudit=false','-p:RepoRoot='+str(ROOT),'-p:HostSnapshot='+str(HOST),'-p:ClientSnapshot='+str(CLIENT)]
with (OUT/'build.log').open('w') as log: result=subprocess.run(build,env=env,stdout=log,stderr=subprocess.STDOUT)
if result.returncode: write(OUT/'RESULT.json',{'status':'BUILD_FAILED','exit':result.returncode});sys.exit(result.returncode)
trials=[]
for n in range(1,MAX_INITIAL_TRIALS+1):
    pins();trial=OUT/f'trial-{n}'
    with Path(str(trial)+'.log').open('w') as log:
        result=subprocess.run([str(DOTNET),str(HERE/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(ROOT),str(MAPS),str(trial)],env=env,stdout=log,stderr=subprocess.STDOUT)
    rc=result.returncode if result.returncode>=0 else 128-result.returncode
    Path(str(trial)+'.exit').write_text(str(rc)+'\n');pins()
    if rc==0:
        summary=json.loads((trial/'summary.json').read_text());need(summary.get('passed') is True and summary.get('crossPlayerNonRefresh') is True and summary.get('catalog')==43,'success_label_missing')
        state=json.loads((trial/'save/business-world.json').read_text());cc=all_casts(state)
        need(len(cc)==2 and all(c['SourceSkillId']==1056 for _,c in cc),'successful_trial_exact_two_real_casts_required')
        wf=wire_facts(trial)
        need(wf['uniqueIssued187ByActualConnectionRole']==2 and wf['uploaded187IncludingExactReplays']==4 and wf['response188Count']==2 and wf['fault65535Count']==0, 'successful_trial_actual_upload_budget_mismatch')
        need(wf['uploaded187ByActualConnectionRole']=={'A':2,'B':2}, 'successful_trial_exact_each_connection_one_cast_one_replay_required')
        trials.append({'trial':n,'status':'CROSS_PLAYER_FULL_SCENE_PASS','exit':0,'summary':summary,
            'acceptedCastCount':len(cc),'actualWireBudget':wf,'actualCasts':[{'character':ch,'sequence':c['Sequence'],'qiCurrent':state['MobileAggregatedQiRecovery'][ch]['Current'],'qiRevision':state['MobileAggregatedQiRecovery'][ch]['Revision'],'actualQiReceipts':state['MobileAggregatedQiRecovery'][ch]['Receipts'],'actualQiStamp':c['AggregatedQiRecovery'],'actualMpBefore':c['MpBefore'],'actualMpAfter':c['MpAfter'],'actualGasBefore':c['GasBefore'],'actualGasAfter':c['GasAfter'],'sourceImpacts':impacts(c)} for ch,c in cc]})
        need(sum(t['acceptedCastCount'] for t in trials)<=4, 'maximum_four_actual_accepted11931_budget_exceeded')
        write(OUT/'RESULT.json',{'status':'PASS_ONE_FULL_FRESH_TRIAL','maxInitialTrials':MAX_INITIAL_TRIALS,'totalAcceptedCastCount':sum(t['acceptedCastCount'] for t in trials),'trials':trials,'noProductionMutation':True});sys.exit(0)
    try:
        row=classify_natural_initial_miss(trial,rc);row['trial']=n
        need(all(old['sourceImpacts'][0]['targetSession']!=row['sourceImpacts'][0]['targetSession'] for old in trials), 'fresh_trial_authority_session_reused')
        trials.append(row)
    except Exception as error:
        diagnostic={'trial':n,'status':'NON_INITIAL_NATURAL_MISS_STOP','exit':rc,'reason':str(error)}
        try: diagnostic['actualWireBudget']=wire_facts(trial)
        except Exception as wireError: diagnostic['wireBudgetUnavailable']=str(wireError)
        try: diagnostic['acceptedCastCount']=len(all_casts(json.loads((trial/'save/business-world.json').read_text())))
        except Exception as stateError: diagnostic['acceptedCountUnavailable']=str(stateError)
        trials.append(diagnostic)
        write(OUT/'RESULT.json',{'status':'STOP_OTHER_FAILURE_NO_RETRY','trials':trials,'crossPlayerNonRefreshNotClaimed':True});sys.exit(rc or 1)
    write(OUT/'RESULT.json',{'status':'BOUNDED_INITIAL_NATURAL_MISS_ONLY','maxInitialTrials':MAX_INITIAL_TRIALS,'trials':trials,'crossPlayerNonRefreshNotClaimed':True})
# Exhaustion is unverified coverage, never a successful functional result.
sys.exit(3)
