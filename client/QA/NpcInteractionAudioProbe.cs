using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class NpcInteractionAudioProbe : Node
{
    public override async void _Ready()
    {
        try
        {
            var main=new BusinessMain { WantedEnvelopeProbeOnly=false }; AddChild(main); main.SetProcess(false);
            if(OS.GetEnvironment("NPC_AUDIO_UNAVAILABLE")=="source_missing") await main.RunNpcInteractionAudioMissingSourceAcceptance();
            else await main.RunNpcInteractionAudioAcceptance();
            GetTree().Quit(0);
        }
        catch(Exception error) { GD.PrintErr("NPC_AUDIO_FAILED "+error); GetTree().Quit(1); }
    }
}
