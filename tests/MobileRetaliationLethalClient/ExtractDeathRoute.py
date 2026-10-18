from pathlib import Path
import sys,hashlib,json
root=Path(sys.argv[1]);out=Path(sys.argv[2]);parts=[];pins=[]
for file,name,end in [('BusinessMain.MobileHeroLife.cs','private void DiscardMobileDeadCombatReceipts','private void ShowMobileHeroLife'),('BusinessMain.MobileCombatRetaliation.cs','private void PrepareMobileRetaliationReceipts','private void ObserveOrderedMobileCombatEvents')]:
 p=root/'client/Business'/file;s=p.read_text();start=s.index('    '+name);stop=s.index('    '+end,start);method=s[start:stop].rstrip();assert method.endswith('}')
 parts.append(method);pins.append({'path':str(p),'source_sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'method_sha256':hashlib.sha256(method.encode()).hexdigest()})
p=root/'client/Business/BusinessMain.MobileBootstrap.cs';s=p.read_text();anchor='else DiscardMobileDeadCombatReceipts(owner, presentCompletion: true);';assert s.count(anchor)==1
assert s.index('_adventure.ApplyMobileHeroLife(owner);')<s.index(anchor) and s.index('_adventure.ReconcileOrdinaryObjects(ordinary)')<s.index(anchor)
pins.append({'path':str(p),'source_sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'checked':'single post-reconciliation lethal presentation hook; living actions gate retained'})
out.parent.mkdir(parents=True,exist_ok=True);out.write_text('#nullable enable\nusing Jianxia2.Client.Networking.MobileBootstrap;\nnamespace Jianxia2.Client.Business;\npublic partial class BusinessMain\n{\n'+'\n'.join(parts)+'\n}\n');out.with_suffix('.inputs.json').write_text(json.dumps(pins,indent=2)+'\n');print('EXTRACTED_DEATH_ROUTE '+json.dumps(pins))
