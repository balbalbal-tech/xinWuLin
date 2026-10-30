from pathlib import Path
import json,hashlib
B=Path('recovery-2350/client/wild-ai-production-run1');rows=[]
for name in ['01-create','02-field-travel','03-default-off','04-default-on']:
 p=B/name;cmd=json.loads((p/'production-host-command.json').read_text());inputs=json.loads((p/'replay-inputs.json').read_text());startup=json.loads((p/'production-startup.json').read_text());terminal=json.loads((p/'host-terminal.json').read_text());assert isinstance(cmd,list) and cmd[1].endswith('/Jianxia2.BusinessHost.dll') and 'HostOnly' not in cmd[1];assert hashlib.sha256(Path(cmd[1]).read_bytes()).hexdigest()==inputs['host'];assert inputs['productionEntry'] and not inputs['hostOnlyUsed']
 key='--configured-world-ordinary-proximity';enabled=name!='03-default-off';assert (key in cmd)==enabled
 if enabled:assert cmd[cmd.index(key)+1]=='NEW-ordinary-map3-prototype1183-proximity-pilot-v1'
 assert '--configured-world-character-directory' in cmd and '--configured-world-manual-level' in cmd and Path(cmd[cmd.index('--data-dir')+1]).resolve()==(p/'save').resolve();assert startup['bootstrapAndListenerNoticeSeconds']<startup['originalStartupBoundSeconds']==20;assert terminal['exit']==0 and terminal['saveEnvelopeUnmodifiedByDriver'];assert not (p/'save/host-terminal.json').exists() and not (p/'save/host.stop').exists()
 if name!='01-create':
  resume=json.loads((p/'resume-inputs.json').read_text());assert resume['sourceEpisode']==('01-create' if name=='02-field-travel' else '02-field-travel')
 rows.append({'episode':name,'actualProgramCli':True,'hostSha256':inputs['host'],'clientSha256':inputs['client'],'proximityOptionPresent':enabled,'startupSeconds':startup['bootstrapAndListenerNoticeSeconds'],'originalBoundSeconds':20,'normalSigtermExit':terminal['exit'],'sourceEpisode':'fresh' if name=='01-create' else resume['sourceEpisode']})
r={'passed':True,'episodes':rows,'scope':'Actual original Program CLI binaries and argv read/verified; production envelope metadata and source directory safe-prefix audited. Runtime credential contents never read. Windows launcher argv mapping statically reviewed only, Windows PS/BAT not executed.'};Path('recovery-2350/store/wild-production-entry-audit/ENTRY_AUDIT.json').write_text(json.dumps(r,indent=2)+'\n');print(json.dumps(r))
