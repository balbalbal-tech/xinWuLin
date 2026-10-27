from pathlib import Path
import json,hashlib
D=Path(__file__).resolve().parent;R=D.parent;rows=[];checks=[]
for n in ['Start-MobileTestMenu.ps1','Start-MobileEquipmentCrossMapMenu.ps1']:
 p=R/'all31-menu-delivery-20261026/overlay/scripts'/n;s=p.read_text();needle="-Target $Target -All31Combat\n";assert s.count(needle)==1;s=s.replace(needle,"-Target $Target -All31Combat -All31SourceMotion\n",1)
 s=s.replace('NEW全31地图战斗＋地图1任务','NEW全31地图战斗与源动作＋地图1任务')
 s=s.replace('临时规则，不是原GS完整恢复。','临时规则与服务器回执后源动作，不是原GS完整恢复。')
 # Only explicit27 branch changes visual opt-in; all old entries and gameplay save selection remain.
 out=D/'overlay/scripts'/n;out.write_text(s);back=s.replace('-Target $Target -All31Combat -All31SourceMotion\n',needle,1).replace('NEW全31地图战斗与源动作＋地图1任务','NEW全31地图战斗＋地图1任务').replace('临时规则与服务器回执后源动作，不是原GS完整恢复。','临时规则，不是原GS完整恢复。');assert back==p.read_text();b=out.read_bytes();rows.append({'path':'scripts/'+n,'sourcePath':str(out),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'baseSha256':hashlib.sha256(p.read_bytes()).hexdigest()});checks.append({'path':'scripts/'+n,'onlyExplicit27VisualFlagAndLabelsChanged':True,'allPriorBytesRecoverExactly':True,'saveProfileUnchanged':True})
(D/'checks.json').write_text(json.dumps({'status':'PASS_STATIC_ONLY','WindowsPowerShell':'NOT_RUN','productEngineAcceptedRun':'20261026T234636Z','checks':checks},indent=2)+'\n')
for n in ['build.py','checks.json']:
 p=D/n;b=p.read_bytes();rows.append({'path':'tools/All31MotionMenuDelivery/'+n,'sourcePath':str(p),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()})
(D/'manifest.json').write_text(json.dumps({'kind':'menu27-explicit-source-motion-optin','windowsExecution':'NOT_RUN','files':rows},indent=2)+'\n');print('PASS 2 reversible exact menu changes')
