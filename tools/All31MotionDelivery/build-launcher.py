from pathlib import Path
import json,hashlib
D=Path(__file__).resolve().parent;R=D.parent;p=R/'all31-launch-delivery-20261026/overlay/scripts/Start-ConfiguredWorld.ps1';s=p.read_text();s=s.replace('[switch]$All31Combat\n','[switch]$All31Combat,\n    [switch]$All31SourceMotion\n',1)
s=s.replace('if ($All31Combat) {',"if ($All31SourceMotion -and -not $All31Combat) { throw '-All31SourceMotion requires explicit -All31Combat; it is presentation only and does not select gameplay or migrate saves.' }\nif ($All31Combat) {",1)
needle="& $Godot --path $ClientRoot 'res://Business/Business.tscn'";insert="""if ($All31SourceMotion) {
    $ClientPresentationArguments += @('--configured-world-all31-source-motion','NEW-all31-receipt-source-finished-v1')
    Write-Host 'NEW All31 optional receipt-driven source motion with face-target presentation and actual animation-finished corpse retirement. Not original GS timing or full skeleton recovery.'
}
""";assert s.count(needle)==1;s=s.replace(needle,insert+needle,1)
out=D/'overlay/scripts/Start-ConfiguredWorld.ps1';out.write_text(s)
checks={'explicitPrerequisite':'$All31SourceMotion -and -not $All31Combat' in s,'clientOnly':s.index("$ClientPresentationArguments += @('--configured-world-all31-source-motion'")>s.index('& $dotnet @arguments'),'exactMode':'NEW-all31-receipt-source-finished-v1' in s,'noAutoAll31': '$All31Combat = $true' not in s,'oldMotionRetained':"--configured-world-source-motion" in s,'sameSave':all(x in s for x in p.read_text().splitlines() if x.startswith(('$DefaultSave =','$TokenName =','$IntegratedMaps ='))),'noDelete':'Remove-Item' not in s}
assert all(checks.values());(D/'checks.json').write_text(json.dumps({'status':'PASS_STATIC_ONLY','checks':checks,'WindowsPowerShell':'NOT_RUN','engine':'NOT_RUN'},indent=2)+'\n');rows=[]
for f,t in [(out,'scripts/Start-ConfiguredWorld.ps1'),(D/'checks.json','tools/All31MotionDelivery/launcher-checks.json'),(D/'build.py','tools/All31MotionDelivery/build-launcher.py')]:
 b=f.read_bytes();rows.append({'path':t,'sourcePath':str(f),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()})
(D/'manifest.json').write_text(json.dumps({'status':'STATIC_ONLY_PENDING_CANDIDATE_ENGINE','baseSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'files':rows},indent=2)+'\n');print('PASS_STATIC_ONLY',len(checks))
