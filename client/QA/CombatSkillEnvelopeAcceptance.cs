using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class CombatSkillEnvelopeAcceptance:Node
{
 public override void _Ready(){try{var main=new BusinessMain{WantedEnvelopeProbeOnly=true};AddChild(main);main.RunCombatSkillControllerAcceptance();GetTree().Quit(0);}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
