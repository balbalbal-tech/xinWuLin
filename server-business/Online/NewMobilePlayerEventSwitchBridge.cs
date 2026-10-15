using Jianxia2.BusinessScripts;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;

// Explicit callback adapter only; no Host startup/login, watcher enable or Fire wiring.
public sealed class NewMobilePlayerEventSwitchBridge
{
    private sealed class Definitions(PlayerEventDefinitions owner):INewPlayerEventSwitchDefinitions
    {
        public IReadOnlyList<NewPlayerEventSwitchDefinition> Inspect()=>owner.Inspect()
            .Select(x=>new NewPlayerEventSwitchDefinition(x.Name,x.Id,x.PlayerSwitchIndex)).ToArray();
    }
    private readonly NewMobileRuntimeRegistry registry;
    private readonly NewMobileRuntimeHandle player;
    private readonly Definitions definitions;
    private bool initialized;
    public NewMobilePlayerEventSwitchBridge(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle player,PlayerEventDefinitions owner)
    {this.registry=registry??throw new ArgumentNullException(nameof(registry));this.player=player;definitions=new(owner??throw new ArgumentNullException(nameof(owner)));}
    public void InitializeAtD6e97a(){registry.InitializePlayerEventSwitches(player,definitions);initialized=true;}
    private void Guard(){if(!initialized)throw new InvalidOperationException("event_switch_bridge_uninitialized");}
    public int Read(string name){Guard();return registry.ReadPlayerEventSwitch(player,name);}
    public int Increment(string name){Guard();return registry.IncrementPlayerEventSwitch(player,name);}
    public int Decrement(string name){Guard();return registry.DecrementPlayerEventSwitch(player,name);}
}
