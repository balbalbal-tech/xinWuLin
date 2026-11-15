using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;
internal sealed partial class StarterStoryService
{
    internal void ValidateNoviceNavigation()=>NoviceContacts.Validate(navigation);
    internal NoviceHuntingState? HuntingView(StarterStoryCaller caller)
    {
        if(catalog.Novice is null || !TryContext(caller,out var p,out _,out _))return null;
        var view=new NoviceHuntingState(){CharacterId=p.CharacterId,CharacterGeneration=p.CharacterGeneration,Revision=p.Revision,PositionRevision=p.Revision,
          DamagePolicyId=p.NoviceHunting?.Combat?.PolicyId??"",CombatPromotionRevision=p.NoviceHunting?.Combat?.PromotionRevision??0,Admission279Revision=p.NoviceHunting?.Acceptances.GetValueOrDefault(279)??0,
          PolicyId=NovicePolicy.Id,SourceCatalogSha256=NoviceCatalog.Sha256,Adopted=p.NoviceHunting is not null,QuestAccepted=ActiveSlot(p,279)!=0,QuestCompleted=Complete(p,279),
          AttackDamage=NovicePolicy.AttackDamage,AttackCooldownMs=NovicePolicy.CooldownMs,AttackRange=1.5,ServerUnixMs=time.GetUtcNow().ToUnixTimeMilliseconds(),NextAttackUnixMs=p.NoviceHunting?.NextAttackUnixMs??0,
          Targets=p.NoviceHunting?.Rabbits.Select(r=>new NoviceHuntingTarget(r.Id,1,"小白兔",100,AdventureNavigation.ClientMap,AdventureNavigation.Project(NoviceContacts.RabbitPosition(r.Id)),r.Hp,50,r.Hp==0&&r.DropsTail&&r.PickupRevision==0,r.PickupRevision>0)).ToArray()??[]};
        return PracticeView(p,view);
    }
    private void ApplyNoviceRewards(StoredAdventurePlayer p,LearningActor a,int id,List<StarterStoryEffect> effects)
    {
        var consumed=NovicePolicy.BagItems(p).Where(i=>id==279?NovicePolicy.IsTail(i):id==282&&NovicePolicy.IsVerifiedLoaf(p,i)).OrderBy(i=>i.InstanceId).Take(id==279?5:id==282?1:0).ToArray();
        foreach(var item in consumed){p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(item.InstanceId)]=0;p.Inventory.Items.Remove(item.InstanceId);effects.Add(new("item-consume",id==279?295:294,item.InstanceId,0,item.Name));}
        long before=p.Experience,cash=a.Economy!.Cash!.Value;
        p.Experience=awardExperience(before,id==279?300:500);
        if(p.Experience!=StarterStoryPolicy.AwardExperience(before,id==279?300:500))throw new InvalidDataException("novice_experience_adapter");
        effects.Add(new("experience",id==279?250:251,before,p.Experience));
        long granted=0;
        if(id==279)effects.Add(new("compatibility-omission",7003,0,0,"Unknown source7003 omitted; storage805 remains unavailable; NEW policy"));
        if(id==280){a.Economy.Cash=checked(cash+50);effects.Add(new("cash",245,cash,a.Economy.Cash.Value));}
        if(id==281){granted=GrantNoviceItem(p,2,96,79,"新手头饰包");effects.Add(new("item-grant",256,0,granted,"Original headgear bag; explicit NEW fixed-base use policy available, not native AddItem equivalence"));}
        if(id==282){effects.Add(new("statistic",968,0,1,"MainTask_New21B"));long prior=p.Tasks[3359];p.Tasks[3359]=20;effects.Add(new("task-variable-set",1099,prior,20,"3359"));}
        p.NoviceHunting!.Completions.Add(id,new(id,checked(p.Revision+1),before,p.Experience,cash,a.Economy.Cash.Value,consumed,granted,id==279));
        if(id==279&&storageEnabled)OrdinaryStorage.OrdinaryStoragePolicy.Adopt(p,checked(p.Revision+1));
    }
    private static long GrantNoviceItem(StoredAdventurePlayer p,int genre,int detail,int particular,string name)
    {
        long id=p.Inventory.NextInstanceId;int cell=p.Inventory.BagSlots.IndexOf(0);
        if(id>int.MaxValue||cell<0)throw new InvalidDataException("novice_inventory_capacity");
        p.Inventory.Items.Add(id,new(){InstanceId=id,Generation=1,Genre=genre,Detail=detail,Particular=particular,Name=name,Quantity=1,Weight=0,RequiredLevel=1,EquipmentSlot=0,SourceCatalogSha256=NoviceCatalog.Sha256});
        p.Inventory.BagSlots[cell]=id;p.Inventory.NextInstanceId=checked(id+1);return id;
    }
    internal StarterStoryReply AttackRabbit(StarterStoryCaller caller,int target,int generation,long revision)
    {
        long now=time.GetUtcNow().ToUnixTimeMilliseconds();
        return Execute(caller,revision,(p,a)=>RabbitCode(p,target,generation,false,now),(next,p,a,effects)=>
        {
            var n=p.NoviceHunting!;var r=n.Rabbits.Single(r=>r.Id==target);int before=r.Hp;r.Hp-=NovicePolicy.AttackDamage;
            long nextRevision=checked(p.Revision+1);n.Hits.Add(new(target,nextRevision,now,before,r.Hp));n.NextAttackUnixMs=checked(now+NovicePolicy.CooldownMs);
            effects.Add(new("rabbit-hit",target,before,r.Hp,"NEW passive rabbit fixed10 strike; no native NPC16 damage"));
            if(r.Hp==0){r.DeathRevision=nextRevision;r.ExperienceBefore=p.Experience;p.Experience=Math.Min(StarterStoryPolicy.ExperienceCap,checked(p.Experience+2));r.ExperienceAfter=p.Experience;effects.Add(new("rabbit-death",target,r.ExperienceBefore,r.ExperienceAfter,r.DropsTail?"owned tail available for pickup":"no tail in NEW quota deck"));}
        });
    }
    internal StarterStoryReply PickupRabbit(StarterStoryCaller caller,int target,int generation,long revision)=>Execute(caller,revision,
        (p,a)=>RabbitCode(p,target,generation,true,time.GetUtcNow().ToUnixTimeMilliseconds()),(next,p,a,effects)=>
        {
            var r=p.NoviceHunting!.Rabbits.Single(r=>r.Id==target);r.ItemInstance=GrantNoviceItem(p,2,1,2,"兔尾");r.PickupRevision=checked(p.Revision+1);effects.Add(new("rabbit-pickup",target,0,r.ItemInstance,"actual owned bag instance"));
        });
    private string RabbitCode(StoredAdventurePlayer p,int id,int generation,bool pickup,long now)
    {
        if(catalog.Novice is null||p.NoviceHunting is null)return "novice_hunting_not_adopted";
        if(id is <1 or >NovicePolicy.RabbitCount||generation!=1)return "rabbit_target_stale";
        var r=p.NoviceHunting.Rabbits.Single(r=>r.Id==id);var pos=NoviceContacts.RabbitPosition(id);
        if(!navigation.Contains(pos)||AdventureNavigation.Distance(AdventureNavigation.Project(p.Position),AdventureNavigation.Project(pos))>1.5||!navigation.ContainsSegment(p.Position,pos))return "rabbit_out_of_range";
        if(pickup)return r.Hp!=0||!r.DropsTail?"rabbit_loot_unavailable":r.PickupRevision!=0?"rabbit_already_picked":p.Inventory.FreeCells==0||p.Inventory.NextInstanceId>int.MaxValue?"rabbit_inventory_full":"";
        return r.Hp==0?"rabbit_dead":now<p.NoviceHunting.NextAttackUnixMs?"rabbit_cooldown":"";
    }
}
