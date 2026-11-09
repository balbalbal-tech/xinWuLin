from pathlib import Path
import os,hashlib,json
p=Path(__file__).resolve().parent;r=p.parents[2]
src=(r/'client/Business/New_ConfiguredWorldMain.cs').read_text()
start=src.index('    private partial class HeaderStatusLabel');brace=src.index('{',start);end=brace+1;depth=1
while depth:
 depth+=(src[end]=='{')-(src[end]=='}');end+=1
cls=src[start:end];start=src.index('        status=new HeaderStatusLabel');end=src.index('header.AddChild(status);',start)+len('header.AddChild(status);');init=src[start:end]
(p/'Production.generated.cs').write_text('using Godot;\npublic partial class Probe {\n'+cls+'\nprivate void CreateStatus(VBoxContainer header){'+init+'}\n}\n')
(p/'inputs.json').write_text(json.dumps({'classSha':hashlib.sha256(cls.encode()).hexdigest(),'initializerSha':hashlib.sha256(init.encode()).hexdigest(),'sourceSha':hashlib.sha256(src.encode()).hexdigest()},indent=2)+'\n')
font=r/'client/assets/fonts/simhei.ttf';out=p/'assets/fonts/simhei.ttf';out.parent.mkdir(parents=True,exist_ok=True)
assert hashlib.sha256(font.read_bytes()).hexdigest()=='aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8'
if not out.exists():os.link(font,out)
assert os.path.samefile(font,out)
