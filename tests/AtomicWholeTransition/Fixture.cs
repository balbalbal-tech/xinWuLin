using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal sealed class ProposalClock : TimeProvider
{
    internal long Ms=10000;
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Ms);
}
internal sealed class ProposalFixture : IDisposable
{
    internal readonly BusinessStore Store;
    internal readonly ProposalClock Clock=new();
    internal readonly ActiveSkillService Service;
    internal uint Id;
    internal readonly string File;
    internal OnlineState State=>Store.State;
    internal StoredActiveSkillOwner Owner=>State.ActiveSkills[Id];
    internal ProposalFixture(string path,int level=1,LuohanQaProfile? profile=null,uint probability=1,uint bytes=0x010d07)
    {
        Store=new(path);File=Path.Combine(path,"business-world.json");
        const string account="qa35_atomic",name="原子边界";
        State.Accounts.Add(account,new(){Username=account,Salt=Convert.ToBase64String(new byte[16]),PasswordHash=Convert.ToBase64String(new byte[32])});
        var nonce=AdventureInitialPolicy.Digest("atomic-whole-fixture");
        Id=Store.CreateAdventurePlayer(account,AdventureInitialPolicy.CreationKey(account,nonce),nonce,
            AdventureInitialPolicy.RequestDigest(name,AdventureInitialPolicy.AppearanceId,"male"),name,AdventureInitialPolicy.AppearanceId,"male",Clock.GetUtcNow(),(_,_)=>()=>{});
        Service=new(State,Store.Save,Clock,35);
        Service.PrepareWholeQa(Id,level,profile??new(),probability,bytes);
    }
    internal uint AddOwner()
    {
        const string account="qa35_atomic",name="其他角色";
        var nonce=AdventureInitialPolicy.Digest("second-atomic-whole-fixture");
        uint id=Store.CreateAdventurePlayer(account,AdventureInitialPolicy.CreationKey(account,nonce),nonce,
            AdventureInitialPolicy.RequestDigest(name,AdventureInitialPolicy.AppearanceId,"male"),name,AdventureInitialPolicy.AppearanceId,"male",Clock.GetUtcNow(),(_,_)=>()=>{});
        Service.PrepareWholeQa(id,1,new(),1,0x010d07);return id;
    }
    internal ActiveSkillCastRequest Intent()
    {
        var s=Service.Snapshot(Id);return new(){CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,
            TargetId=s.Target!.EntityId,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision,SkillId=35,SkillLevel=s.SkillLevel};
    }
    internal ActiveSkillReply Cast()=>Service.Cast(Id,Intent());
    internal byte[] Bytes()=>PreparedWholeTransition.Serialize(State);
    internal static OnlineState Copy(OnlineState state)=>JsonSerializer.Deserialize<OnlineState>(PreparedWholeTransition.Serialize(state),BusinessStore.Json)!;
    public void Dispose()=>Store.Dispose();
}
