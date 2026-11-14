"""Text/parameter-path checks only. Does not parse or execute PowerShell/BAT."""
import pathlib,re,json,sys
root=pathlib.Path(sys.argv[1])
s=(root/'scripts/Start-ConfiguredWorld.ps1').read_text()
for name in ['server.bat','client.bat']:
 b=(root/name).read_bytes()
 assert b'-ManualLevel -RootEntry %*' in b and b'-ManualLevel -CharacterDirectory %*' not in b
 assert b'-ExecutionPolicy Bypass' in b and b'\r\n' in b
line=next(x for x in s.splitlines() if x.startswith('if ($RootEntry'))
blocked=re.search(r'-and -not \((.*?)\)\) ',line).group(1)
flags=re.findall(r'\$(\w+)',blocked)
assert set(flags)==set('NativeOnly Quest1201 Combat1202 Guide1203 SourceMotion GenericTalk1204 GenericTalkFamily KillTask FieldAi FieldAiV2 FieldAiV3 FieldAiV4 PlayerHealth FieldProactive'.split())
# Truth table mirrors this extracted all-OR exclusion, not a PowerShell interpreter.
def directory(rootentry=True,explicit=None,**opts):
 return explicit if explicit is not None else bool(rootentry and not any(opts.get(k,False) for k in flags))
assert directory() and not directory(rootentry=False)
for f in flags: assert not directory(**{f:True})
assert not directory(explicit=False) and directory(explicit=True,FieldAiV4=True)
# Existing rejection remains responsible for explicit Directory+field, not silent override.
assert "if ($CharacterDirectory -and (-not $ManualLevel -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask -or $PlayerHealth)) { throw" in s
assert "$proactiveVersion = if ($hitDisplacementProfile) { 3 } elseif ($patrolProfile) { 2 } else { 1 }" in s
assert "$proactiveConfig.profile -ceq 'NEW-map93-owner-proactive-patrol-fresh-v1'" in s
expected=next(x for x in s.splitlines() if '$expectedKeys = if ($hitDisplacementProfile)' in x)
lists=re.findall(r'@\((.*?)\)',expected)
hit,new,old=[re.findall("'([^']+)'",v) for v in lists]
assert old==sorted('enabled intervalMilliseconds mapId profile prototypeId version vision'.split())
assert new==sorted(old+['patrolRadius','patrolIntervalMilliseconds'])
assert hit==sorted(old+['hitDisplacementDistance'])
assert "$proactiveConfig.profile -ceq 'NEW-map93-owner-hit-displacement-fresh-v1'" in s
for obj in ['proactiveConfig','ownedProactive']:
 assert f'${obj}.version -ne $proactiveVersion' in s
 assert f'${obj}.patrolRadius -ne 1 -or ${obj}.patrolIntervalMilliseconds -ne 250' in s
 assert f'${obj}.hitDisplacementDistance -ne 0.5' in s
assert "$ProactiveServerArguments = @('--configured-world-field-proactive',$FieldProactiveConfiguration)" in s
assert 'Start the NEW proactive Server first' in s
print('PASS static BAT forwarding, extracted default-selection truth table, existing rejection, v1/v2/v3 key/version/marker wiring. NOT PowerShell parsing or execution.')
