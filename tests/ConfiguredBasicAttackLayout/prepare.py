from pathlib import Path
import hashlib,json,os
here=Path(__file__).resolve().parent
repo=here.parents[1]
source=(repo/'client/Business/New_ConfiguredWorldMain.BasicAttack.cs').read_text()
start=source.index('    private void CreateBasicAttackBar(')
brace=source.index('{',start);depth=1;end=brace+1
while depth:
 depth+=(source[end]=='{')-(source[end]=='}');end+=1
method=source[start:end]
(here/'ProductionBar.generated.cs').write_text('#nullable enable\nusing Godot;\npublic partial class Probe\n{\n'+method+'\n}\n')
font=repo/'client/assets/fonts/simhei.ttf'
assert hashlib.sha256(font.read_bytes()).hexdigest()=='aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8'
target=here/'assets/fonts/simhei.ttf';target.parent.mkdir(parents=True,exist_ok=True)
if target.exists():assert os.path.samefile(font,target)
else:os.link(font,target)
assert os.path.samefile(font,target)
paths=['client/UI/Ui.cs','client/UI/SourceFonts.cs','client/UI/SourceIcons.cs','client/World/AssetFile.cs','client/Business/New_ConfiguredBasicAttackTargetText.cs','client/Business/New_ConfiguredWorldMain.BasicAttack.cs','shared/New_ConfiguredAll31CombatProtocol.cs']
(repo/'docs/ordinary-basic-attack-layout-20261109/inputs-current.json').write_text(json.dumps({'sourceSha256':{p:hashlib.sha256((repo/p).read_bytes()).hexdigest() for p in paths},'methodSha256':hashlib.sha256(method.encode()).hexdigest(),'fontSha256':hashlib.sha256(font.read_bytes()).hexdigest(),'fontReadOnlyHardlink':True,'notMainOrHost':True},indent=2)+'\n')
