using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

// New no-catalog unit fixture. Synthetic DTO values are not real catalog rows.
static class Program
{
    sealed class Clock : TimeProvider
    {
        public long Milliseconds;
        public int Reads;
        public override long TimestampFrequency => 1000;
        public override long GetTimestamp() { Reads++; return Milliseconds; }
    }
    sealed record Case(Clock Clock, MainAcceptEntrySlice View, NewConfiguredNpcSourceCatalog Boundary,
        NewConfiguredNpcReadRequest Request, NewConfiguredNpcReadResult Reply);
    static void Need(bool v,string name) { if(!v) throw new Exception(name); }
    static void Main(string[] args)
    {
        Need(args.Length==0,"no_catalog_or_file_argument");
        var position=new NewConfiguredWorldPosition(1,1_000_001,1,1,0,0);
        var entity=new NewConfiguredEntityState(new(1,2,1,3,0,"synthetic boundary entity","Npc",
            0,0,0,0,"controlled-unit-fixture",false,null,null,null,null,"fixture","not-a-source-record"),1,true);
        Case Setup()
        {
            var clock=new Clock();
            var state=new NewConfiguredNpcReadClientState(clock);
            var request=state.Open(position,entity);
            var boundary=new NewConfiguredNpcSourceCatalog();
            var view=new MainAcceptEntrySlice(state,position,new[]{entity},boundary);
            var reply=new NewConfiguredNpcReadResult(1,"unused-catalog-identity",request.RequestId,request.MapEpoch,
                request.Revision,request.ClientMapId,request.EntityId,request.SourceSpawnId,request.PrototypeId,
                request.Generation,new string('a',64),30,entity.Entity.Name,entity.Entity.SourceRecordSha256,
                "synthetic-kind","","synthetic title",Array.Empty<string>(),Array.Empty<NewConfiguredNpcReadChoice>(),0,1);
            return new(clock,view,boundary,request,reply);
        }
        void NoCatalog(Case c) => Need(c.Boundary.IdentityReads==0 && c.Boundary.ValidationCalls==0,"catalog_not_touched");
        void Retained(Case c,NewConfiguredNpcReadRequest request)
        {
            Need(c.View.npcClient.Pending==request && c.View.npcClient.Menu is null &&
                c.View.CloseCalls==0 && c.View.DirectStatusGeneration==0 && c.View.ContinuationCalls==0 &&
                c.View.status.Text=="unchanged","pending_and_presentation_unchanged");
            NoCatalog(c);
        }
        void Expired(Case c)
        {
            Need(c.View.npcClient.Pending is null && c.View.npcClient.Menu is null &&
                c.View.CloseCalls==1 && c.View.DirectStatusGeneration==1 && c.View.ContinuationCalls==0,
                "expired_pending_direct_boundaries");
            Need(c.View.status.Text==NewConfiguredNpcReadExpiryNotice.ForExpired(true,false),"local_pending_expiry_notice");
            NoCatalog(c);
        }
        int checks=0;
        void Check(string label) {checks++;Console.WriteLine("CHECK "+label);}
        for(int gate=0;gate<3;gate++)
        {
            var c=Setup();c.Clock.Milliseconds=30001;int reads=c.Clock.Reads;
            if(gate==0)c.View.ready=false;
            else if(gate==1)c.View.position=null;
            else c.View.npcSource=null;
            c.View.Receive(c.Reply);
            Retained(c,c.Request);Need(c.Clock.Reads==reads,"gate_precedes_expiry_clock");
        }
        Check("core_entry_ready_position_source_gates");
        for(int stale=0;stale<2;stale++)
        {
            var c=Setup();c.Clock.Milliseconds=100;int reads=c.Clock.Reads;
            c.View.Receive(stale==0?c.Reply with {RequestId=c.Reply.RequestId+99}:c.Reply with {MapEpoch=c.Reply.MapEpoch+1});
            Retained(c,c.Request);Need(c.Clock.Reads==reads+1,"single_real_expiry_check");
        }
        Check("core_live_stale_id_or_epoch_preserves_pending");
        for(int variant=0;variant<4;variant++)
        {
            var c=Setup();c.Clock.Milliseconds=30001;int reads=c.Clock.Reads;
            var value=variant==0?c.Reply:variant==1?c.Reply with {RequestId=c.Reply.RequestId+99}:
                variant==2?c.Reply with {MapEpoch=c.Reply.MapEpoch+1}:c.Reply with {Version=99};
            c.View.Receive(value);Expired(c);
            Need(c.Clock.Reads==reads+1,"expiry_once_before_correlation_or_contract");
        }
        Check("core_initial_expiry_precedes_correlation_and_contract");
        {
            var c=Setup();var stale=c.Reply with {RequestId=c.Reply.RequestId+99};int reads=c.Clock.Reads;
            c.Clock.Milliseconds=30000;c.View.Receive(stale);Retained(c,c.Request);
            Need(c.Clock.Reads==reads+1,"exact30_single_clock");
            c.Clock.Milliseconds=30001;c.View.Receive(stale);Expired(c);
            Need(c.Clock.Reads==reads+2,"stale_does_not_renew_deadline");
        }
        Check("core_strict30_stale_then_next_ms_expiry");
        {
            var c=Setup();c.View.npcClient.Cancel();c.View.status.Text="later_status";int reads=c.Clock.Reads;
            c.View.Receive(c.Reply);c.View.Receive(c.Reply);
            Need(c.View.CloseCalls==2 && c.View.DirectStatusGeneration==2 && c.View.ContinuationCalls==0 &&
                c.View.status.Text=="later_status" && c.Clock.Reads==reads && c.View.npcClient.Pending is null &&
                c.View.npcClient.Menu is null,"already_empty_repeats_keep_original_narrow_close");
            NoCatalog(c);
        }
        Check("core_empty_repeats_preserve_status_without_clock");
        {
            var c=Setup();c.Clock.Milliseconds=30001;c.View.Receive(c.Reply);Expired(c);
            c.View.status.Text="later_status";int reads=c.Clock.Reads;c.View.Receive(c.Reply);
            Need(c.View.CloseCalls==2 && c.View.DirectStatusGeneration==2 && c.View.ContinuationCalls==0 &&
                c.View.status.Text=="later_status" && c.Clock.Reads==reads,"repeat_after_expiry_no_notice_overwrite");
            NoCatalog(c);
        }
        Check("core_expiry_then_repeat_preserves_later_status");
        {
            var c=Setup();c.View.npcClient.Cancel();var newer=c.View.npcClient.Open(position,entity);
            Need(newer.RequestId>c.Request.RequestId,"cancel_not_reset_sequence");
            c.Clock.Milliseconds=100;c.View.Receive(c.Reply);Retained(c,newer);
            c.Clock.Milliseconds=30001;c.View.Receive(c.Reply with {RequestId=newer.RequestId});Expired(c);
        }
        Check("core_cancel_reopen_protects_new_pending_until_expiry");
        {
            var c=Setup();c.Clock.Milliseconds=100;int reads=c.Clock.Reads;bool threw=false;
            try {c.View.Receive(c.Reply with {Version=99});}
            catch(InvalidDataException ex) {threw=ex.Message=="configured_npc_client_result_contract";}
            Need(threw && c.Clock.Reads==reads+1,"real_version_guard_throws_not_notice");
            Retained(c,c.Request);
        }
        Check("core_unexpired_version_fault_preserves_original_throw");

        // Negative scope fence, not a successful acceptance or a catalog integration case.
        {
            var c=Setup();c.Clock.Milliseconds=100;bool threw=false;
            try {c.View.Receive(c.Reply);}
            catch(CatalogBoundaryReached ex) {threw=ex.Message=="catalog_identity_boundary";}
            Need(threw && c.Boundary.IdentityReads==1 && c.Boundary.ValidationCalls==0 &&
                c.View.npcClient.Pending==c.Request && c.View.npcClient.Menu is null &&
                c.View.CloseCalls==0 && c.View.DirectStatusGeneration==0 && c.View.ContinuationCalls==0 &&
                c.View.status.Text=="unchanged","current_live_reply_must_not_fake_success");
            Console.WriteLine("FENCE live_current_stops_at_throwing_catalog_identity");
            threw=false;
            try {c.Boundary.ValidateResultContent(c.Reply);}
            catch(CatalogBoundaryReached ex) {threw=ex.Message=="catalog_validation_boundary";}
            Need(threw && c.Boundary.ValidationCalls==1,"validation_double_always_throws");
            Console.WriteLine("FENCE catalog_validation_double_always_throws");
        }
        Need(checks==8,"exact_core_group_count");
        Console.WriteLine("PASS 8 controlled no-catalog Accept-prefix core groups; 2 scope fences; not catalog integration or Main execution");
    }
}
