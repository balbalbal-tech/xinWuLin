namespace Jianxia2.BusinessHost.CombatTestPassive;

// Ephemeral, single-gate/single-Pump memoization of a completed strict replay.
// A key is sampled again for every lookup and after every replay. The Host
// supplies its existing complete snapshot fingerprint, covering in-place row,
// inventory, source, window and journal/array changes as well as scalar values.
internal sealed record Passive1228PumpReadStamp(object Snapshot,object World,object Owner,
    object Source,object Window,object Journal,object Actor,object Player,object CombatRow,
    string ValueFingerprint,bool Faulted,bool Unpublished,bool SourcesSaved)
{
    internal bool Reusable=>!Faulted&&!Unpublished&&SourcesSaved&&Snapshot is not null&&World is not null&&Owner is not null&&
        Source is not null&&Window is not null&&Journal is not null&&Actor is not null&&Player is not null&&CombatRow is not null&&
        ValueFingerprint is {Length:64}&&ValueFingerprint.All(char.IsAsciiHexDigit);
    internal bool Same(Passive1228PumpReadStamp other)=>
        ReferenceEquals(Snapshot,other.Snapshot)&&ReferenceEquals(World,other.World)&&ReferenceEquals(Owner,other.Owner)&&
        ReferenceEquals(Source,other.Source)&&ReferenceEquals(Window,other.Window)&&ReferenceEquals(Journal,other.Journal)&&
        ReferenceEquals(Actor,other.Actor)&&ReferenceEquals(Player,other.Player)&&ReferenceEquals(CombatRow,other.CombatRow)&&
        ValueFingerprint==other.ValueFingerprint;
}
internal sealed class Passive1228PumpReplayCache:IDisposable
{
    private readonly Dictionary<uint,(Passive1228PumpReadStamp Stamp,PassiveState State)> values=[];
    private bool disposed;
    internal PassiveState Read(uint id,Func<Passive1228PumpReadStamp> readCurrent,Func<PassiveState> fullReplay)
    {
        try
        {
            if(disposed||id==0)throw new InvalidOperationException("passive1228_pump_scope_closed");
            var before=readCurrent();
            if(!before.Reusable)throw new InvalidOperationException("passive1228_pump_source_unavailable");
            if(values.TryGetValue(id,out var prior)&&prior.Stamp.Same(before))return prior.State;
            // Never retain an earlier value while a new validation is pending.
            values.Remove(id);
            var state=fullReplay();
            var after=readCurrent();
            if(!after.Reusable||!before.Same(after)||state.Context.Owner.CharacterId!=id)
                throw new InvalidOperationException("passive1228_pump_source_changed_during_replay");
            if(values.Count>=Passive1228StoredWorld.MaximumOwners)throw new InvalidOperationException("passive1228_pump_owner_capacity");
            values.Add(id,(after,state));return state;
        }
        catch{values.Clear();throw;}
    }
    public void Dispose(){values.Clear();disposed=true;}
}
