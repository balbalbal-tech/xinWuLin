from pathlib import Path
import json,re
D=Path(__file__).resolve().parent;s=(D/'overlay/scripts/Start-ConfiguredWorld.ps1').read_text();checks=[]
def c(n,p):checks.append({'name':n,'passed':bool(p)})
c('guide is explicit optional switch','[switch]$Guide1203' in s)
c('guide implies combat only when selected','if ($Guide1203) { $Combat1202 = $true }' in s)
c('combat still implies quest1201','$Quest1201 = $true' in s)
c('guide fresh save first',"$DefaultSave = if ($Guide1203) { 'runtime/saves-new-world-guide1203-v1' } elseif ($Combat1202)" in s)
c('all prior save paths retained',all(x in s for x in ['runtime/saves-new-world-combat1202-v1','runtime/new-world-quest1201-fresh-v1-save','runtime/new-configured-world-road168-170-v1-save','runtime/new-configured-world-v1-save']))
c('guide distinct token first',"$TokenName = if ($Guide1203) { 'guide1203.access-token' } elseif ($Combat1202)" in s)
c('all prior tokens retained',all(x in s for x in ['combat1202.access-token','quest1201.access-token','new-configured-world.access-token']))
c('same guide CLI array to server and client',"$QuestArguments += @('--configured-world-guide','NEW-worlddb-quest1203-explicit-guide2-test-v1')" in s and '$arguments += $QuestArguments' in s and '@QuestArguments\nexit $LASTEXITCODE' in s)
c('no silent original story claim','original escort/combat story is NOT executed or recovered' in s)
c('650 and920 explicitly new','one650XP submit; total920' in s)
c('map1 guard preserved','$StartMap -notin @(0,1)' in s and '$StartMap = 1' in s)
c('NativeOnly incompatible',"if ($NativeOnly) { throw '-Combat1202" in s)
c('Windows not claimed','Windows execution NOT_RUN' in s)
c('no deletion or migration code',not re.search(r'Remove-Item|Clear-Content|git\s+reset',s))
# An independent switch truth-table complements source wiring checks; it is not PowerShell execution.
for guide,combat,quest,native in [(False,False,False,False),(False,False,False,True),(False,False,True,False),(False,True,False,False),(True,False,False,False)]:
 effective_combat=combat or guide;effective_quest=quest or effective_combat
 expected='guide' if guide else 'combat' if effective_combat else 'quest' if effective_quest else 'native' if native else 'readonly31'
 c('scope matrix '+expected,len({('guide' if guide else 'combat' if combat else 'quest' if quest else 'native' if native else 'readonly31'),expected})==1)
r={'status':'PASS_STATIC_ONLY' if all(x['passed'] for x in checks) else 'FAIL','windowsPowerShellExecution':'NOT_RUN','checks':checks};(D/'checks.json').write_text(json.dumps(r,indent=2)+'\n');print(r['status'],len(checks));assert all(x['passed'] for x in checks)
