using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost.NoviceHunting;
internal sealed class StoredNoviceHunting
{
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public string PolicyId {get;set;}=NovicePolicy.Id;
    [JsonRequired] public string SourceCatalogSha256 {get;set;}=NoviceCatalog.Sha256;
    [JsonRequired] public uint CharacterId {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public Dictionary<int,long> Acceptances {get;set;}=[];
    [JsonRequired] public Dictionary<int,NoviceCompletion> Completions {get;set;}=[];
    [JsonRequired] public List<StoredRabbit> Rabbits {get;set;}=[];
    [JsonRequired] public List<RabbitHit> Hits {get;set;}=[];
    [JsonRequired] public long NextAttackUnixMs {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredLiveRabbitCombat? Combat {get;set;}
}
internal sealed class StoredRabbit
{
    [JsonRequired] public int Id {get;set;}
    [JsonRequired] public int Hp {get;set;}=50;
    [JsonRequired] public bool DropsTail {get;set;}
    [JsonRequired] public long DeathRevision {get;set;}
    [JsonRequired] public long ExperienceBefore {get;set;}
    [JsonRequired] public long ExperienceAfter {get;set;}
    [JsonRequired] public long PickupRevision {get;set;}
    [JsonRequired] public long ItemInstance {get;set;}
}
internal sealed record RabbitHit([property:JsonRequired] int Target,[property:JsonRequired] long Revision,[property:JsonRequired] long UnixMs,[property:JsonRequired] int Before,[property:JsonRequired] int After);
internal sealed record NoviceCompletion([property:JsonRequired] int Task,[property:JsonRequired] long Revision,
    [property:JsonRequired] long ExpBefore,[property:JsonRequired] long ExpAfter,[property:JsonRequired] long CashBefore,[property:JsonRequired] long CashAfter,
    [property:JsonRequired] IReadOnlyList<StoredAdventureItem> Consumed,[property:JsonRequired] long GrantedItem,[property:JsonRequired] bool Omitted7003);
internal static class NovicePolicy
{
    internal const string Id="new-novice279-282-finite-hunting-v1";
    internal const string LoafHash="fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812";
    internal const int RabbitCount=10, AttackDamage=10, CooldownMs=700;
    // Deliberate NEW raw scalar/no-scaling, passive rabbit, fixed10 basic strike and
    // finite ten-animal quota deck (five tails), NOT native RNG or NPC16 damage.
    // No respawn. Server shuffles the five tail cards once at admission and persists.
    internal static bool IsTask(int id)=>id is >=279 and <=282;
    internal static bool TaskDomainValid(StoredAdventurePlayer p)=>p.Tasks is not null &&
        AdventureInitialPolicy.TaskIds.All(p.Tasks.ContainsKey) &&
        p.Tasks.Keys.All(k=>AdventureInitialPolicy.TaskIds.Contains(k)||(p.Quest293Birth is not null&&k==3360)||(p.NoviceHunting is not null&&k==3017)||
            (p.TaskInitializationVersion==1&&(BusinessStore.IsMobileTaskOverrideKey(k)||BusinessStore.IsMobileChatTaskKey(k)||BusinessStore.IsMobileBitTaskKey(k)))) &&
        (p.NoviceHunting is null || p.Tasks.ContainsKey(3017));
    internal static void Adopt(StoredAdventurePlayer p)
    {
        if(p.NoviceHunting is not null || p.StarterTown?.Completions.ContainsKey(278)!=true)throw new InvalidDataException("novice_origin");
        var ids=Enumerable.Range(1,RabbitCount).ToArray();
        System.Security.Cryptography.RandomNumberGenerator.Shuffle(ids.AsSpan());
        var winners=ids.Take(5).ToHashSet();
        p.NoviceHunting=new(){CharacterId=p.CharacterId,Generation=p.CharacterGeneration,Rabbits=Enumerable.Range(1,RabbitCount).Select(id=>new StoredRabbit{Id=id,DropsTail=winners.Contains(id)}).ToList()};
        p.Tasks.Add(3017,0);
    }
    internal static bool IsTail(StoredAdventureItem i)=>Metadata(i,2,1,2,"兔尾",NoviceCatalog.Sha256);
    internal static bool IsHeadgear(StoredAdventureItem i)=>Metadata(i,2,96,79,"新手头饰包",NoviceCatalog.Sha256);
    // Both live turn-in and consumed history require the actual completed craft receipt.
    internal static bool IsVerifiedLoaf(StoredAdventurePlayer p,StoredAdventureItem i)=>IsLoaf(i)&&OrdinaryCrafting.OrdinaryCraftingService.IsOwnedProduct(p,i);
    internal static bool IsLoaf(StoredAdventureItem i)=>Metadata(i,1,1,1,"窝头",LoafHash);
    private static bool Metadata(StoredAdventureItem i,int g,int d,int p,string name,string hash)=>i.Genre==g&&i.Detail==d&&i.Particular==p&&i.Name==name&&i.SourceCatalogSha256==hash&&i.Quantity==1&&i.Weight==0&&i.RequiredLevel==1&&i.EquipmentSlot==0&&i.Generation==1;
    internal static IEnumerable<StoredAdventureItem> BagItems(StoredAdventurePlayer p)=>p.Inventory.BagSlots.Where(id=>id!=0).Select(id=>p.Inventory.Items[id]);
    internal static bool ObjectiveMet(StoredAdventurePlayer p,int task)=>task==279 ? BagItems(p).Count(i=>IsTail(i)&&p.NoviceHunting?.Rabbits.Any(r=>r.ItemInstance==i.InstanceId&&r.PickupRevision>0)==true)>=5 : task==282 && BagItems(p).Any(i=>IsVerifiedLoaf(p,i));
    internal static void Validate(StoredAdventurePlayer p,Func<int,bool> complete,Func<int,int> active)
    {
        var n=p.NoviceHunting;
        if(n is null){if(Enumerable.Range(279,4).Any(id=>complete(id)||active(id)!=0))throw new InvalidDataException("novice_adoption_required");return;}
        if(!((n.Version==1&&n.PolicyId==Id&&n.Combat is null)||(n.Version==2&&n.PolicyId==LiveRabbitPolicy.PolicyId&&n.Combat is not null))||n.SourceCatalogSha256!=NoviceCatalog.Sha256||n.CharacterId!=p.CharacterId||n.Generation!=p.CharacterGeneration||p.StarterTown?.Completions.ContainsKey(278)!=true||n.Acceptances is null||n.Completions is null||n.Acceptances.Count is <1 or >4||!n.Acceptances.ContainsKey(279)||n.Completions.Count>4||n.Acceptances.Keys.Any(id=>!IsTask(id))||n.Completions.Keys.Any(id=>!IsTask(id)))throw new InvalidDataException("novice_schema");
        long last=p.StarterTown.Completions[278].PlayerRevision;
        foreach(int id in Enumerable.Range(279,4))
        {
            bool entered=complete(id)||active(id)!=0;
            if(n.Acceptances.ContainsKey(id)!=entered||n.Completions.ContainsKey(id)!=complete(id))throw new InvalidDataException("novice_receipt_missing");
            if(!entered)continue;
            long acceptance=n.Acceptances[id];if(acceptance<=last||acceptance>p.Revision)throw new InvalidDataException("novice_accept_order");last=acceptance;
            if(!n.Completions.TryGetValue(id,out var c))continue;
            if(c is null||c.Task!=id||c.Revision<=last||c.Revision>p.Revision||c.ExpAfter!=StarterStoryPolicy.AwardExperience(c.ExpBefore,id==279?300:500)||c.CashBefore<0||c.CashAfter!=checked(c.CashBefore+(id==280?50:0))||c.Consumed is null||c.Consumed.Count!=(id==279?5:id==282?1:0)||c.Omitted7003!=(id==279)||((c.GrantedItem>0)!=(id==281)))throw new InvalidDataException("novice_completion");
            if(c.Consumed.Any(i=>i is null)||c.Consumed.Select(i=>i.InstanceId).Distinct().Count()!=c.Consumed.Count||c.Consumed.Any(i=>i is null||i.InstanceId<=0||i.InstanceId>=p.Inventory.NextInstanceId||p.Inventory.Items.ContainsKey(i.InstanceId)||!(id==279?IsTail(i):IsVerifiedLoaf(p,i))))throw new InvalidDataException("novice_consumption");
            if(id==282&&c.Consumed.Any(i=>p.OrdinaryCrafting!.Receipts.Single(r=>r.Status=="completed"&&r.ItemInstanceId==i.InstanceId).TerminalPlayerRevision>=c.Revision))throw new InvalidDataException("novice_loaf_production_order");
            last=c.Revision;
        }
        if(n.Version==1)ValidateRabbits(p,n);else LiveRabbitPolicy.ValidateHunting(p);
        if(n.Completions.TryGetValue(279,out var tailTurnIn)&&tailTurnIn.Consumed.Any(i=>!n.Rabbits.Any(r=>r.ItemInstance==i.InstanceId&&r.PickupRevision>0&&r.PickupRevision<tailTurnIn.Revision)))throw new InvalidDataException("novice_tail_provenance");
        foreach(var i in p.Inventory.Items.Values.Where(i=>i.SourceCatalogSha256==NoviceCatalog.Sha256))
            if(!(IsTail(i)&&n.Rabbits.Any(r=>r.ItemInstance==i.InstanceId&&r.PickupRevision>0)||IsHeadgear(i)&&n.Completions.TryGetValue(281,out var gift)&&gift.GrantedItem==i.InstanceId))throw new InvalidDataException("novice_item_provenance");
    }
    private static void ValidateRabbits(StoredAdventurePlayer p,StoredNoviceHunting n)
    {
        if(n.Rabbits is null||n.Rabbits.Count!=RabbitCount||n.Rabbits.Any(r=>r is null)||!n.Rabbits.Select(r=>r.Id).Order().SequenceEqual(Enumerable.Range(1,RabbitCount))||n.Rabbits.Count(r=>r.DropsTail)!=5||n.Hits is null||n.Hits.Count>50)throw new InvalidDataException("novice_rabbits");
        var hp=Enumerable.Range(1,RabbitCount).ToDictionary(id=>id,_=>50);long rev=n.Acceptances[279],time=0;
        foreach(var h in n.Hits)
        {
            if(h is null||!hp.TryGetValue(h.Target,out var before)||before<=0||h.Before!=before||h.After!=before-AttackDamage||h.Revision<=rev||h.Revision>p.Revision||h.UnixMs<p.CreatedUtc.ToUnixTimeMilliseconds()||h.UnixMs<time+CooldownMs)throw new InvalidDataException("novice_hit_receipt");
            hp[h.Target]=h.After;rev=h.Revision;time=h.UnixMs;
        }
        if(n.NextAttackUnixMs!=(time==0?0:checked(time+CooldownMs)))throw new InvalidDataException("novice_cooldown");
        HashSet<long> instances=[];
        foreach(var r in n.Rabbits)
        {
            var death=n.Hits.SingleOrDefault(h=>h.Target==r.Id&&h.After==0);
            if(r.Hp!=hp[r.Id]||r.DeathRevision!=(death?.Revision??0)||r.ExperienceBefore<0||r.ExperienceAfter!=(death is null?0:Math.Min(StarterStoryPolicy.ExperienceCap,checked(r.ExperienceBefore+2)))||death is null&&r.ExperienceBefore!=0||r.PickupRevision<0||r.PickupRevision>p.Revision||r.ItemInstance<0||(r.PickupRevision>0)!=(r.ItemInstance>0)||r.PickupRevision>0&&(!r.DropsTail||death is null||r.PickupRevision<=r.DeathRevision||r.ItemInstance>=p.Inventory.NextInstanceId||!instances.Add(r.ItemInstance)))throw new InvalidDataException("novice_death_pickup");
            if(r.ItemInstance>0&&p.Inventory.Items.TryGetValue(r.ItemInstance,out var held)&&!IsTail(held))throw new InvalidDataException("novice_tail_binding");
            if(r.ItemInstance>0&&!p.Inventory.Items.ContainsKey(r.ItemInstance)&&!(n.Completions.TryGetValue(279,out var c)&&c.Consumed.Any(i=>i.InstanceId==r.ItemInstance)))throw new InvalidDataException("novice_tail_missing");
        }
        var revisions=n.Acceptances.Values.Concat(n.Completions.Values.Select(c=>c.Revision)).Concat(n.Hits.Select(h=>h.Revision)).Concat(n.Rabbits.Where(r=>r.PickupRevision>0).Select(r=>r.PickupRevision)).ToArray();
        if(revisions.Distinct().Count()!=revisions.Length)throw new InvalidDataException("novice_revision_collision");
    }
}
