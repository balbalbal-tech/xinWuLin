using System.Text.Json;
using Jianxia2.Server.GS.PassiveRegeneration1228;
using Jianxia2.Server.GS.PassiveAdmission1228;

static class Program
{
    private static int _checks;
    private static readonly ExecutionPurpose Mode = ExecutionPurpose.OracleFixture;
    private static Known<T> K<T>(T value) => new(value, InputOrigin.OracleFixture, "explicit source-derived test input, not a deployed character");
    private static Known<T> S<T>(T value) => new(value, InputOrigin.OriginalSourceEstablished, "synthetic source-label validator test, not production proof");
    private static Known<T> H<T>(T value) => new(value, InputOrigin.ExistingHostInvariant, "test actor's actual managed state");
    private static OwnerInputs Owner() => new(K(true), K(true), K(true), K(true));
    private static ActivationInputs Activation(int level) => new(K(true), K(true), K(true), K(level), K(8));
    private static NativeSelfProfile Profile(Pinned1228Catalog catalog, int attack = 0) => new()
    {
        SourceCatalogBinding=K(catalog.Binding),CurrentHpSlot2=H(500),ActorIndex=K(1),ActorPoolCapacity=K(100),
        ActorUniqueId=K(1234),PlayerIndex=K(17),RegionAt74=K(0),SameActorPlayerBinding=K(true),KindAt15c=K(1),
        ActionAt140=K(0),Flags1448=K(0),DenyGroupSlot1e6=K(0),AllowGroupSlot1e7=K(0),
        EquippedItemType2=K(0),EquippedItemType11=K(0),TriggerRecordCount52d8=K(0),StateModifierEntryCount1228=K(0),
        StackingHistoryCountB20=K(0),SkillComboCountB84=K(0),AttackLowerSlot1e=K(attack),AttackUpperSlot1f=K(attack),
        ForceMaximumAttackSlotB6=K(0),MaximumAttackProbabilitySlotDb=K(0),AverageAttackProbabilitySlotD8=K(0),
        SkillLevelModifier1228=K(NativeIntLookup.Missing())
    };
    private static void Eq<T>(T expected,T actual,string name)
    { _checks++;if(!EqualityComparer<T>.Default.Equals(expected,actual))throw new Exception($"{name}: expected {expected}, actual {actual}"); }
    private static void Denied(string code,Action action)
    { try{action();}catch(Unsupported1228Input e){Eq(code,e.Code,"rejection");return;}throw new Exception("Expected "+code); }

    public static void Main(string[] args)
    {
        if(args.Length!=1)throw new ArgumentException("Pass the verified source directory");
        var catalog=Pinned1228Catalog.Load(args[0]);
        Levels(); Randoms(); Receiver(catalog); OwnershipAndHp(catalog);
        Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=_checks,
            original_gs_executed=false,production_host_integrated=false,scope="source admission producer and frozen owner/HP composition",complete_skills=0}));
    }

    private static void Levels()
    {
        for(int level=1;level<=8;level++)
        {
            var missing=Recovered_Level1228.Resolve(level,K(NativeIntLookup.Missing()),Mode);
            Eq(level,missing.ReturnedEffective,"observed map miss");Eq(8,missing.SourceMaximum,"all cap selectors default8");
            Eq(true,missing.SupportedByFrozenKernel,"unmodified level supported");
            var zero=Recovered_Level1228.Resolve(level,K(NativeIntLookup.Found(0)),Mode);
            Eq(missing,zero,"explicit zero and native lookup miss agree");
        }
        var lower=Recovered_Level1228.Resolve(8,K(NativeIntLookup.Found(-1)),Mode);
        Eq(7,lower.SourceMaximum,"negative modifier changes max");Eq(7,lower.ReturnedEffective,"negative effective modifier");
        var positive=Recovered_Level1228.Resolve(1,K(NativeIntLookup.Found(1)),Mode);
        Eq(9,positive.SourceMaximum,"native cap is not silently clamped8");Eq(2,positive.ReturnedEffective,"positive modifier actual effective");
        Eq(false,positive.SupportedByFrozenKernel,"frozen source max domain explicit");
        var below=Recovered_Level1228.Resolve(1,K(NativeIntLookup.Found(-2)),Mode);
        Eq(-1,below.ReturnedEffective,"native no lower clamp");Eq((byte)255,below.StoredEffectiveByte,"native effective byte truncation");
        var overflow=Recovered_Level1228.Resolve(1,K(NativeIntLookup.Found(int.MaxValue)),Mode);
        Eq(int.MinValue,overflow.ReturnedEffective,"signed minimum after source wrap");Eq((byte)0,overflow.StoredEffectiveByte,"overflow diagnostic byte");
        Denied("unknown_native_modifier_find1228",()=>Recovered_Level1228.Resolve(1,null,Mode));
        Denied("invalid_native_modifier_lookup",()=>Recovered_Level1228.Resolve(1,K(new NativeIntLookup(false,0)),Mode));
        Denied("native_origin_required_modifier_find1228",()=>Recovered_Level1228.Resolve(1,H(NativeIntLookup.Missing()),ExecutionPurpose.SourceFaithfulHost));
    }

    private static void Randoms()
    {
        foreach(uint seed in new uint[]{0,1,0x7fffffff,0x80000000,0xffffffff,123456789})
        {
            var random=new Recovered_GlobalLcg(K(seed),Mode);ulong expected=seed;
            for(int i=0;i<32;i++)
            {
                expected=(expected*3877+29573)%4294967296UL;
                var draw=random.Next(100,"independent widened arithmetic oracle");
                Eq((uint)expected,draw.After,"LCG widened oracle");Eq((uint)(expected%100),draw.Value,"unsigned modulo");
            }
            uint before=random.Seed;Eq(0U,random.Next(0,"bound zero").Value,"zero bound result");Eq(before,random.Seed,"zero bound consumes no seed");
        }
        Denied("native_origin_required_global_lcg_seed",()=>new Recovered_GlobalLcg(H(1U),ExecutionPurpose.SourceFaithfulHost));
    }

    private static void Receiver(Pinned1228Catalog catalog)
    {
        var p=Profile(catalog);var port=new Port();var random=new Recovered_GlobalLcg(K(1U),Mode);
        var result=New_FiniteSelfAdmission.Evaluate(catalog,p,1,random,port,Mode);
        Eq(ReceiverDisposition.Admitted,result.Disposition,"ordinary self admitted");Eq(3,result.RandomDraws.Count,"zero attack path3 draws");
        Eq(InputOrigin.OracleFixture,result.Activation!.ActorReceiverAdmitted!.Origin,"fixture result cannot become source-host evidence");
        Eq(1234,port.LastSourceUid,"real sourceUID field written");Eq(1,port.IteratorResets,"empty trigger iterator reset");
        Eq(true,result.RandomDraws[1].Site.Contains("ID6"),"percent probability first");Eq(true,result.RandomDraws[2].Site.Contains("ID4"),"point probability second");
        Check(p with{KindAt15c=K(11)},ReceiverDisposition.NativeRejected,0,"kind11");
        Check(p with{ActionAt140=K(5),LevelFlags1=K(0)},ReceiverDisposition.NativeRejected,0,"action5");
        Check(p with{ActionAt140=K(6),LevelFlags1=K(0x10)},ReceiverDisposition.Admitted,3,"action6 special bit10");
        Check(p with{Flags1448=K(0x200)},ReceiverDisposition.NativeRejected,0,"flag200");
        Check(p with{Flags1448=K(0x80000)},ReceiverDisposition.Admitted,3,"Type3 skips nonpassive80000 block");
        Check(p with{KindAt15c=K(6)},ReceiverDisposition.NativeRejected,1,"kind6 after first RNG");
        Check(p with{KindAt15c=K(8)},ReceiverDisposition.NativeRejected,1,"kind8 after first RNG");
        Check(p with{DenyGroupSlot1e6=K(5),DeniedSkillsInSelectedGroup=K(new[]{3,1228})},ReceiverDisposition.NativeRejected,0,"blacklist match");
        Check(p with{DenyGroupSlot1e6=K(5),DeniedSkillsInSelectedGroup=K(Array.Empty<int>())},ReceiverDisposition.Admitted,3,"missing blacklist group accepts");
        Check(p with{AllowGroupSlot1e7=K(5),AllowedSkillsInSelectedGroup=K(Array.Empty<int>())},ReceiverDisposition.NativeRejected,0,"missing whitelist group rejects");
        Check(p with{AllowGroupSlot1e7=K(5),AllowedSkillsInSelectedGroup=K(new[]{1228})},ReceiverDisposition.Admitted,3,"whitelist match");
        Check(Profile(catalog,50),ReceiverDisposition.Admitted,5,"equal positive attack preserves DB andD8 draws");
        Check(Profile(catalog,50) with{ForceMaximumAttackSlotB6=K(-1)},ReceiverDisposition.Admitted,3,"nonzero B6 bypasses both probability draws");
        Check(Profile(catalog,50) with{MaximumAttackProbabilitySlotDb=K(100)},ReceiverDisposition.Admitted,4,"DB success skipsD8 draw");
        foreach(var (bad,code) in new (NativeSelfProfile,string)[]
        {
            (p with{EquippedItemType2=null},"unknown_native_equipment_type2_outside_unarmed_profile"),
            (p with{EquippedItemType2=K(99)},"equipment_type2_outside_unarmed_profile"),
            (p with{TriggerRecordCount52d8=K(1)},"trigger_records_unclosed"),
            (p with{StateModifierEntryCount1228=K(1)},"state_modifiers1228_unclosed"),
            (p with{StackingHistoryCountB20=K(1)},"stacking_history_unclosed"),
            (p with{SkillComboCountB84=K(1)},"skill_combo_callbacks_unclosed"),
            (p with{AttackUpperSlot1f=K(1)},"attack_range_requires_unclosed_libc_random_or_numeric_domain"),
            (p with{CurrentHpSlot2=H(0)},"source_post_state_death_callbacks_unclosed"),
            (p with{SourceCatalogBinding=K("different")},"current_native_profile_catalog_mismatch"),
            (p with{SkillLevelModifier1228=K(NativeIntLookup.Found(1))},"resolved_levels_outside_frozen_kernel_domain")
        })
        {
            var rejectedPort=new Port();var seed=new Recovered_GlobalLcg(K(17U),Mode);
            Denied(code,()=>New_FiniteSelfAdmission.Evaluate(catalog,bad,1,seed,rejectedPort,Mode));
            Eq(17U,seed.Seed,"unsupported profile preflight keeps RNG");Eq(0,rejectedPort.IteratorResets,"unsupported profile no source side effect");
        }
        Denied("fixture_random_cannot_enter_source_host",()=>New_FiniteSelfAdmission.Evaluate(catalog,p,1,
            new Recovered_GlobalLcg(K(1U),Mode),new Port(),ExecutionPurpose.SourceFaithfulHost));
        Denied("native_origin_required_source_catalog_binding",()=>New_FiniteSelfAdmission.Evaluate(catalog,p with{SourceCatalogBinding=H(catalog.Binding)},1,
            new Recovered_GlobalLcg(S(1U),ExecutionPurpose.SourceFaithfulHost),new Port(),ExecutionPurpose.SourceFaithfulHost));
        var failure=new Port{ThrowOnSourceUid=true};var advanced=new Recovered_GlobalLcg(K(1U),Mode);
        try{New_FiniteSelfAdmission.Evaluate(catalog,p,1,advanced,failure,Mode);throw new Exception("Expected injected failure");}
        catch(IOException){Eq(33450U,advanced.Seed,"native first RNG retained on later port failure");Eq(1,failure.IteratorResets,"source iterator write prefix retained");}

        void Check(NativeSelfProfile input,ReceiverDisposition expected,int drawCount,string name)
        {var r=New_FiniteSelfAdmission.Evaluate(catalog,input,1,new Recovered_GlobalLcg(K(1U),Mode),new Port(),Mode);Eq(expected,r.Disposition,name);Eq(drawCount,r.RandomDraws.Count,name+" draw count");}
    }

    private static void OwnershipAndHp(Pinned1228Catalog catalog)
    {
        var owned=New_Passive1228Owner.CreateEmpty(K(new Contributions(0,0)),K(true),Owner(),Mode);
        owned.Learn(Owner(),Activation(1)); // Explicit admitted existing-state fixture, not a fresh account grant.
        var port=new Port{ObserveAggregate=()=>owned.State.Aggregate};
        var random=new Recovered_GlobalLcg(K(1U),Mode);
        var adapter=new New_ExistingPassiveAdapter(catalog,owned,random,port);
        var refreshed=adapter.RefreshExisting(Profile(catalog),Owner());
        Eq("existing_replaced",refreshed.RecordChange!.Disposition,"real owner receives source admission");
        Eq(new Contributions(25,1),adapter.State.Aggregate,"no double contribution on refresh");
        Eq(17,port.ScriptPlayerIndex,"source empty callback context assignment");
        Eq(@"\script\global\skill_process_callback_s.lua",port.ScriptIdentity,"independent player script identity write");
        Eq("reset,uid,player,script",string.Join(',',port.Events),"accepted source context write order");
        adapter.ConsumeAcceptedSharedFrame();Eq(535,port.CurrentHp,"composed admission owner and actual HP write");
        var checkpoint=JsonSerializer.Deserialize<OwnerCheckpoint>(JsonSerializer.Serialize(adapter.Capture()))!;
        uint before=random.Seed;
        owned=New_Passive1228Owner.Restore(checkpoint,Owner(),K(true),Mode);
        adapter=new(catalog,owned,random,port);
        Eq(before,random.Seed,"NEW managed load consumes no activation RNG");
        Eq(new Contributions(25,1),owned.State.Aggregate,"NEW managed load does not implicitly apply");
        port.Frame=360;adapter.ConsumeAcceptedSharedFrame();Eq(570,port.CurrentHp,"second shared phase after load");
        adapter.Forget(Owner());port.Frame=540;adapter.ConsumeAcceptedSharedFrame();Eq(570,port.CurrentHp,"forget stops real HP contribution");
        Denied("actual_learned1228_owner_required",()=>new New_ExistingPassiveAdapter(catalog,owned,random,port));
        // Native receiver rejection leaves a direct-refresh record intact, yet
        // Type3's apply wrapper still reaches the empty effect callback context.
        owned=New_Passive1228Owner.CreateEmpty(K(new Contributions(0,0)),K(true),Owner(),Mode);owned.Learn(Owner(),Activation(1));
        port=new Port{ObserveAggregate=()=>owned.State.Aggregate};adapter=new(catalog,owned,random,port);
        var reject=adapter.RefreshExisting(Profile(catalog) with{Flags1448=K(0x200)},Owner());
        Eq(ReceiverDisposition.NativeRejected,reject.Admission.Disposition,"direct refresh native rejection");
        Eq(new Contributions(25,1),owned.State.Aggregate,"native rejected refresh preserves old record");
        Eq(17,port.ScriptPlayerIndex,"wrapper success is not receiver application success");
        Eq(New_ExistingPassiveAdapter.CommonEffectScriptIdentity,port.ScriptIdentity,"native rejection still writes script identity");
        Eq("reset,player,script",string.Join(',',port.Events),"native rejected write order");

        foreach(bool failPlayerIndex in new[]{true,false})
        {
            // Prove an admitted record change precedes either callback write.
            owned=New_Passive1228Owner.CreateEmpty(K(new Contributions(0,0)),K(true),Owner(),Mode);
            owned.Learn(Owner(),Activation(1));
            var recordBeforeCallback=owned.State.Record;
            port=new Port{ObserveAggregate=()=>owned.State.Aggregate,
                ThrowOnPlayerIndex=failPlayerIndex,ThrowOnScriptIdentity=!failPlayerIndex};
            var freshRandom=new Recovered_GlobalLcg(K(1U),Mode);
            adapter=new(catalog,owned,freshRandom,port);
            try{adapter.RefreshExisting(Profile(catalog),Owner());throw new Exception("Expected callback port failure");}
            catch(IOException)
            {
                Eq(new Contributions(25,1),owned.State.Aggregate,"completed owner write survives callback failure");
                Eq(false,ReferenceEquals(recordBeforeCallback,owned.State.Record),"record replacement completes before callback write");
                Eq(failPlayerIndex?0:17,port.ScriptPlayerIndex,"callback failure preserves earlier context writes");
                Eq<string?>(null,port.ScriptIdentity,"failed script write is not fabricated");
                Eq(failPlayerIndex?"reset,uid":"reset,uid,player",string.Join(',',port.Events),"callback failure prefix order");
                var oracle=new Recovered_GlobalLcg(K(1U),Mode);
                for(int i=0;i<3;i++)oracle.Next(100,"callback failure oracle");
                Eq(oracle.Seed,freshRandom.Seed,"callback failure does not rewind receiver RNG");
            }
        }
    }

    private sealed class Port : IExistingPassiveActorPort
    {
        public int CurrentHp{get;private set;}=500;
        public int Frame{get;set;}=180;
        public int LastSourceUid{get;private set;}
        public int ScriptPlayerIndex{get;private set;}
        public string? ScriptIdentity{get;private set;}
        public List<string> Events{get;}=new();
        public int IteratorResets{get;private set;}
        public bool ThrowOnSourceUid{get;init;}
        public bool ThrowOnPlayerIndex{get;init;}
        public bool ThrowOnScriptIdentity{get;init;}
        public Func<Contributions> ObserveAggregate{get;init;}=()=>new(0,0);
        public void ResetTriggerIterator(){IteratorResets++;Events.Add("reset");}
        public void SetLastSourceUniqueId1240(int id){if(ThrowOnSourceUid)throw new IOException("injected native-write boundary");LastSourceUid=id;Events.Add("uid");}
        public void SetEmptySkillEffectCallbackPlayerIndex(int id)
        {if(ThrowOnPlayerIndex)throw new IOException("injected PlayerIndex write");ScriptPlayerIndex=id;Events.Add("player");}
        public void SetEmptySkillEffectCallbackScriptIdentity(string originalScriptPath)
        {if(ThrowOnScriptIdentity)throw new IOException("injected script identity write");ScriptIdentity=originalScriptPath;Events.Add("script");}
        public HpInputs ObserveRegenerationInputs()
        {var a=ObserveAggregate();return new(H(CurrentHp),H(1000),H(a.Point),H(a.Percent),K(0),K(0),K(0),K(false),H(Frame),K(true),K(true),H(true),H(true));}
        public void WriteHp(HpWrite write){Eq(CurrentHp,write.Before,"actual host HP before write");CurrentHp=write.After;}
    }
}
