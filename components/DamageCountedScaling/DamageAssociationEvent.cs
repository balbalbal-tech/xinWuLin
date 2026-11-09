namespace Jianxia2.SourceComponents;
public readonly record struct AssociationEventArguments(int SkillId,int SignedLevel,
    IAssociationNpcIdentity Source,IAssociationNewNpc Target,int EventType,int Extra0,int Extra1);
public sealed partial class DamageAssociationRegistration
{
    private IAssociationNpcIdentity? boundSource;
    private ushort boundSkill;
    private byte boundLevel;
    public bool EventStarted {get;private set;}
    public bool EventDispatched868b00 {get;private set;}
    public bool ReachedCallerReturn1 {get;private set;}
    public void ContinueEventAt94f60e(Func<int,int> query76997c,
        Func<int,object?> lookupItem4f3e80,Action<AssociationEventArguments> dispatch868b00)
    {
        if(Faulted||!ReachedAssociationEvent94f60e||EventStarted)
            throw new InvalidOperationException("Association event boundary not reached or replayed.");
        EventStarted=true;
        try
        {
            int itemIndex=query76997c(11);
            if(itemIndex>0 && lookupItem4f3e80(itemIndex) is not null)
            {
                dispatch868b00(new(boundSkill,unchecked((sbyte)boundLevel),boundSource!,boundNpc!,10,-1,-1));
                EventDispatched868b00=true;
            }
            // Native caller returns1 even when the equipment/pool gate did not dispatch.
            ReachedCallerReturn1=true;
        }
        catch{Faulted=true;throw;}
    }
}
