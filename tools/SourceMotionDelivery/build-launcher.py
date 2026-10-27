from pathlib import Path
import hashlib,json
D=Path(__file__).resolve().parent;R=D.parent
base=R/'guide1203-launch-delivery-20261026/overlay/scripts/Start-ConfiguredWorld.ps1'
s=base.read_text();s=s.replace('[switch]$Guide1203\n','[switch]$Guide1203,\n    [switch]$SourceMotion\n',1)
s=s.replace('if ($Quest1201 -and $NativeOnly)',"if ($SourceMotion -and -not $Combat1202) { throw '-SourceMotion requires explicit -Combat1202 or -Guide1203; it does not select or migrate gameplay saves.' }\nif ($Quest1201 -and $NativeOnly)",1)
s=s.replace("& $Godot --path $ClientRoot 'res://Business/Business.tscn'", "$ClientPresentationArguments = @()\nif ($SourceMotion) {\n    $ClientPresentationArguments = @('--configured-world-source-motion','new-server-receipt-source-v1')\n    Write-Host 'NEW optional server-receipt source motion: empty-hand attack and Wulai placeholder hurt/death. Not original combat timing, full skeleton or target-facing recovery.'\n}\n& $Godot --path $ClientRoot 'res://Business/Business.tscn'",1)
s=s.replace('@QuestArguments\nexit $LASTEXITCODE','@QuestArguments @ClientPresentationArguments\nexit $LASTEXITCODE',1)
out=D/'overlay/scripts/Start-ConfiguredWorld.ps1';out.write_text(s)
checks={'optionalFlag': '[switch]$SourceMotion' in s,'explicitCombatRequired':"$SourceMotion -and -not $Combat1202" in s,'clientOnly':s.index('$ClientPresentationArguments = @()')>s.index('& $dotnet @arguments'),'serverArgUnchanged': '$arguments += $QuestArguments' in s,'guideImpliesCombat':'if ($Guide1203) { $Combat1202 = $true }' in s,'noSaveChange':all(line in s for line in base.read_text().splitlines() if line.startswith(('$DefaultSave =','$TokenName =','$IntegratedMaps ='))),'existingClientSwitchesPreserved':'@QuestArguments @ClientPresentationArguments' in s,'noDeletion':'Remove-Item' not in s,'defaultNoMotion':'$ClientPresentationArguments = @()' in s}
assert all(checks.values()),checks
(D/'checks.json').write_text(json.dumps({'status':'PASS_STATIC_ONLY','windowsExecution':'NOT_RUN','checks':checks},indent=2)+'\n')
rows=[]
for p,target in [(out,'scripts/Start-ConfiguredWorld.ps1'),(D/'checks.json','tools/SourceMotionDelivery/launcher-checks.json'),(D/'build.py','tools/SourceMotionDelivery/build-launcher.py')]:
 b=p.read_bytes();rows.append({'path':target,'sourcePath':str(p),'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b)})
(D/'manifest.json').write_text(json.dumps({'status':'PREPARED_NOT_ENGINE_ACCEPTED','baseLauncherSha256':hashlib.sha256(base.read_bytes()).hexdigest(),'windowsExecution':'NOT_RUN','files':rows},indent=2)+'\n')
print('PASS_STATIC_ONLY',len(checks))
