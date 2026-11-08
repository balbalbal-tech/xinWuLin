"""Read-only, baseline-pinned documentation evidence check; not a gameplay test."""
import hashlib
import json
import pathlib
import subprocess
import sys

root = pathlib.Path(sys.argv[1]).resolve()
manifest = json.loads(pathlib.Path(__file__).with_name('manifest.json').read_text())
checks = []
head = subprocess.check_output(['git', '-C', str(root), 'rev-parse', 'HEAD'], text=True).strip()
checks.append(('exact_baseline', head == manifest['baseline']))
for path, expected in manifest['files'].items():
    checks.append(('sha256:' + path, hashlib.sha256((root / path).read_bytes()).hexdigest() == expected))
conditions = {'server-business/Online/CharacterDirectory/NewOrdinaryCharacterLobbyHost.cs': ['game=directory.OpenGameplay(owner,handle)', 'travel,game.WorldSave,handoff'], 'server-business/Online/CharacterDirectory/NewOrdinaryCharacterSelectionAuthorization.cs': ['ReferenceEquals(actual,save)', 'ReferenceEquals(actualTransport,transport)', 'TimeSpan.FromSeconds(15)', 'state.AggregateSha256!=rootHash', 'consumed=true'], 'server-business/Online/New_ConfiguredWorldHost.cs': ['manualSave.AuthorizeDirectorySelection(selection,stream,join.DirectorySelectionId,join.AccessToken)'], 'server-business/Online/New_ConfiguredManualLevelWorldSave.cs': ['authorization.Consume(this,transport,selectionId,accessToken)', 'Aggregate.BindAuthenticatedOwner(state.CharacterId)', 'ConnectionGeneration=checked(state.ConnectionGeneration+1)', 'if(OwnerLease is null)throw'], 'client/Business/NewRecordedTaskNavigationIntent.cs': ['ReferenceEquals(a.Transport,b.Transport)', 'a.Owner.CharacterId==b.Owner.CharacterId', 'a.Owner.LifeSequence==b.Owner.LifeSequence', 'next.Owner.MapEpoch!=old.Owner.MapEpoch+1', 'reply.RequestId!=ReadId', 'reply.ViewGeneration!=ReadView'], 'client/Business/New_ConfiguredWorldMain.TaskNavigation.cs': ['RecordedQuestJournalContext is not{} owner||!NpcApproachAdmitted', 'taskNavigation.BindRead(request)', 'taskNavigation.AcceptRead(reply)']}
for path, needles in conditions.items():
    text = (root / path).read_text()
    for needle in needles:
        checks.append(('contains:' + path + ':' + needle, needle in text))
passed = all(ok for _, ok in checks)
print(json.dumps({'baseline': head, 'kind': 'static_documentation_evidence_only', 'passed': passed, 'checks': [{'name': name, 'passed': ok} for name, ok in checks]}, indent=2))
sys.exit(0 if passed else 1)
