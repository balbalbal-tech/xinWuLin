from pathlib import Path
import hashlib
s = Path('client/UI/GameUi.OrdinaryCrafting.cs').read_text()
new = 'if(p.Bind("$jiBenBtn", () =>\n        {\n            // A retired crafting tab must not toggle or replace a newer skills panel.\n            if (OrdinaryCraftingOpen && ReferenceEquals(_craftingPanel, p) &&\n                ReferenceEquals(_sourcePanel, p) && GodotObject.IsInstanceValid(p) &&\n                !p.IsQueuedForDeletion() && p.IsInsideTree() && p.IsVisibleInTree())\n                OrdinarySkillsOpenRequested?.Invoke();\n        }, "OrdinaryCombatBasicTab") is {} basic) basic.Disabled=false;'
old = 'if(p.Bind("$jiBenBtn",()=>OrdinarySkillsOpenRequested?.Invoke(),"OrdinaryCombatBasicTab") is {} basic)basic.Disabled=false;'
assert s.count(new) == 1
assert hashlib.sha256(s.replace(new, old, 1).encode()).hexdigest() == '6954b985a2cc14c9783065dcbd7ae9f2092c1a0e2bac294f0edfaee028f58098'
guard = 'OrdinaryCraftingOpen && ReferenceEquals(_craftingPanel, p) &&\n                ReferenceEquals(_sourcePanel, p) && GodotObject.IsInstanceValid(p) &&\n                !p.IsQueuedForDeletion() && p.IsInsideTree() && p.IsVisibleInTree()'
assert s.count(guard) == 2, 'Basic and life tabs must use the same current-panel gate'
print('PASS: basic tab uses the existing life-tab ownership gate; rest of production source unchanged. Static only.')
