from pathlib import Path
import hashlib,json,sys
root,out=map(Path,sys.argv[1:]); source=root/'client/Business/BusinessMain.MobileCombat.cs'
s=source.read_text(); a=s.index('    private static bool MobileCombatLearned('); b=s.index('    private void ResetMobileCombat()',a); method=s[a:b].rstrip()
out.parent.mkdir(parents=True,exist_ok=True)
out.write_text('#nullable enable\nusing Jianxia2.Shared;\ninternal static class ExtractedUiGate\n{\n'+method+'\n public static bool Learned(OrdinaryCombatState? state,int skill)=>MobileCombatLearned(state,skill);\n}\n')
receipt={'source':str(source.resolve()),'source_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'method_sha256':hashlib.sha256(method.encode()).hexdigest(),'generated_sha256':hashlib.sha256(out.read_bytes()).hexdigest()}
out.with_suffix('.inputs.json').write_text(json.dumps(receipt,indent=2)+'\n'); print('EXTRACTED_UI_GATE '+json.dumps(receipt))
