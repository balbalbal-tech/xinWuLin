using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

internal static class WireAndPages
{
    private const long MaximumRevision=1_000_000_000,MaxUnixMs=253402300799999;
    private static readonly string Token=new('f',32);
    private static CombatTestSkillView Skill(CombatTestSkillSnapshot s)=>new(s.SkillId,s.Name,s.Faction,s.Route,s.Level,s.MaxLevel,s.Executable,s.UnavailableCode,"source mask",s.SourceClientSkillId??0,s.Type==3,1,s.WeaponRequirement,s.ExecutionKind,s.VisualCoverage);
    private static CombatTestSkillPage Page(CombatTestState s,string session)=>new(s.CharacterId,s.Generation,session,s.SkillCatalogSha256,s.LearnedSkillsSha256,s.SkillPage,s.SkillPageCount,s.LearnedSkillCount,s.Skills.Select(Skill).ToArray());
    private static CombatTestReply Reply(CombatTestState s,bool wide)=>new(){RequestId=Token,RequestOpcode=CombatTestOp.StateRequest,Accepted=!wide,Saved=!wide,WasReplay=false,Code=wide?new string('错',256):"",State=s};
    internal static void Run(Fixture f,Action<bool,string> check,string output)
    {
        var first=f.View();WorldSyncWireBudget.Run(first,Widen(first),check,output);int total=CombatTestCatalog.Definitions.Count;
        // Source-closed bound: 19 original one-time equipment + 2 one-time appearance
        // weapons + three 990-stock potion types, max stack99 and refill existing first.
        // The 64 bag cells alone are not a reachable authorization to mint extra items.
        check(CombatTestItemPins.Items.Count(d=>!d.IsPotion)==19&&CombatTestAppearanceWeaponCatalog.Pins.Count==2&&
            CombatTestItemPins.Items.Count(d=>d.IsPotion)==3&&CombatTestItemPins.Items.Where(d=>d.IsPotion).All(d=>d.MaximumStack==99)&&CombatTestItemPolicy.PotionStock==990,"closed51_item_bound_source");
        check(first.Items.Count==51&&first.Items.Count(i=>i.Genre==1)==30&&first.Items.Count(i=>i.Genre==0)==21,"real_legal_max51_issued_inventory");
        check(total==1245&&first.LearnedSkillCount==total&&first.SkillPageCount==(total+15)/16&&first.SkillPageCount==78,"all1245_across78_dense_pages");
        var buffer=new CombatTestSkillPageBuffer();var pages=new List<CombatTestState>();var measurements=new List<object>();int maximum=0;
        for(int page=0;page<first.SkillPageCount;page++)
        {
            var state=f.Service.View(f.Caller,page)??throw new InvalidDataException("page_missing");pages.Add(state);
            check(state.Skills.Count==Math.Min(16,total-page*16)&&state.SkillPage==page,"exact_page_"+page);
            check(buffer.Observe(Page(state,"before-reconnect")),"assemble_page_"+page);
            if(page+1<first.SkillPageCount)check(buffer.Complete is null,"no_partial_book_"+page);
            foreach(bool wide in new[]{false,true})
            {
                var view=wide?Widen(state):state;byte[] raw=WireJson.Encode(Reply(view,wide));maximum=Math.Max(maximum,raw.Length);
                measurements.Add(new{page,wide,bytes=raw.Length,sha256=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant(),
                    skillBytes=WireJson.Encode(view.Skills).Length,itemBytes=WireJson.Encode(view.Items).Length,monsterBytes=WireJson.Encode(view.Combat!.Monsters).Length,eventBytes=WireJson.Encode(view.Combat.Events).Length});
                check(raw.Length<=63531,"wire_with_2000byte_headroom_"+page+"_"+wide);
                using var stream=new MemoryStream(FrameCodec.Encode(CombatTestOp.Reply,raw));var packet=FrameCodec.ReadAsync(stream).GetAwaiter().GetResult();
                check(packet is not null&&packet.Payload.SequenceEqual(raw)&&stream.Position==stream.Length,"actual_frame_roundtrip_"+page+"_"+wide);
                check(CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,raw),out var reply)&&reply.State!.Combat!.Monsters.Count==80,"actual_client_envelope_"+page+"_"+wide);
            }
        }
        check(buffer.Complete?.Count==1245&&buffer.NextMissingPage==-1&&buffer.Complete.Select(s=>s.SkillId).Order().SequenceEqual(CombatTestCatalog.Definitions.Select(s=>s.SkillId).Order()),"whole_learned_hash_complete");
        var book=new CombatTestSkillBook();check(book.Observe(new(first.CharacterId,first.Generation,first.Revision,"before-reconnect",true,0,buffer.Complete!)),"book_receives_all1245");
        check(book.Select(35)&&book.Bind(0)&&book.Bindings[0]?.SkillId==35,"original_hud_skill35_binding");
        check(buffer.Observe(Page(pages[0],"after-reconnect"))&&buffer.Complete is null&&buffer.ReceivedPages==1,"reconnect_discards_incomplete_old_owner_pages");
        foreach(var state in pages.AsEnumerable().Reverse())check(buffer.Observe(Page(state,"after-reconnect")),"reverse_reconnect_page_"+state.SkillPage);
        check(buffer.Complete?.Count==1245&&buffer.ExpectedPages==78,"reconnect_all78_complete");
        var duplicate=Page(pages[0],"after-reconnect");check(buffer.Observe(duplicate),"identical_repeat_page_idempotent");
        check(!buffer.Observe(duplicate with{Skills=duplicate.Skills.Select((s,n)=>n==0?s with{Level=2}:s).ToArray()}),"conflicting_repeat_page_rejected");
        buffer.Clear();check(buffer.Complete is null&&buffer.ReceivedPages==0,"restart_resets_page_collection");
        foreach(var state in pages)check(buffer.Observe(Page(state,"restarted")),"restart_page_"+state.SkillPage);
        check(buffer.Complete?.Count==1245,"restart_all_skills_complete");
        // Same learned identity with historical48 versus dense16 must never combine.
        var old=Page(first,"same-session") with{PageCount=(total+47)/48,Skills=pages.Take(3).SelectMany(p=>p.Skills).Select(Skill).ToArray()};
        check(buffer.Observe(old)&&buffer.Complete is null&&buffer.ExpectedPages==26,"legacy48_layout_separate_identity");
        check(buffer.Observe(Page(first,"same-session"))&&buffer.ExpectedPages==78&&buffer.ReceivedPages==1,"dense16_layout_invalidates_legacy_pages");
        File.WriteAllText(Path.Combine(output,"WIRE_PAGES_RESULT.json"),JsonSerializer.Serialize(new{passed=true,maximumPayload=maximum,frameLimit=65531,headroom=65531-maximum,
            actualInventoryCount=51,monsterCount=80,skillCount=1245,pages=78,packetCount=measurements.Count,measurements,
            scope="actual max-stock saved fixture plus conservative independently widened numeric wire stress; widened stress is not a persisted gameplay state"},new JsonSerializerOptions{WriteIndented=true}));
    }
    private static CombatTestState Widen(CombatTestState s)
    {
        var c=s.Combat!;var monsters=c.Monsters.Select(m=>m with{Generation=1_000_000,Revision=MaximumRevision,Hp=m.MaxHp,Lifecycle="alive"}).ToArray();
        var events=Enumerable.Range(0,CombatTestDeployment.FieldEventTail).Select(n=>new CombatTestCombatEvent(MaximumRevision-7+n,Token,"Retaliation",int.MaxValue,10000,monsters[n].EntityId,
            1_000_000,1_000_000_000,1_000_000_000,1_000_000_000,1_000_000_000,1_000_000_000,1_000_000_000,1_000_000_000,MaxUnixMs)).ToArray();
        return s with{CharacterId=uint.MaxValue,Generation=int.MaxValue,ActorRevision=MaximumRevision,PlayerRevision=MaximumRevision,Revision=MaximumRevision,
            Potential=long.MaxValue,NextLevelExperience=long.MaxValue,Hp=1_000_000_000,MaxHp=1_000_000_000,Mana=1_000_000_000,MaxMana=1_000_000_000,Stamina=1_000_000_000,MaxStamina=1_000_000_000,
            MenuToken=Token,MenuExpiresUnixMs=MaxUnixMs,InventoryFreeCells=64,InventoryWeight=100000,InventoryMaximumWeight=100000,CombatManaCost=1000,CombatStaminaCost=1000,CombatCooldownMs=60000,
            Menu=s.Menu.Select(m=>m with{Enabled=false}).ToArray(),Skills=s.Skills.Select(m=>m with{CooldownMs=m.CooldownMs.HasValue?60000:null}).ToArray(),
            Items=s.Items.Select((m,n)=>m with{InstanceId=int.MaxValue-n,BagCell=63,Quantity=m.MaximumStack,CooldownUntilUnixMs=MaxUnixMs,CanEquip=false,CanUnequip=false,CanUse=false,UnavailableCode="combat_test_potion_resources_full"}).ToArray(),
            Combat=c with{ServerTimeMs=MaxUnixMs,CooldownUntilMs=MaxUnixMs,LastEventId=MaximumRevision,Monsters=monsters,Events=events,Differences=c.Differences+new string('测',200)}};
    }
}
