from pathlib import Path
import hashlib
s=Path("client/UI/GameUi.OrdinaryCrafting.cs").read_text()
pairs=[('life.Disabled=false;life.ButtonPressed=true;', 'life.Disabled=false;life.ButtonPressed=true;life.FocusMode=FocusModeEnum.All;'), ('is {} basic) basic.Disabled=false;', 'is {} basic) {basic.Disabled=false;basic.FocusMode=FocusModeEnum.All;}'), ('        p.SetVisible("$InputCountObj?",true);', '        if(_craftingStart is not null)_craftingStart.FocusMode=FocusModeEnum.All;\n        if(_craftingCancel is not null)_craftingCancel.FocusMode=FocusModeEnum.All;\n        p.SetVisible("$InputCountObj?",true);')]
for old,new in pairs:
 assert s.count(new)==1
 s=s.replace(new,old,1)
assert hashlib.sha256(s.encode()).hexdigest()=='d5765c65338080b71c1f89e3f5a4ea67400e2d06614c3c71883c4dc99d00012f'
print("PASS only four existing control focus policies changed; callbacks, disabled gates and requests unchanged. Static only.")
