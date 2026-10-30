from pathlib import Path
import hashlib,json
r=Path(__file__).resolve().parent
p=r/'overlay/scripts/Start-ConfiguredWorld.ps1';s=p.read_text()
checks={
'disable_switch': '[switch]$DisableOrdinaryProximity,' in s,
'server_only_default': "if ($Target -eq 'Server' -and $CharacterDirectory -and $ManualLevel -and -not $DisableOrdinaryProximity)" in s,
'fixed_profile': "@('--configured-world-ordinary-proximity','NEW-ordinary-map3-prototype1183-proximity-pilot-v1')" in s,
'client_not_forwarded': s.index('$arguments += $OrdinaryProximityServerArguments')<s.index('$ClientCredentialArguments'),
'normal_directory_only_disable': "'-DisableOrdinaryProximity is only valid for the normal CharacterDirectory/ManualLevel server.'" in s,
'args_empty_when_disabled': '$OrdinaryProximityServerArguments = @()' in s,
}
assert all(checks.values()),checks
print(json.dumps(dict(scope='static source assertions only, NOT PowerShell or Windows execution',passed=True,checks=checks,sha256=hashlib.sha256(p.read_bytes()).hexdigest()),indent=2))
