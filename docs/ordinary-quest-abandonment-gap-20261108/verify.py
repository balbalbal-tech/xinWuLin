"""Trace retained cancellation metadata to current read/contact-only operations."""
from pathlib import Path
import collections
import hashlib
import json
import subprocess
import sys

here=Path(__file__).resolve().parent
m=json.loads((here/'manifest.json').read_text());text={};checks={}
for path,digest in m['files'].items():
    data=subprocess.check_output(['git','-C',sys.argv[1],'show',m['commit']+':'+path])
    checks['sha256:'+path]=hashlib.sha256(data).hexdigest()==digest
    text[path]=data.decode('utf-8-sig')
deployment=json.loads(text['config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json'])
rows=[]
for item in deployment['quests']:
    source=json.loads(item['sourceJson'])
    checks['retained_source_sha:'+str(source['questTypeID'])]=hashlib.sha256(item['sourceJson'].encode()).hexdigest()==item['sourceSha256']
    rows.append({'quest':source['questTypeID'],'cancel_cost_raw':source['questCancelCost'],'cancel_cost_id_raw':source['questCancelCostID'],'cant_cancel_flag':source['questFlags']['isCantCancel'],'repeat_type':source['questRepeatType'],'repeat_max':source['questRepeatMax']})
checks['six_current_rows']=sorted(x['quest'] for x in rows)==list(range(1204,1210))
checks['raw_cancel_metadata']=all((x['cancel_cost_raw'],x['cancel_cost_id_raw'],x['cant_cancel_flag'])==(10,0,False) for x in rows)
model=text['server-business/GenericQuestCore/core/Deployment.cs']
record=model.split('public sealed record QuestDefinition(',1)[1].split('public sealed class Deployment',1)[0]
checks['model_does_not_project_cancel_cost']=all(x not in record for x in ['CancelCost','CancelCostID'])
checks['cancel_cost_fields_only_in_schema_inventory']=model.count('questCancelCost')==2 and model.count('questCancelCostID')==1
checks['repeat_nonzero_rejected']='"questRepeatType","questRepeatMax"' in model and 'throw new InvalidDataException("unsupported_mode")' in model
contracts=text['server-business/GenericQuestCore/core/Contracts.cs']
checks['no_abandon_action']='public enum ActionKind { Accept,Talk,Submit }' in contracts
checks['no_abandoned_phase']='public enum QuestPhase { Active,Ready,Completed }' in contracts
engine=text['server-business/GenericQuestCore/core/QuestEngine.cs']
checks['contact_cancel_not_quest_transition']='public void CancelContact(){lock(gate){using var operation=Enter();CancelGuideProof();if(pending is not null)pending.Used=true;pending=null;}}' in engine
checks['accept_existing_quest_rejected']='if(quests.Any(x=>x.QuestId==q.Id))throw new InvalidOperationException("already_accepted")' in engine
checks['store_cancel_contact_only']='genericCapability=null;genericGuideCapability=null;RequireGeneric(owner).Core!.CancelContact();' in text['server-business/All31ManualLevelAggregate/store/GenericRootTransactions.cs']
view=text['client/UI/NewRecordedQuestJournalView.cs']
checks['retained_button_is_refresh']='source.SetText("$giveUpBtn","刷新记录")' in view and 'NEW只读刷新；不是原放弃任务' in view
checks['prior_journal_scope_acknowledged']='Abandon/recommend controls remain hidden.' in text['docs/TaskJournal/README.md']
heads=json.loads((here/'published-heads.json').read_text())
paths=['server-business/GenericQuestCore/core/Contracts.cs','server-business/GenericQuestCore/core/QuestEngine.cs','client/UI/NewRecordedQuestJournalView.cs']
groups=collections.Counter(subprocess.check_output(['git','-C',sys.argv[1],'ls-tree',h['commit'],'--',*paths]).decode() for h in heads['heads'])
base=subprocess.check_output(['git','-C',sys.argv[1],'ls-tree',m['commit'],'--',*paths]).decode()
core_groups=collections.defaultdict(list)
for h in heads['heads']:
    tree=subprocess.check_output(['git','-C',sys.argv[1],'ls-tree',h['commit'],'--','server-business/GenericQuestCore/core']).decode()
    core_groups[tree].append(h)
core_reports=[]
for tree,group in core_groups.items():
    if not tree:continue
    representative=group[0]['commit']
    deployment_source=subprocess.check_output(['git','-C',sys.argv[1],'show',representative+':server-business/GenericQuestCore/core/Deployment.cs']).decode()
    definition=deployment_source.split('public sealed record QuestDefinition(',1)[1].split('public sealed class Deployment',1)[0]
    proc=subprocess.run(['git','-C',sys.argv[1],'grep','-n','-E','questCancelCost|CancelCost|Abandon|abandon',representative,'--','server-business/GenericQuestCore/core'],capture_output=True,text=True)
    if proc.returncode not in (0,1):raise RuntimeError(proc.stderr)
    matches=proc.stdout.splitlines()
    only_schema=all(':server-business/GenericQuestCore/core/Deployment.cs:' in line and 'unknown_source_field' in line for line in matches)
    checks['core_group_cancel_not_modeled:'+representative]=only_schema and all(term not in definition for term in ['CancelCost','Abandon'])
    core_reports.append(dict(tree=tree.strip(),heads=len(group),representative=representative,matching_paths_lines=[line.split(':',3)[:3] for line in matches],only_schema_inventory=only_schema))
for tree in groups:
    if not tree:continue
    entry=next(line for line in tree.splitlines() if line.endswith('client/UI/NewRecordedQuestJournalView.cs'))
    blob=entry.split()[2]
    view_source=subprocess.check_output(['git','-C',sys.argv[1],'show',blob]).decode()
    checks['published_view_refresh_not_abandon:'+blob]='source.SetText("$giveUpBtn","刷新记录")' in view_source and 'NEW只读刷新；不是原放弃任务' in view_source
print(json.dumps(dict(core_tree_comparison=core_reports,kind='static_retained_fields_to_runtime_gap_not_abandonment_implementation',commit=m['commit'],passed=all(checks.values()),checks=checks,source_rows=rows,archived_head_path_groups=[dict(tree=k,heads=v) for k,v in sorted(groups.items())],comparison_scope=dict(paths=paths,heads=len(heads['heads']),same_as_main=groups[base],note='Exact archived paths only; no claim about other original task systems or later changes.')),ensure_ascii=False,indent=2))
sys.exit(0 if all(checks.values()) else 1)
