from pathlib import Path
import hashlib
s=Path('client/UI/GameUi.OrdinaryCrafting.cs').read_text()
edits=[('_craftingAdd=plus;plus.Name="OrdinaryCraftingCountAdd";', '_craftingAdd=plus;plus.FocusMode=FocusModeEnum.All;plus.Name="OrdinaryCraftingCountAdd";'), ('_craftingSubtract=minus;minus.Name="OrdinaryCraftingCountSubtract";', '_craftingSubtract=minus;minus.FocusMode=FocusModeEnum.All;minus.Name="OrdinaryCraftingCountSubtract";')]
for before,after in edits:
    assert s.count(after)==1
    s=s.replace(after,before,1)
assert hashlib.sha256(s.encode()).hexdigest()=="7b6f5365b114f2200e41f7d70bea6ba97c87f4cccee3b51457f2823eec959812"
print("PASS: only existing count buttons become focusable; 1–10 limits, disabled/owner checks and all requests unchanged. Static only.")
