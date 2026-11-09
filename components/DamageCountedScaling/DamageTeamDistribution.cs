using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public interface IDamageTeamSlots { short ReadMemberWord(int slot); }
public interface IDamageTeamPlayer { ITeamDamageNpc? ResolveNpc4e3452(); }
public interface ITeamDamageNpc : IHeldDamageNpc
{
    int ReadAttribute(int id);
    int ReadPoolIndex0c();
}
public sealed partial class DamageCountedScaling
{
    public bool TeamStarted {get;private set;}
    public bool TeamCompleted {get;private set;}
    public void ContinueTeamAt5cae3c(ITeamDamageNpc target,
        Func<IDamageTeamSlots?> queryTeam53b546, Func<int> selfPlayer4dcef4,
        Func<int,IDamageTeamPlayer?> lookupPlayer4d4f3c,
        Func<int,int,int> distance4ca0a4,
        Action<ITeamDamageNpc,byte[],int> notify64844a)
    {
        if(Faulted||!ReachedTeamDistribution||TeamStarted)
            throw new InvalidOperationException("Team distribution boundary not reached or already attempted.");
        TeamStarted=true;
        try
        {
            if(Amount>0)
            {
                int packed=target.ReadAttribute(0x16d);
                int budget=unchecked((int)(unchecked(Amount*(long)(packed&0xffff))/100));
                if(packed!=0 && budget>0)
                {
                    var team=queryTeam53b546();
                    if(team is not null)
                    {
                        var recipients=new List<ITeamDamageNpc>(8);
                        int range=(int)((uint)packed>>16);
                        for(int i=0;i<8;i++)
                        {
                            if(team.ReadMemberWord(i)<=0)continue;
                            int compareId=team.ReadMemberWord(i);
                            if(compareId==selfPlayer4dcef4())continue;
                            var player=lookupPlayer4d4f3c(team.ReadMemberWord(i));
                            if(player is null)continue;
                            var candidate=player.ResolveNpc4e3452();
                            if(candidate is null||candidate.ReadAttribute(0x16d)==0)continue;
                            // Native distance re-resolves these pool indices; the retained
                            // recipient remains the earlier candidate, not the re-resolved NPC.
                            int candidateIndex=candidate.ReadPoolIndex0c();
                            int targetIndex=target.ReadPoolIndex0c();
                            int distance=distance4ca0a4(targetIndex,candidateIndex);
                            if(distance>=0&&distance<=range)recipients.Add(candidate);
                        }
                        if(recipients.Count>0)
                        {
                            int share=budget/recipients.Count;
                            if(share==0)share=1;
                            foreach(var recipient in recipients)
                            {
                                recipient.Write60abe0(2,unchecked(-share),1);
                                var packet=new byte[10];packet[0]=0x35;
                                BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(1),recipient.ReadIdentity4b9eca());
                                BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(5),share);
                                notify64844a(recipient,packet,100);
                            }
                            Amount=unchecked(Amount-budget);
                        }
                    }
                }
            }
            TeamCompleted=true;
        }
        catch{Faulted=true;throw;}
    }
    public void ContinueAfterTeamTo5cb2f0(ICountedDamageTarget target)
    {
        if(Faulted||!TeamCompleted||PostManaStarted)
            throw new InvalidOperationException("Completed team distribution required.");
        PostManaStarted=true;
        try{RestoreResourceAt5cb1bb(target);ReachedSeriesMatrix=true;}
        catch{Faulted=true;throw;}
    }
}
