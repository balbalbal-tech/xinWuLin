"""Text-only parameter/forwarding checks; never executes PowerShell or launchers."""
import pathlib,re,sys
s=(pathlib.Path(sys.argv[1])/'scripts/Start-ConfiguredWorld.ps1').read_text()
assert '[switch]$TravelResult,' in s and '$TravelResult = $true' not in s
line=next(x for x in s.splitlines() if x.startswith('if ($TravelResult -and'))
expr=re.search(r'-and \((.*?)\)\)',line).group(1)
parts=expr.split(' -or ')
required=[x[6:] for x in parts if x.startswith('-not $')]
excluded=[x[1:] for x in parts if x.startswith('$')]
assert required==['CharacterDirectory','ManualLevel','All31Combat']
assert set(excluded)==set('NativeOnly Combat1202 Guide1203 SourceMotion FieldAi FieldAiV2 FieldAiV3 FieldAiV4 PlayerHealth FieldProactive GenericTalk1204 GenericTalkFamily KillTask'.split())
# Model only this extracted all-OR condition; this is not a PowerShell parser.
def accepted(enabled,values):return not enabled or not(any(not values.get(k,False) for k in required) or any(values.get(k,False) for k in excluded))
base={k:True for k in required}
assert accepted(True,base) and accepted(False,{})
for k in required:assert not accepted(True,base|{k:False})
for k in excluded:assert not accepted(True,base|{k:True})
assert accepted(True,base|{'PreparedStrike':True})
assert s.count("if ($TravelResult) { $QuestArguments += @('--new-travel-result','NEW-ordinary-travel-result-v1') }")==1
assert '$arguments += $QuestArguments' in s
assert "& $Godot --path" in s and '@QuestArguments @ClientPresentationArguments' in s
assert '--new-travel-result' not in s[:s.index('$QuestArguments = @()')]
assert 'ExtraArgs' not in s
print('PASS text-only explicit-off/ordinary restrictions/shared dual-end forwarding. No PS parsing or execution.')
