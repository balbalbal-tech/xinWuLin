using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual;

internal static class Program
{
    private static int checks;
    private static void Need(bool value,string why) { if(!value)throw new InvalidOperationException("ASSERT:"+why); }
    private static void Check(string name,Action body) { body();Console.WriteLine("CHECK:"+name);checks++; }
    private static void Reject(Action body,string error)
    {
        try { body(); } catch(InvalidDataException ex) { Need(ex.Message==error,"exact rejection "+error+" got "+ex.Message);return; }
        throw new InvalidOperationException("EXPECTED_REJECTION:"+error);
    }
    private static MobileBootstrapClient Confirmed(int root=39)
    { var c=new MobileBootstrapClient(root);c.Confirm();return c; }
    private static MobileCombatPracticeEvent Emit(MobileBootstrapClient c,OrdinaryCombatMissileImpact? item=null)
    { item??=c.Item();c.Changed(c.Batch(item));c.Hit(item);return c.Events.Last(); }
    private static bool Current(MobileBootstrapClient c,MobileCombatPracticeEvent e) => MobileCombatNumberAdmission.Current(c,e);
    private static bool Observe(MobileCombatNumberQueue q,MobileBootstrapClient c,MobileCombatPracticeEvent e) =>
        q.Observe(0,c,c.OrdinaryScope,e.Sequence,e.Target,e.AttackResult,e.Damage,()=>Current(c,e));
    private static long Hp(MobileBootstrapClient c,uint uid=28732) => c.OrdinaryScope.Project(c.Find(uid)).Health64!.Value;
    private static long MaxHp(MobileBootstrapClient c,uint uid=28732) => c.OrdinaryScope.Project(c.Find(uid)).MaximumHealth64!.Value;
    private static MobilePacket Mask85(MobileBootstrapClient c,uint uid,params AttributeValue[] values) =>
        AttributeCodec.Encode(AttributeCodec.CreateMasked(85,ObjGuid.Create(uid,10),ObjectPropertyType.Creature,values));
    private static MobilePacket Single87(MobileBootstrapClient c,uint uid,ushort index,ulong value) =>
        AttributeCodec.Encode(AttributeCodec.CreateSingle(87,ObjGuid.Create(uid,10),ObjectPropertyType.Creature,new(index,value)));
    private static void Visible(MobileCombatNumberQueue q)
    { q.Advance(.1);q.Advance(.11);Need(q.Entries.Count>0&&q.Entries.All(e=>e.Visible),"real queue advanced into visible lifetime"); }

    private static void Root(int root)
    {
        Check($"root{root}_real_hurt_to_number_without_hp_write",()=>{
            using var c=Confirmed(root);var q=new MobileCombatNumberQueue();var target=c.Find(28732);var hp=Hp(c);var e=Emit(c);
            Need(e.Kind==MobileCombatPracticeEventKind.Hurt&&Current(c,e)&&ReferenceEquals(e,c.CombatPracticeEvents.Last()),"production-created event belongs to local controlled owner");
            Need(Observe(q,c,e)&&q.Entries.Count==1&&ReferenceEquals(q.Entries[0].Target,target)&&q.Entries[0].Style.Text=="7","real admission and queue consume target event");
            Need(Hp(c)==hp&&e.FinalHp==137&&!target.Snapshot().Body.Unit.IsDead,"176 and number neither apply FinalHp nor infer death");
            Need(!Observe(q,c,e)&&q.Entries.Count==1,"same event only once");
        });
    }
    private static void Consumers()
    {
        Check("equal_damage_two_targets_keep_distinct_number_entries",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var a=c.Item();var b=c.Item(28733,2);c.Changed(c.Batch(a,b));c.Hit(a);c.Hit(b);
            var events=c.Events.Where(e=>e.Kind==MobileCombatPracticeEventKind.Hurt).ToArray();foreach(var e in events)Need(Observe(q,c,e),"each actual event admitted");
            Need(q.Entries.Count==2&&q.Entries.All(e=>e.Style.Text=="7")&&!ReferenceEquals(q.Entries[0].Target,q.Entries[1].Target),"equal damage never merges distinct targets");
            Need(ReferenceEquals(q.Entries[0].Target,c.Find(28732))&&ReferenceEquals(q.Entries[1].Target,c.Find(28733))&&Hp(c)==144&&Hp(c,28733)==144,"target refs independent from HP");
        });
        Check("actual85_updates_only_current_hp_not_events_or_numbers",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"number before HP");var count=c.Events.Count;var target=c.Find(28732);var token=target.CreationIdentity;
            c.HealthWorld(Mask85(c,28732,new(3,137),new(4,144)));
            Need(Hp(c)==137&&MaxHp(c)==144&&Hp(c,28733)==144&&ReferenceEquals(token,target.CreationIdentity),"actual85 decoded to exact current target");
            Need(c.Events.Count==count&&q.Entries.Count==1&&Current(c,e)&&q.Entries[0].Style.Text=="7","HP update creates no combat event/number and changes no damage");
        });
        Check("actual87_updates_hp_and_max_independently_without_hurt",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var count=c.Events.Count;
            c.HealthWorld(Single87(c,28732,4,200));c.HealthWorld(Single87(c,28732,3,160));
            Need(Hp(c)==160&&MaxHp(c)==200&&Hp(c,28733)==144,"raw87 separately replaces HP and maximum on exact registry entry");
            Need(c.Events.Count==count&&q.Entries.Count==0&&!c.Find(28732).Snapshot().Body.Unit.IsDead,"no invented176 or death");
        });
        Check("healing_between_hurts_does_not_rederive_damage",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e1=Emit(c);Need(Observe(q,c,e1),"first number");
            c.HealthWorld(Mask85(c,28732,new AttributeValue(3,137)));c.HealthWorld(Single87(c,28732,3,144));
            var e2=Emit(c,c.Item(28732,2) with{FinalHp=130});Need(Observe(q,c,e2),"second real number");
            Need(Hp(c)==144&&e2.FinalHp==130&&q.Entries.Count==2&&q.Entries.All(e=>e.Style.Text=="7"),"actual176 damage remains7 despite separate healed HP/finalHp gap");
        });
        Check("actual_miss_and_zero_hurts_keep_number_semantics",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var miss=Emit(c,c.Item() with{AttackResult=1,Damage=0,FinalHp=144});Need(Observe(q,c,miss),"miss receipt");
            var zero=Emit(c,c.Item(28732,2) with{AttackResult=2,Damage=0,FinalHp=144});Need(Observe(q,c,zero),"zero receipt");
            Need(q.Entries.Select(e=>e.Style.Text).SequenceEqual(new[]{"闪避","0"})&&Hp(c)==144,"original number style consumes actual result, not positive-only assumption");
        });
        Check("lethal_hp_and_real_dead_method_preserve_current_receipt",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c,c.Item() with{Damage=144,FinalHp=0});var target=c.Find(28732);var creation=target.CreationIdentity;
            c.HealthWorld(Mask85(c,28732,new AttributeValue(3,0)));Need(c.OrdinaryScope.ApplyDead(target.Guid,true),"actual scope death method");
            Need(Hp(c)==0&&target.Snapshot().Body.Unit.IsDead&&ReferenceEquals(creation,target.CreationIdentity)&&Current(c,e),"same current corpse remains authorized for this receipt");
            Need(Observe(q,c,e)&&q.Entries.Single().Style.Text=="144","number may show on current corpse; no revival or actor claim");
        });
        Check("real82_refresh_prunes_unscheduled_number",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"queue before refresh");var target=e.Target;var creation=e.TargetCreation;
            c.CreateOrRefresh(28732);Need(ReferenceEquals(target,c.Find(28732))&&ReferenceEquals(creation,target.CreationIdentity)&&target.RefreshCount==e.TargetRefreshCount+1,"full82 is refresh, not new creation");
            Need(!Current(c,e),"full admission refresh check");q.Advance(0);Need(q.Entries.Count==0,"unscheduled number pruned by current callback");
        });
        Check("real82_refresh_prunes_already_visible_number",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"queued");Visible(q);c.CreateOrRefresh(28732);q.Advance(0);
            Need(!Current(c,e)&&q.Entries.Count==0,"visible number removed on full82 without replay");
        });
        Check("fresh_hurt_after82_uses_new_refresh_stamp_same_creation",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var old=Emit(c);Need(Observe(q,c,old),"old number");c.CreateOrRefresh(28732);q.Advance(0);
            var fresh=Emit(c,c.Item(28732,2) with{FinalHp=130});Need(!Current(c,old)&&Current(c,fresh)&&Observe(q,c,fresh),"only fresh stamp admitted");
            Need(ReferenceEquals(old.Target,fresh.Target)&&ReferenceEquals(old.TargetCreation,fresh.TargetCreation)&&fresh.TargetRefreshCount==old.TargetRefreshCount+1&&q.Entries.Count==1,"same controller and new receipt, not fake replacement");
        });
        Check("real83_recreate_drops_old_number_and_keeps_hp_separate",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"old number");c.HealthWorld(Single87(c,28732,3,137));var old=e.Target;
            c.Remove(28732);c.CreateOrRefresh(28732);var fresh=c.Find(28732);q.Advance(0);
            Need(!Current(c,e)&&q.Entries.Count==0&&!ReferenceEquals(old,fresh)&&!ReferenceEquals(old.CreationIdentity,fresh.CreationIdentity)&&Hp(c)==144,"replacement inherits neither receipt, queue nor old HP overlay");
            c.HealthWorld(Single87(c,28732,3,130));Need(Hp(c)==130&&old.Snapshot().Body.Values64[3]==137,"new current87 mutates only current entry; not a delayed-wire generation claim");
        });
        Check("real_scope_retirement_prunes_and_rejects85",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"queued");var packet=Mask85(c,28732,new AttributeValue(3,130));c.OrdinaryScope.Retire();q.Advance(0);
            Need(!Current(c,e)&&q.Entries.Count==0&&!e.Target.Alive,"scope revocation cannot keep number");
            Reject(()=>c.HealthWorld(packet),"mobile_creature_health_scope");Need(e.Target.Snapshot().Body.Values64[3]==144,"retired target not written");
        });
        Check("real_local_retirement_then_fresh_cast_cannot_replay_number",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var old=Emit(c);Need(Observe(q,c,old),"queued");var target=old.Target;c.RetireLocal();q.Advance(0);
            Need(c.Retired&&!Current(c,old)&&q.Entries.Count==0&&c.OrdinaryScope.Current(target),"event-registry retirement invalidates while target scope remains live");
            c.BeginControlledCast(39,8);c.Confirm();var fresh=Emit(c);Need(Current(c,fresh)&&Observe(q,c,fresh)&&!Observe(q,c,old)&&q.Entries.Count==1,"fresh explicit local cast gets fresh event; old sequence not replayed");
        });
        Check("equal_value_receipt_copy_is_not_owned_number",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var actual=Emit(c);var copy=actual with{};
            Need(actual==copy&&!ReferenceEquals(actual,copy)&&Current(c,actual)&&!Current(c,copy),"full method requires actual event reference, not record equality");
            Need(!Observe(q,c,copy)&&q.Entries.Count==0,"forged copy negative cannot enqueue");
        });
        Check("actual_cast_event_cannot_become_hurt_number",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var cast=c.Events.Single();Need(cast.Kind==MobileCombatPracticeEventKind.Cast&&!Current(c,cast),"production195 event notHurt");
            Need(!Observe(q,c,cast)&&q.Entries.Count==0,"no number from cast stage");
        });
        Check("controlled_boundary_revocation_consumes_without_replay",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"first number");Visible(q);c.BoundaryEnabled=false;q.Advance(0);
            Need(!Current(c,e)&&q.Entries.Count==0,"existing visible number revoked");c.BoundaryEnabled=true;Need(Current(c,e)&&!Observe(q,c,e),"restoring local prerequisite never replays consumed sequence");
            var fresh=Emit(c,c.Item(28732,2));Need(Observe(q,c,fresh)&&q.Entries.Count==1,"later actual event can enqueue");
        });
        Check("invalid85_second_slot_does_not_partially_write_hp",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"queued");var count=c.Events.Count;
            Reject(()=>c.HealthWorld(Mask85(c,28732,new(3,137),new(5,1))),"mobile_creature_health_profile_payload");
            Need(Hp(c)==144&&c.Events.Count==count&&Current(c,e)&&q.Entries.Count==1,"complete85 case stages locals before apply, number untouched");
        });
        Check("unknown_guid85_is_decoded_noop_not_target_creation",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var count=c.Events.Count;var registryCount=c.OrdinaryScope.Registry.Count;
            c.HealthWorld(Mask85(c,28799,new AttributeValue(3,99)));
            Need(c.OrdinaryScope.Registry.Count==registryCount&&c.OrdinaryScope.Registry.FindController(ObjGuid.Create(28799,10)) is null&&Hp(c)==144&&c.Events.Count==count&&q.Entries.Count==0,"unknown current GUID never binds a different target");
        });
        Check("health_owner_and_leaving_phase_reject_without_mutation",()=>{
            using var c=Confirmed();var packet=Single87(c,28732,3,130);c.HealthWorldCurrent=false;
            Reject(()=>c.HealthWorld(packet),"mobile_creature_health_scope");c.HealthWorldCurrent=true;c.Phase=MobileBootstrapPhase.Leaving;
            Reject(()=>c.HealthWorld(packet),"mobile_creature_health_scope");Need(Hp(c)==144&&c.Events.Count==1,"controlled outer prerequisites tested, not authentication");
        });
        Check("out_of_range87_rejects_without_hp_or_number_mutation",()=>{
            using var c=Confirmed();var q=new MobileCombatNumberQueue();var e=Emit(c);Need(Observe(q,c,e),"queued");
            Reject(()=>c.HealthWorld(Single87(c,28732,3,(ulong)int.MaxValue+1)),"mobile_creature_health_profile_payload");
            Need(Hp(c)==144&&Current(c,e)&&q.Entries.Count==1,"raw64 range rejection preserves live HP and number");
        });
    }
    public static int Main(string[] args)
    {
        if(args.Length!=1)throw new ArgumentException("loaded identity output required");
        foreach(int root in new[]{38,39,41})Root(root);
        Consumers();Need(checks==22,"exact scenario count");
        LoadedIdentity.Write(args[0]);Console.WriteLine("PASS22");return 0;
    }
}
