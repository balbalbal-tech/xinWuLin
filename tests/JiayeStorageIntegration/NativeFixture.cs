using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private async Task ExportMergedStorageFixture(TrainingHostFixture source,TrainingHostWire client,AuthRequest auth,uint id,string gender)
    {
        string? configured=Environment.GetEnvironmentVariable("JX2_MERGED_STORAGE_FIXTURE_DIR");if(string.IsNullOrEmpty(configured))return;
        if(OperatingSystem.IsWindows())throw new PlatformNotSupportedException();
        string destination=Path.GetFullPath(configured);if(Path.GetDirectoryName(destination)!="/tmp"||File.Exists(destination)||Directory.Exists(destination))throw new InvalidOperationException("fresh_direct_private_tmp_export_required");
        var movement=await TrainingHostFixture.State(client);Check(!movement.Moving&&movement.Saved,"merged storage export stopped saved movement");
        long ticks=source.Clock.GetTimestamp();string cold=Path.Combine(temporary,"native-storage-cold-verified");CopySave(source.Save,cold);
        await using(var f=new TrainingHostFixture(root,maps,cold,initialClockTicks:ticks))
        {
            await f.Host.StartAsync();await using var c=await f.Login(auth);await TrainingHostFixture.Select(c,id);
            Check((await Lesson(c)).Learned.Select(x=>x.Id).SequenceEqual(new[]{35,36}),"native storage fixture cold verifies genuine both-skill ownership");
            BusinessStore.Validate(f.Host.Store.State);ticks=f.Clock.GetTimestamp();
        }
        byte[] committed=File.ReadAllBytes(Path.Combine(cold,"business-world.json"));var world=JsonSerializer.Deserialize<OnlineState>(committed,BusinessStore.Json)!;BusinessStore.Validate(world);
        var p=world.AdventurePlayers[id];var actor=world.Gameplay.Actors[id];long bag=p.NoviceHunting!.Completions[281].GrantedItem;
        Check(p.HeadgearUse is null&&p.Inventory.BagSlots.Contains(bag)&&p.OrdinaryStorage!.Receipts.Count==0,"native storage fixture is exact unconsumed281 before all storage transfers");
        var mode=UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute;
        Directory.CreateDirectory(destination,mode);string output=Path.Combine(destination,gender),save=Path.Combine(output,"save");Directory.CreateDirectory(output,mode);Directory.CreateDirectory(save,mode);
        void Private(string file,byte[] bytes){File.WriteAllBytes(file,bytes);File.SetUnixFileMode(file,UnixFileMode.UserRead|UnixFileMode.UserWrite);}
        Private(Path.Combine(save,"business-world.json"),committed);
        Private(Path.Combine(output,"auth.json"),JsonSerializer.SerializeToUtf8Bytes(new{username=auth.Username,password=auth.Password,characterId=id,gender}));
        Private(Path.Combine(output,"fixture.json"),JsonSerializer.SerializeToUtf8Bytes(new{schema="headgear-earned-fixture-v1",exportedAtUtc=DateTimeOffset.UtcNow,gender,characterId=id,
            authRelativePath="auth.json",earnedHeadgear=new{bagId=bag,bagCell=p.Inventory.BagSlots.IndexOf(bag),nextInstanceId=p.Inventory.NextInstanceId,task281=p.NoviceHunting.Completions[281],item=p.Inventory.Items[bag],headgearDomainAbsent=true},
            save=new{relativePath="save/business-world.json",sha256=Convert.ToHexString(SHA256.HashData(committed)).ToLowerInvariant(),byteLength=committed.Length},
            clock=new{epochUtc=DateTimeOffset.UnixEpoch,timestampTicks=ticks,timestampFrequency=TimeSpan.TicksPerSecond,utcOffsetTicks=0L,utcNow=DateTimeOffset.UnixEpoch.AddTicks(ticks)},
            ready=new{coldLoginVerified=true,hostDisposed=true,movementStopped=true,craftPending=false,growthPending=false,level=actor.Level,experience=p.Experience,potential=actor.Potential,copper=actor.Economy!.Cash,storageReceiptCount=0,storageEnabledDuringJourney=true,resumeStorageEnabled=true},
            authority="Fresh actual TCP273/35/36 before rabbit promotion, actual279/280/281 and exact cold-verified committed save. No fixture forging, grant injection or RNG reset. No282 claim.",
            fidelity=new{originalGsExecuted=false,originalStoryLuaExecuted=false,pinnedGrowthLuaExecuted=false}},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS merged both-skill earned281 native storage fixture exported privately");
    }
}
