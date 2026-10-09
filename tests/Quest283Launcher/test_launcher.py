"""Portable wiring/model check. This does not execute PowerShell or Windows."""
from pathlib import Path
import hashlib, json, sys
p=Path(sys.argv[1]) if len(sys.argv)>1 else Path(__file__).resolve().parents[2]/'scripts/Run-BusinessServer.ps1'
s=p.read_text()
fragments={
 'default_off':'[switch]$EnableShaolinTravel,\n    [switch]$EnableQuest283\n)',
 'dependency':"if ($EnableQuest283 -and -not $EnableShaolinTravel) { throw 'EnableQuest283 requires EnableShaolinTravel.' }",
 'shaolin':"if ($EnableShaolinTravel) { $HostArguments += '--enable-shaolin-travel' }",
 'quest':"if ($EnableQuest283) { $HostArguments += '--enable-quest283' }",
}
for name,fragment in fragments.items(): assert s.count(fragment)==1,(name,'exact source fragment missing/ambiguous')
assert s.index(fragments['dependency']) < s.index('Require-WindowsBusiness') < s.index('& $Python')
assert s.index(fragments['quest']) < s.index('& dotnet @HostArguments')
assert s.count("'--enable-quest283'")==1
cases=[]
for shaolin,quest in [(False,False),(True,False),(True,True),(False,True)]:
 rejected=quest and not shaolin
 flags=[] if rejected else (['--enable-shaolin-travel'] if shaolin else [])+(['--enable-quest283'] if quest else [])
 cases.append(dict(shaolin=shaolin,quest=quest,rejected=rejected,flags=flags))
assert [x['flags'] for x in cases]==[[],['--enable-shaolin-travel'],['--enable-shaolin-travel','--enable-quest283'],[]]
assert [x['rejected'] for x in cases]==[False,False,False,True]
print(json.dumps(dict(passed=True,scope='exact wiring and four-case semantic model; PowerShell/Windows not executed',launcherSha256=hashlib.sha256(p.read_bytes()).hexdigest(),cases=cases),indent=2))
