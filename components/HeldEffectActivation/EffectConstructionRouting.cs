namespace Jianxia2.SourceComponents;
public enum EffectConstructionRoute { RegisterAC8, RegisterB58, RegisterA98, Immediate }
public readonly record struct ImmediateEffectCall(ActivationRecord Record,ReadOnlyMemory<byte> OriginalItems,int Count,object? Source,int FinalFlag);
public interface IEffectConstructionRouting
{
    int ReadFrame4d4a8a();
    void Register(EffectConstructionRoute route,ActivationRecord record,int argument18,int argument20);
    void Apply70f8ae(ImmediateEffectCall call);
    void ReleaseVirtual8(ActivationRecord record);
}
public sealed partial class ActivationRecord
{
    private bool routingStarted;
    public bool TemporaryReleased {get;private set;}
    public EffectConstructionRoute RouteReached70f662(int argument18,int argument20,ReadOnlyMemory<byte> originalSourceItems,IEffectConstructionRouting calls)
    {
        if(!factoryCreated||!fieldsCompleted||Owned||ConstructionFaulted||routingStarted)throw new InvalidOperationException("NEW complete unpublished, non-replayed construction required.");
        ArgumentNullException.ThrowIfNull(calls);routingStarted=true;
        try
        {
            EffectConstructionRoute route;
            if(constructionArgument28!=0)route=EffectConstructionRoute.RegisterAC8;
            else if(constructionTime10==-1)route=EffectConstructionRoute.RegisterB58;
            else if(constructionTime10>0)route=EffectConstructionRoute.RegisterA98;
            else route=EffectConstructionRoute.Immediate;
            if(route!=EffectConstructionRoute.Immediate)
            {
                if(constructionTime10>0)
                {
                    int before=deadline2C; // native loads before frame getter
                    deadline2C=unchecked(before+calls.ReadFrame4d4a8a());
                }
                calls.Register(route,this,argument18,argument20);
            }
            else
            {
                if(originalSourceItems.Length<Count34*8)throw new ArgumentException("NEW complete live input payload required.");
                // Original uses caller's source pointer, NOT copied record+3C.
                calls.Apply70f8ae(new(this,originalSourceItems,Count34,capturedSource,1));
                calls.ReleaseVirtual8(this);
                TemporaryReleased=true;
            }
            return route;
        }
        catch{ConstructionFaulted=true;throw;}
    }
}
