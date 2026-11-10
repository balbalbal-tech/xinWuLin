from pathlib import Path
import json,hashlib
p=Path(__file__).resolve().parent;r=p.parents[1]
for n,h in json.loads((p/'input-pins.json').read_text()).items():assert hashlib.sha256((r/n).read_bytes()).hexdigest()==h,n
base=(r/'client/Business/New_ConfiguredBasicAttackSelection.cs').read_text()
candidate=(p/'Candidate.NewConfiguredBasicAttackSelection.cs').read_text()
a=candidate.index('    // Isolated candidate:');b=candidate.index('    internal bool TryResolve(',a)
assert candidate[:a]+candidate[b:]==base,'old selection body changed'
source=(r/'client/Business/All31/NewAll31CombatClientState.cs').read_text()
rows=[s for s in source.splitlines() if s.startswith('public sealed record NewAll31ClientScope(')]
assert len(rows)==1
(p/'Scope.generated.cs').write_text('namespace Jianxia2.Client.Business;\n'+rows[0]+'\n')
print('VERIFIED old selection body unchanged, candidate addition only; exact production scope record extracted; all pins matched')
