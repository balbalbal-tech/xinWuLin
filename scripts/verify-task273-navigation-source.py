#!/usr/bin/env python3
"""Static source/preimage/wiring checks only; does not execute a client or host."""
from pathlib import Path
import csv,hashlib,json,sys
ROOT=Path(__file__).resolve().parents[1]
BASE=Path(sys.argv[1]).resolve()
contract=json.loads((ROOT/'docs/Task273Navigation/SOURCE_CONTRACT.json').read_text())
checks=0
for f in contract['sourceFiles']:
 p=BASE/'server-business/Online/StarterStory/Resources/original'/f['path'];raw=p.read_bytes()
 assert len(raw)==f['bytes'] and hashlib.sha256(raw).hexdigest()==f['sha256']
 assert hashlib.sha1(f'blob {len(raw)}\0'.encode()+raw).hexdigest()==f['gitBlob'];checks+=3
 data=list(csv.DictReader(raw.decode('gbk').splitlines(),delimiter='\t'))
 key='Task_ID' if 'main' in f['path'] else 'Condition_ID' if 'condition' in f['path'] else 'Prize_ID'
 for row in contract['rows'][key]:
  expected=dict(row);line=expected.pop('line');assert data[line-2]==expected;checks+=1
for f in json.loads((ROOT/'docs/Task273Navigation/BASE_PREIMAGES.json').read_text())['files']:
 raw=(BASE/f['path']).read_bytes();identity=(len(raw),hashlib.sha256(raw).hexdigest());assert identity in [(f['beforeBytes'],f['beforeSha256']),(f['afterBytes'],f['afterSha256'])];checks+=2
controller=(ROOT/'client/Business/BusinessMain.TaskJournal.cs').read_text()
model=(ROOT/'client/Business/Task273PracticeNavigation.cs').read_text()
ui=(ROOT/'client/UI/GameUi.TaskJournal.cs').read_text()
assert 'ReferenceEquals(displayed, _starterStoryReply?.State)' in controller;checks+=1
assert '_starterStoryView != "journal"' in controller and '!CanSendAdventureMovement(AdventureMovementOp.Move)' in controller;checks+=2
branch=controller.split('if (task is not null && TaskJournalModel.UsesPracticeTargets(task))',1)[1].split('var contact =',1)[0]
assert 'TaskJournalPracticeNavigation.Resolve(displayed, taskId, world, _adventureMovement, _starterTrainingState)' in branch;checks+=1
assert 'CloseStarterStory(); MoveAdventure(objective.Destination!.Position);' in branch;checks+=1
failure=branch.split('if (!objective.CanNavigate)',1)[1].split('CloseStarterStory();',1)[0]
assert 'RequestStarterStoryState();' in failure and 'return;' in failure and 'MoveAdventure(' not in failure;checks+=3
for forbidden in ['AttackStarterTrainingTarget(', 'StarterStoryOp.Finish', 'StarterTrainingOp.Attack', 'CommitStarterTask(', 'ApproachStarterNpc(']:
 assert forbidden not in branch;checks+=1
assert '.ThenBy(t => t.TargetId)' in model and 'StarterTrainingEnvelope.StateValid(training)' in model;checks+=2
assert 'navigate.Position = status.Position; navigate.Size = status.Size;' in ui and 'status.ItemRectChanged += FitStatusHitbox' in ui;checks+=2
assert 'ShowTaskJournalNavigationPending();' in branch and 'panel.SetText("$questStatus"' in ui;checks+=2
assert 'TaskJournalModel.UsesPracticeTargets(selected)' in ui and 'StarterJournalNavigateRequested?.Invoke(state, selected.TaskId)' in ui;checks+=2
assert all(not f['path'].startswith(('server-business/','shared/','client/assets/')) for f in json.loads((ROOT/'docs/Task273Navigation/BASE_PREIMAGES.json').read_text())['files']);checks+=3
print(json.dumps({'status':'PASS_SOURCE_WIRING_ONLY','checks':checks,'sourceFiles':len(contract['sourceFiles']),'baselinePreimages':3,'serverConditionsOrRewardsChanged':False,'controllerRuntime':'NOT_RUN','native':'NOT_RUN'}))
