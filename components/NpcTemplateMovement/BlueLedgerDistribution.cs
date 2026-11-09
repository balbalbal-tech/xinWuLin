namespace Jianxia2.SourceComponents;
public interface IBlueDistributionActor
{
    int Eligible4b9eee(); IBlueDistributionPlayer? Resolve5ffb94();
    short ReadLevelD6(); void Apply5c3346(int amount,int mode);
}
public interface IBlueDistributionPlayer
{
    int Mode53a262(); int Value4dcef4(); int ReadBonus6874();
    void Dispatch53afb8(int value,int amount,IBlueDistributionOwner owner);
    int GateAaa11c(); int HalfAaa0e8();
}
public interface IBlueDistributionOwner
{
    int Flags4d48e2(int mask); short ReadLevelD6();
}
public interface IBlueDistributionCalls
{
    IBlueDistributionOwner ReadOwnerA8();
    int Rate4cdce8(int actorLevel,int ownerLevel,int bonus);
}
public static class BlueLedgerDistribution
{
    // Complete normal control flow of 5e1c06, not its opaque callees or caller admission.
    public static void Run5e1c06(IBlueDistributionActor actor,int amount,IBlueDistributionCalls calls)
    {
        if(actor.Eligible4b9eee()==0)return;
        var player=actor.Resolve5ffb94();if(player is null)return;
        if(player.Mode53a262()==1)
        {
            var owner=calls.ReadOwnerA8();int value=player.Value4dcef4();
            player.Dispatch53afb8(value,amount,owner);return;
        }
        int adjusted;
        if(calls.ReadOwnerA8().Flags4d48e2(0x4000)!=0)adjusted=amount;
        else
        {
            int bonus=player.ReadBonus6874();
            int ownerLevel=calls.ReadOwnerA8().ReadLevelD6();
            int actorLevel=actor.ReadLevelD6();
            int rate=calls.Rate4cdce8(actorLevel,ownerLevel,bonus);
            adjusted=unchecked(rate*amount)/100;
        }
        if(player.GateAaa11c()!=0)return;
        if(player.HalfAaa0e8()!=0)adjusted/=2;
        actor.Apply5c3346(Math.Max(1,adjusted),1);
    }
}
