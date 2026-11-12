using Jianxia2.Client.Networking.MobileBootstrap;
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
    private static string Core(MobileBootstrapClient c) => string.Join("|",c.Pending,c.Instance,c.Confirmed,c.Terminal,c.Ordinal,c.Queued,c.Events.Count);
    private static void RejectUnchanged(MobileBootstrapClient c,Action action,string error)
    { var before=Core(c);Reject(action,error);Need(Core(c)==before,"rejection must not consume or emit"); }
    private static MobileBootstrapClient Confirmed(int root=39) { var c=new MobileBootstrapClient(root);c.Confirm();return c; }
    private static void Paired(MobileBootstrapClient c,out OrdinaryCombatMissileImpact a,out OrdinaryCombatMissileImpact b)
    { a=c.Item();b=c.Item(28733,2);c.Changed(c.Batch(a,b)); }

    private static void Root(int root)
    {
        Check($"root{root}_195_owned_cast",()=>{
            using var c=new MobileBootstrapClient(root);var target=c.Target!;c.Accept();Need(!c.Confirmed&&c.Events.Count==0,"188 is not195");
            c.CastStage();var e=c.Events.Single();Need(c.Confirmed&&e.Kind==MobileCombatPracticeEventKind.Cast&&e.CastSerial==7&&e.CastInstance==55&&e.SkillId==c.Display&&ReferenceEquals(e.Target,target)&&ReferenceEquals(e.TargetCreation,target.CreationIdentity),"owned195");});
        Check($"root{root}_authorized_two_target_fifo",()=>{
            using var c=Confirmed(root);Paired(c,out var a,out var b);Need(c.Queued==2&&c.Ordinal==2,"batch installed");c.Hit(a);Need(c.Queued==1&&c.Pending==7,"one consumed");c.Hit(b);
            var es=c.Events.Skip(1).ToArray();Need(c.Queued==0&&c.Pending==7&&es.Length==2,"only hurt consumption");
            RejectUnchanged(c,()=>c.Hit(b),"mobile_combat_impact_authorization_missing");
            for(int i=0;i<2;i++){var item=i==0?a:b;var e=es[i];Need(e.Kind==MobileCombatPracticeEventKind.Hurt&&e.ImpactOrdinal==i+1&&e.Target.Guid.Uid==item.TargetUid&&ReferenceEquals(e.Target,c.Find(item.TargetUid))&&ReferenceEquals(e.TargetCreation,e.Target.CreationIdentity)&&e.CastSerial==7&&e.CastInstance==55&&e.Damage==item.Damage&&e.FinalHp==item.FinalHp&&e.AttackResult==item.AttackResult,"exact hurt event");}});
        Check($"root{root}_next_batch_same_uid_ordinal",()=>{
            using var c=Confirmed(root);var first=c.Item();c.Changed(c.Batch(first));c.Hit(first);
            RejectUnchanged(c,()=>c.Changed(c.Batch(first)),"mobile_combat_impact_batch_target");
            var next=c.Item(28732,2) with{FinalHp=130};c.Changed(c.Batch(next));c.Hit(next);
            Need(c.Ordinal==2&&c.Queued==0&&c.Events.Count==3&&ReferenceEquals(c.Events[1].Target,c.Events[2].Target)&&c.Events[2].ImpactOrdinal==2,"UID may recur across batches");});
        Check($"root{root}_normal_terminal_after_hurts",()=>{
            using var c=Confirmed(root);Paired(c,out var a,out var b);c.Hit(a);c.Hit(b);var target=c.Target;
            c.Changed(c.State(""));Need(c.Pending==0&&c.Queued==0&&!c.Terminal&&c.Instance==55&&ReferenceEquals(c.Target,target)&&c.Events.Count==3,"normal sender terminal");});
        Check($"root{root}_robustness_terminal_before_hurts",()=>{
            using var c=Confirmed(root);Paired(c,out var a,out var b);c.Changed(c.State(""));Need(c.Terminal&&c.Pending==7&&c.Queued==2,"controlled early terminal holds fence");
            c.Hit(a);Need(c.Pending==7&&c.Terminal&&c.Queued==1,"penultimate keeps fence");c.Hit(b);
            Need(c.Pending==0&&!c.Terminal&&c.Queued==0&&c.Events.Last().CastSerial==7,"last event before clear");});
        Check($"root{root}_real82_refresh_keeps_creation",()=>{
            using var c=Confirmed(root);var a=c.Item();c.Changed(c.Batch(a));var target=c.Target!;var creation=target.CreationIdentity;
            c.CreateOrRefresh(28732);Need(ReferenceEquals(c.Find(28732),target)&&ReferenceEquals(creation,target.CreationIdentity)&&target.RefreshCount==1,"actual82 refresh identity");
            c.Hit(a);Need(c.Queued==0&&c.Events.Last().TargetRefreshCount==1&&ReferenceEquals(c.Events.Last().TargetCreation,creation),"refresh may consume captured authorization");});
        Check($"root{root}_real83_recreate_rejects_old_queue",()=>{
            using var c=Confirmed(root);var a=c.Item();c.Changed(c.Batch(a));var target=c.Target!;var creation=target.CreationIdentity;
            c.Remove(28732);c.CreateOrRefresh(28732);var replacement=c.Find(28732);
            Need(!ReferenceEquals(target,replacement)&&!ReferenceEquals(creation,replacement.CreationIdentity)&&!c.OrdinaryScope.Current(target),"actual83 recreation");
            RejectUnchanged(c,()=>c.Hit(a),"mobile_combat_impact_authorization_mismatch");
            Need(!c.Events.Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),"no replacement hurt");});
    }
    private static void Shared()
    {
        foreach(var field in new[]{"serial","instance","caster","display","level"})
            Check("stage_reject_"+field,()=>{
                using var c=new MobileBootstrapClient(39);c.Accept();var s=c.Stage();
                s=field switch {"serial"=>s with{SpellSerial=s.SpellSerial+1},"instance"=>s with{InstanceId=s.InstanceId+1},"caster"=>s with{Caster=ObjGuid.Create(102,11)},"display"=>s with{SpellId=11072},"level"=>s with{Level=2},_=>throw new InvalidOperationException()};
                RejectUnchanged(c,()=>c.World(MobileWorldCodec.EncodeSpellStage(195,s)),"mobile_combat_stage_owner");});
        Check("stage_duplicate_no_second_event",()=>{
            using var c=Confirmed();RejectUnchanged(c,c.CastStage,"mobile_combat_duplicate_root_stage");});
        Check("stage_replaced_target_rejected",()=>{
            using var c=new MobileBootstrapClient(39);c.Accept();var s=c.Stage();c.Remove(28732);c.CreateOrRefresh(28732);
            RejectUnchanged(c,()=>c.World(MobileWorldCodec.EncodeSpellStage(195,s)),"mobile_combat_target_owner");});
        Check("batch_before195_rejected",()=>{
            using var c=new MobileBootstrapClient(39);c.Accept();
            RejectUnchanged(c,()=>c.Changed(c.Batch(c.Item())),"mobile_combat_impact_batch_owner");});
        foreach(var field in new[]{"serial","instance","generation","session","display"})
            Check("batch_reject_"+field,()=>{
                using var c=Confirmed();var s=c.Batch(c.Item());var b=s.MissileImpacts!;
                b=field switch {"serial"=>b with{CastSerial=b.CastSerial+1},"instance"=>b with{CastInstance=b.CastInstance+1},"generation"=>b with{Generation=b.Generation+1},"session"=>b with{MovementSession="other-session"},"display"=>b with{DisplaySkillId=11072},_=>throw new InvalidOperationException()};
                RejectUnchanged(c,()=>c.Changed(s with{MissileImpacts=b}),"mobile_combat_impact_batch_owner");});
        Check("batch_unconsumed_queue_rejected",()=>{
            using var c=Confirmed();c.Changed(c.Batch(c.Item()));RejectUnchanged(c,()=>c.Changed(c.Batch(c.Item(28733,2))),"mobile_combat_impact_batch_owner");});
        Check("batch_invalid_second_item_atomic",()=>{
            using var c=Confirmed();var s=c.Batch(c.Item(),c.Item(28733,2) with{TargetCreationGeneration=999});
            RejectUnchanged(c,()=>c.Changed(s),"mobile_combat_impact_batch_target");Need(c.Queued==0&&c.Ordinal==0,"no partial install");});
        Check("hurt_without_authorization_rejected",()=>{
            using var c=Confirmed();RejectUnchanged(c,()=>c.Hit(c.Item()),"mobile_combat_impact_authorization_missing");});
        foreach(var field in new[]{"target","attacker","display","damage","hp","result"})
            Check("hurt_reject_"+field,()=>{
                using var c=Confirmed();Paired(c,out var a,out var b);var h=c.Hurt(a);
                h=field switch {"target"=>h with{Target=ObjGuid.Create(28733,10)},"attacker"=>h with{Attacker=ObjGuid.Create(102,11)},"display"=>h with{SpellId=11072},"damage"=>h with{Damage=h.Damage+1},"hp"=>h with{FinalHp=h.FinalHp-1},"result"=>h with{AttackResult=1},_=>throw new InvalidOperationException()};
                RejectUnchanged(c,()=>c.World(MobileWorldCodec.EncodeUnitHurt(h)),"mobile_combat_impact_authorization_mismatch");});
        Check("scope_retirement_rejects_queued_hurt",()=>{
            using var c=Confirmed();var a=c.Item();c.Changed(c.Batch(a));c.OrdinaryScope.Retire();
            RejectUnchanged(c,()=>c.Hit(a),"mobile_combat_impact_authorization_mismatch");});
        Check("local_retirement_and_new_cast_no_old_queue",()=>{
            using var c=Confirmed();Paired(c,out var a,out var b);c.Changed(c.State(""));c.RetireLocal();
            Need(c.Retired&&c.Issued==7,"actual local reset");c.BeginControlledCast(39,8);c.Confirm();
            RejectUnchanged(c,()=>c.Hit(a),"mobile_combat_impact_authorization_missing");
            var fresh=c.Item();c.Changed(c.Batch(fresh));c.Hit(fresh);Need(c.Events.Last().CastSerial==8&&c.Ordinal==1,"fresh explicit local cast");});
        foreach(var field in new[]{"actor","player"})
            Check("changed_revision_reject_"+field,()=>{
                using var c=Confirmed();var s=c.Batch(c.Item());s=field=="actor"?s with{ActorRevision=3}:s with{PlayerRevision=4};
                RejectUnchanged(c,()=>c.Changed(s),"mobile_combat_changed_owner");});
        Check("outer_boundary_false_never_admits_world",()=>{
            using var c=Confirmed();var s=c.Stage();c.BoundaryEnabled=false;
            RejectUnchanged(c,()=>c.World(MobileWorldCodec.EncodeSpellStage(195,s)),"mobile_combat_world_scope");});
    }
    public static int Main(string[] args)
    {
        if(args.Length!=1)throw new ArgumentException("loaded identity output required");
        foreach(int root in new[]{38,39,41})Root(root);
        Shared();
        Need(checks==48,"exact scenario count");
        LoadedIdentity.Write(args[0]);
        Console.WriteLine("PASS48");return 0;
    }
}

