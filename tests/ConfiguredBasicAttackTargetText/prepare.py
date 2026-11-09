from pathlib import Path
p=Path(__file__).resolve().parent
source=(p.parents[1]/'client/Business/All31/NewAll31CombatClientState.cs').read_text()
rows=[s for s in source.splitlines() if s.startswith('public sealed record NewAll31ClientScope(')]
assert len(rows)==1
(p/'Scope.generated.cs').write_text('namespace Jianxia2.Client.Business;\n'+rows[0]+'\n')
