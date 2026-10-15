namespace Jianxia2.Server.GS.WalkStep;

public readonly record struct NewPlayerEventSwitchDefinition(string Name,int EventId,int? SwitchIndex);
// A live definitions owner, not a table of assumed Lua4 numeric indices.
public interface INewPlayerEventSwitchDefinitions
{
    IReadOnlyList<NewPlayerEventSwitchDefinition> Inspect();
}
public readonly record struct NewPlayerEventSwitchInspection(ulong PlayerAddress,ulong VectorAddress,ulong CellsAddress,int Length,bool Initialized);

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        private const int EventVectorOffset=0x92e40;
        private byte[]? eventSwitches { get=>data!.EventSwitches; set=>data!.EventSwitches=value; }
        private INewPlayerEventSwitchDefinitions? eventDefinitions { get=>data!.EventDefinitions; set=>data!.EventDefinitions=value; }
        private NewPlayerEventSwitchDefinition[]? eventDefinitionSnapshot { get=>data!.EventDefinitionSnapshot; set=>data!.EventDefinitionSnapshot=value; }
        private ulong EventCellsAddress=>checked(Address+0xf0100); // NEW managed heap reservation, not native pointer restoration.
        private void ConstructEventSwitchStorage()
        {
            // 4d9474 -> 4f452c -> 4fa266: empty vector only, no enabled switches.
            Put64(EventVectorOffset,0);Put64(EventVectorOffset+8,0);Put64(EventVectorOffset+16,0);
        }
        internal void InitializeEventSwitchStorage(INewPlayerEventSwitchDefinitions definitions)
        {
            Live();ArgumentNullException.ThrowIfNull(definitions);
            if(eventDefinitions is not null)throw new InvalidOperationException("event_switch_already_initialized");
            var all=definitions.Inspect().ToArray();
            if(all.Length==0||all.Any(x=>string.IsNullOrEmpty(x.Name)||x.EventId<=0)||
                all.Select(x=>x.Name).Distinct(StringComparer.Ordinal).Count()!=all.Length||all.Select(x=>x.EventId).Distinct().Count()!=all.Length)
                throw new InvalidOperationException("event_definitions_invalid");
            var indices=all.Where(x=>x.SwitchIndex.HasValue).Select(x=>x.SwitchIndex!.Value).Order().ToArray();
            // NEW finite allocation defense; current actual definitions have two switches.
            if(indices.Length>256||!indices.SequenceEqual(Enumerable.Range(1,indices.Length)))
                throw new InvalidOperationException("event_switch_indices_invalid");
            var data=GC.AllocateUninitializedArray<byte>(indices.Length);Array.Clear(data);
            // d6e97a: clear, resize(count,0), then last Player tick=-1.
            eventSwitches=data;eventDefinitionSnapshot=all;eventDefinitions=definitions;
            ulong start=data.Length==0?0:EventCellsAddress;
            Put64(EventVectorOffset,start);Put64(EventVectorOffset+8,checked(start+(ulong)data.Length));
            Put64(EventVectorOffset+16,checked(start+(ulong)data.Length));Put32(0x92e58,uint.MaxValue);
        }
        internal int EventSwitch(string name,int operation)
        {
            Live();var owner=eventDefinitions??throw new InvalidOperationException("event_switch_uninitialized");
            if(!owner.Inspect().SequenceEqual(eventDefinitionSnapshot!))throw new InvalidOperationException("event_definitions_changed");
            var matches=eventDefinitionSnapshot!.Where(x=>x.Name==name).ToArray();
            if(matches.Length!=1)throw new InvalidOperationException("event_name_unknown");
            int? index=matches[0].SwitchIndex;
            if(index is null)return -1; // Original event exists but has no Player switch.
            int i=index.Value-1;byte value=eventSwitches![i];
            // d6ea76 modes1/2 saturate, rather than wrapping at255/0.
            if(operation==1&&value<byte.MaxValue)value++;
            else if(operation==2&&value>0)value--;
            eventSwitches[i]=value;return value;
        }
        internal NewPlayerEventSwitchInspection InspectEventSwitchStorage()
        {Live();return new(Address,checked(Address+EventVectorOffset),eventSwitches is {Length:>0}?EventCellsAddress:0,eventSwitches?.Length??0,eventDefinitions is not null);}
        private void RetireEventSwitchStorage()
        {if(eventSwitches is not null)Array.Clear(eventSwitches);eventSwitches=null;eventDefinitions=null;eventDefinitionSnapshot=null;}
    }
    // Explicit recovered init boundary only. Preparing a Player does not imply this was reached.
    public void InitializePlayerEventSwitches(NewMobileRuntimeHandle handle,INewPlayerEventSwitchDefinitions definitions)
    {lock(gate)ResolvePlayerBacking(handle).Player.InitializeEventSwitchStorage(definitions);}
    public int ReadPlayerEventSwitch(NewMobileRuntimeHandle handle,string name)
    {lock(gate)return ResolvePlayerBacking(handle).Player.EventSwitch(name,0);}
    public int IncrementPlayerEventSwitch(NewMobileRuntimeHandle handle,string name)
    {lock(gate)return ResolvePlayerBacking(handle).Player.EventSwitch(name,1);}
    public int DecrementPlayerEventSwitch(NewMobileRuntimeHandle handle,string name)
    {lock(gate)return ResolvePlayerBacking(handle).Player.EventSwitch(name,2);}
    public NewPlayerEventSwitchInspection InspectPlayerEventSwitches(NewMobileRuntimeHandle handle)
    {lock(gate)return ResolvePlayerBacking(handle).Player.InspectEventSwitchStorage();}
}
