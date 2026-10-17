from pathlib import Path
import hashlib,json,sys
root,out=map(Path,sys.argv[1:]); source=root/'client/Business/BusinessMain.MobileCombatTarget.cs'
s=source.read_text(); a=s.index('    private bool CommitMobileCombatSelection(');b=s.index('    private void ProcessMobileCombatTargetSelection()',a);method=s[a:b].rstrip()
# Only rendering, picker and transport are doubles. The actual production click
# commit method (including repeat-identity checks and request call) is unchanged.
support='''
internal sealed class ExtractedClick
{
 public sealed class Owner { public bool CanUseCombatBasicAttack=true,Pending; public int Calls,Requests;
  public bool TryCastCombatBasicAttack(Entry _) { Calls++; if(Pending)return false; Pending=true;Requests++;return true; }
  public string CombatBasicAttackUnavailableReason(Entry _) => "pending"; }
 public sealed class Scope { public View Project(Entry _) => new(); }
 public sealed class View { public string Name => "target"; }
 public sealed class Entry { public bool Alive=true; public object Creation=new(),Death=new(); }
 public sealed record MobileCombatSelection(Owner Owner,Scope Scope,Entry Entry,object Creation,object Death);
 private sealed class Ui { public string Notice="";public bool Prominent;
  public void SetMobileBootstrapNotice(string text)=>Notice=text;
  public void SetAdventureNotice(string text,bool prominent){Notice=text;Prominent=prominent;} }
 private readonly Ui _ui=new();private MobileCombatSelection? _mobileCombatSelected;
 private bool MobileCombatTargetCurrent(MobileCombatSelection s)=>s.Entry.Alive&&ReferenceEquals(s.Creation,s.Entry.Creation)&&ReferenceEquals(s.Death,s.Entry.Death);
 public bool Click(MobileCombatSelection s)=>CommitMobileCombatSelection(s);
 public string Notice=>_ui.Notice;public bool Prominent=>_ui.Prominent;
'''
out.parent.mkdir(parents=True,exist_ok=True);out.write_text('#nullable enable\n'+support+method+'\n}\n')
receipt={'source':str(source.resolve()),'source_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'method_sha256':hashlib.sha256(method.encode()).hexdigest(),'generated_sha256':hashlib.sha256(out.read_bytes()).hexdigest()};out.with_suffix('.inputs.json').write_text(json.dumps(receipt,indent=2)+'\n');print('EXTRACTED_ACTUAL_CLICK '+json.dumps(receipt))
