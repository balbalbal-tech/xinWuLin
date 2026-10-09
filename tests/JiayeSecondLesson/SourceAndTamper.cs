using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private void SourceVectors()
    {
        var q=OrdinaryCombatTrainingPolicy.Profile;var rootRow=JiayeSource.Row(36,1);var child=JiayeSource.Row(179,1);
        Check(rootRow.DamageX==75&&rootRow.BurstRaw==8&&rootRow.NextWaitRaw==6&&rootRow.MissileWaitRaw==3&&rootRow.MissileCount==1&&rootRow.UseAr==1&&rootRow.UseRange==160,"pinned36L1 exact raw parameters");
        Check(child.DamageX==75&&child.UseRange==96&&child.SubProbability==0&&child.SubFactor==0&&child.StateProbabilityX==25,"pinned179L1 exact source parameters");
        int hits=0;
        for(uint seed=0;seed<256;seed++)
        {
            var result=LuohanSource.Resolve(rootRow,q,50,seed);
            if(result.Damage is{} damage){Check(damage.Damage==35&&damage.HpAfter==15,"X75 source Type1 chain yields35/HP15");hits++;}
            var sub=LuohanSubSelection.Resolve(child,q,seed);
            var one=LuohanSubSelection.Draw(seed);var two=LuohanSubSelection.Draw(one.Seed);var three=LuohanSubSelection.Draw(two.Seed);
            Check(sub.SelectedSkill==179&&sub.Probability==0&&sub.SeedAfter==three.Seed&&sub.SecondDraw==three.Draw,"P1=P2zero still consumes exact three byte draws;180 unreachable");
        }
        Check(hits>0,"source damage vectors contain real hits");
        foreach(int skill in new[]{34,37,178,180})
        {
            var owner=new StoredActiveSkillOwner{OrdinaryTraining=new(),Learned=new(){[35]=new(35,1,1)}};
            Check(!PlayableSkillRegistry.Owned(owner,skill,1),"registry cannot grant arbitrary root "+skill);
        }
        using var manifest=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"docs/JiayeSecondLesson/SOURCE_MANIFEST.json")));
        foreach(var entry in manifest.RootElement.GetProperty("scripts").EnumerateArray())
        {
            byte[] bytes=File.ReadAllBytes(Path.Combine(root,entry.GetProperty("path").GetString()!));
            Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==entry.GetProperty("sha256").GetString(),"exact original script raw SHA256");
            byte[] prefix=System.Text.Encoding.ASCII.GetBytes("blob "+bytes.Length+"\0");
            Check(Convert.ToHexString(SHA1.HashData(prefix.Concat(bytes).ToArray())).ToLowerInvariant()==entry.GetProperty("gitBlobSha1").GetString(),"exact original Git blob hash");
        }
        scenarios.Add("pinned raw GB18030 script blobs;36/179 sourceL1 arithmetic; byte RNG consumes three draws with no180; closed root registry");
    }
    private void TamperCopies(TrainingHostFixture f,uint id)
    {
        string canonical=f.StateJson();
        void RejectCopy(Action<OnlineState> mutate,string label)
        {
            var copy=JsonSerializer.Deserialize<OnlineState>(canonical,BusinessStore.Json)!;mutate(copy);bool denied=false;
            try{BusinessStore.Validate(copy);}catch(Exception e)when(e is InvalidDataException or JsonException or OverflowException){denied=true;}
            Check(denied,"strict cold graph rejects "+label);
        }
        RejectCopy(s=>s.ActiveSkills[id].SecondLesson=null,"36 without second receipt");
        RejectCopy(s=>s.ActiveSkills[id].SecondLesson!.Receipt.RequestId=s.ActiveSkills[id].OrdinaryTraining!.RequestId,"second receipt reuses first-lesson request ID");
        RejectCopy(s=>s.ActiveSkills[id].Learned.Remove(36),"receipt without36 ownership");
        RejectCopy(s=>s.ActiveSkills[id].Learned[36]=new(36,2,2),"36L2 unsupported");
        RejectCopy(s=>s.ActiveSkills[id].Learned.Add(37,new(37,1,1)),"extra unsupported skill grant");
        RejectCopy(s=>s.AdventurePlayers[id].CombatResources!.Gas++,"gas refill");
        RejectCopy(s=>s.ActiveSkills[id].Whole!.ProbabilitySeed++,"probability reseed");
        RejectCopy(s=>s.ActiveSkills[id].Whole!.ByteSeed++,"byte reseed");
        RejectCopy(s=>{var second=s.ActiveSkills[id].SecondLesson!;second.Receipt.LearnedUnixMs=SecondCombatLessonPolicy.LatestRecordedTime(second.PrefixPlayer,second.PrefixOwner)-1;},"lesson timestamp before retained history");
        RejectCopy(s=>s.ActiveSkills[id].SecondLesson!.Receipt.Intent=s.ActiveSkills[id].SecondLesson!.Receipt.Intent with{LessonSkillId=null},"wrong lesson acquisition intent");
        RejectCopy(s=>{var second=s.ActiveSkills[id].SecondLesson!;second.PrefixOwner.InitialGas=9;second.PrefixOwnerSha256=SecondCombatLessonPolicy.Hash(second.PrefixOwner);},"rehashed forged legacy prefix still fails arithmetic/provenance");
        RejectCopy(s=>{var second=s.ActiveSkills[id].SecondLesson!;second.PrefixPlayer.Experience++;second.PrefixPlayerSha256=SecondCombatLessonPolicy.Hash(second.PrefixPlayer);},"rehashed forged legacy EXP still fails original source replay");
        {
            var altered=JsonSerializer.Deserialize<OnlineState>(canonical,BusinessStore.Json)!;var second=altered.ActiveSkills[id].SecondLesson!;
            var receipts=second.PrefixPlayer.NoviceHunting!.Combat!.Receipts;
            Check(receipts.Count>0,"genuine old live history exists before second lesson");
            receipts[0]=receipts[0] with{TransitionId=Guid.NewGuid().ToString("N")};
            second.PrefixPlayerSha256=SecondCombatLessonPolicy.Hash(second.PrefixPlayer);
            ActiveSkillService.ValidateSecondLessonLegacy(altered,id,second.PrefixPlayer,second.PrefixActor,second.PrefixOwner);
            bool denied=false;
            try{SecondCombatLessonPolicy.Validate(altered,id,altered.ActiveSkills[id]);}
            catch(InvalidDataException e){denied=e.Message=="second_lesson_live_receipt_prefix";if(!denied)throw;}
            Check(denied,"independently valid rehashed old live receipt cannot replace actual current prefix");
        }
        foreach(bool death in new[]{false,true})
        {
            var altered=JsonSerializer.Deserialize<OnlineState>(canonical,BusinessStore.Json)!;var second=altered.ActiveSkills[id].SecondLesson!;
            var old=second.PrefixOwner;long at=second.Receipt.LearnedUnixMs;
            old.Revision++;old.Target.Revision++;old.Whole!.TargetLifecycle.Add(new(death?"external_target_death":"target_despawned",at,old.Target.Hp,death?0:old.Target.Hp,""));
            if(death){old.Whole.ExternalTargetDeath=true;old.Target.Hp=0;old.Target.Lifecycle="dead";}else{old.Whole.TargetPresent=false;old.Target.Lifecycle="despawned";}
            old.Target.Fetters.Clear();old.Target.FetterCount=0;old.Target.StateFlags=0;old.Target.FetterDeadlineMs=0;
            second.PrefixOwnerSha256=SecondCombatLessonPolicy.Hash(old);
            // Explicitly synthetic lifecycle-only negative setup. The historical
            // owner must independently pass the original strict replay first.
            ActiveSkillService.ValidateSecondLessonLegacy(altered,id,second.PrefixPlayer,second.PrefixActor,old);
            bool denied=false;
            try{SecondCombatLessonPolicy.Validate(altered,id,altered.ActiveSkills[id]);}
            catch(InvalidDataException e){denied=e.Message=="second_lesson_target_lifecycle_prefix";if(!denied)throw;}
            Check(denied,"valid rehashed legacy "+(death?"external death":"despawn")+" cannot be reversed in current target");
        }
        RejectCopy(s=>{var cast=s.ActiveSkills[id].Whole!.Casts.First(x=>x.Intent.SkillId==36);cast.Slots[0].DueMs--;},"wrong36 deadline");
        RejectCopy(s=>{var cast=s.ActiveSkills[id].Whole!.Casts.First(x=>x.Intent.SkillId==36);cast.Slots[0].Source=LuohanSource.Row(35,1);},"cloned35 row for36");
        RejectCopy(s=>{var cast=s.ActiveSkills[id].Whole!.Casts.First(x=>x.Intent.SkillId==36);cast.Events[0]=cast.Events[0] with{SourcePresentationId=11069};},"cloned35 presentation bridge");
        string path=Path.Combine(temporary,"cold-second-missing");CopySave(f.Save,path);var node=JsonNode.Parse(canonical)!;
        node["ActiveSkills"]![id.ToString()]!["SecondLesson"]!.AsObject().Remove("PrefixOwnerSha256");File.WriteAllText(Path.Combine(path,"business-world.json"),node.ToJsonString());bool coldDenied=false;
        try{using var invalid=new BusinessStore(path);}catch(Exception e)when(e is JsonException or InvalidDataException){coldDenied=true;}
        Check(coldDenied,"actual cold reader rejects missing required second prefix member");
        scenarios.Add("forged ownership/source/RNG/timing/presentation, independently valid rehashed live receipt fork and lifecycle reversal negatives plus strict actual cold missing-member rejection");
    }
}
