using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private async Task MapGateMenuRetirement()
    {
        List<bool> protectedCases=[];
        foreach(ushort opcode in new[]{StarterStoryOp.Open,OrdinaryCombatOp.Open,OrdinaryStorageOp.Open,BusinessOp.NpcOpen})
        {
            await using var f=New("204-map-menu-"+opcode);await f.Host.StartAsync();Wire w=await f.Login();
            try
            {
                await Ready(w);await f.WalkNpc(w,"yesou");Check((await Quest(f,w,Quest283Action.Accept)).Result.Accepted,"real acceptance before mapgate case");
                w=await Travel(f,w,true);await f.WalkNpc(w,"xuan-ci");var intent=await OpenIntent(f,w,"xuan-ci");byte[] before=f.Disk;
                // These are authenticated known dialogue attempts at the actual
                // Xuanci contact, intentionally unsupported by the204 map gate.
                // They do not claim another NPC was actually contacted/opened.
                Versioned attempted=opcode switch
                {
                    StarterStoryOp.Open=>new StarterStoryOpenRequest{NpcKey="xuan-ci",ExpectedRevision=intent.ExpectedPlayerRevision},
                    OrdinaryCombatOp.Open=>new OrdinaryCombatOpenRequest{Generation=intent.Generation,MovementSession=intent.MovementSession,PositionRevision=intent.ExpectedPositionRevision},
                    OrdinaryStorageOp.Open=>new EmptyRequest(),
                    _=>new BusinessOpenRequest{Npc=new("gs-script:100:1607:2970:li-feng-shou",1)}
                };
                var denied=(await w.Call(opcode,attempted)).Json<ActionResult>();
                Check(!denied.Success&&denied.Error=="map_operation_unavailable"&&f.Disk.SequenceEqual(before),"original204 operation remains unavailable "+opcode);
                var reply=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();
                bool retired=!reply.Accepted&&reply.Code=="quest283_menu_stale"&&f.Disk.SequenceEqual(before);protectedCases.Add(retired);
                Console.WriteLine("MAP_GATE_MENU opcode="+opcode+" oldFinishAccepted="+reply.Accepted+" code="+reply.Code);
            }
            finally{await w.DisposeAsync();}
        }
        Check(protectedCases.All(x=>x),"authenticated known Open denied by204 map gate retires prior283 menu");
    }
    private async Task QueuedPublicationExpiry()
    {
        List<bool> protectedCases=[];
        foreach(bool finish in new[]{false,true})
        {
            await using var f=New("queued-publication-expiry-"+finish);await f.Host.StartAsync();Wire w=await f.Login();await using var control=await Wire.Connect(f.Host.Port);
            var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            try
            {
                await Ready(w);await f.WalkNpc(w,"yesou");
                if(finish){Check((await Quest(f,w,Quest283Action.Accept)).Result.Accepted,"writer-expiry actual accept");w=await Travel(f,w,true);await f.WalkNpc(w,"xuan-ci");}
                var intent=await OpenIntent(f,w,finish?"xuan-ci":"yesou");string rpc=Guid.NewGuid().ToString("N");bool published=false;
                await f.Gate(control,()=>f.Host.AfterOutboundCheckForTest=async(op,ct)=>{if(op!=BusinessOp.State)return;paused.TrySetResult();await release.Task.WaitAsync(ct);});
                await w.SendOnly(BusinessOp.StateRequest,new EmptyRequest{RequestId="queued-old-before-quest"});await paused.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await w.SendOnly(Quest283Op.Commit,intent with{RequestId=rpc});
                for(int i=0;i<100&&!published;i++)
                {
                    await f.Gate(control,()=>published=!f.Host.Store.WholeTransitionUnpublished&&new[]{f.Host.Store.State.AdventurePlayers[id].Quest283?.Acceptance,f.Host.Store.State.AdventurePlayers[id].Quest283?.Completion}.Any(q=>q?.Data.Request.RequestId==intent.OperationId));
                    if(!published)await Task.Delay(10);
                }
                Check(published&&!f.Host.UnpublishedRecoveryRequired,"committed publication fully constructed and queued before expiry");byte[] disk=f.Disk;
                await f.Gate(control,()=>f.Clock.Advance(2*60*60*1000+1));release.TrySetResult();bool closed=false;
                try{await w.Receive(rpc);}catch(IOException){closed=true;}
                bool leaked=w.Observed.Any(p=>p.Opcode==BusinessOp.State&&p.Json<BusinessActorState>().RequestId=="queued-old-before-quest"||p.Opcode==Quest283Op.Reply&&p.Json<Quest283Reply>().RequestId==rpc&&p.Json<Quest283Reply>().State is not null);
                protectedCases.Add(closed&&!leaked);
                Console.WriteLine("QUEUED_EXPIRY finish="+finish+" connectionClosed="+closed+" actorStateLeaked="+leaked+" hostFatal="+f.Host.UnpublishedRecoveryRequired);
                f.Host.AfterOutboundCheckForTest=null;await using var current=await f.Login();await Ready(current);var state=await QuestState(current);
                Check((finish?state.CompletionOperationId:state.AcceptanceOperationId)==intent.OperationId&&f.Disk.SequenceEqual(disk),"queued expiry cannot undo/rewrite committed receipt; normal login observes it");
                Check(!f.Host.UnpublishedRecoveryRequired,"queued ticket expiry remains single-peer retirement");
            }
            finally{release.TrySetResult();f.Host.AfterOutboundCheckForTest=null;await w.DisposeAsync();}
        }
        Check(protectedCases.All(x=>x),"queued283 publication rechecks ticket expiry at final socket write and closes safely");
    }
    private async Task QueuedPublicationTicketRevocation()
    {
        List<bool> protectedCases=[];
        foreach(bool finish in new[]{false,true})
        foreach(bool relogin in new[]{false,true})
        {
            await using var f=New("queued-publication-ticket-revocation-"+finish+"-"+relogin);
            await f.Host.StartAsync();Wire w=await f.Login();await using var control=await Wire.Connect(f.Host.Port);
            var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            try
            {
                await Ready(w);await f.WalkNpc(w,"yesou");
                if(finish){Check((await Quest(f,w,Quest283Action.Accept)).Result.Accepted,"revocation actual accept");w=await Travel(f,w,true);await f.WalkNpc(w,"xuan-ci");}
                // A genuine third socket resumes the same ticket but NEVER
                // selects a character. Its Logout/Login must revoke the shared
                // ticket without relying on selection replacement or expiry.
                // The control socket owns an independent account and ticket.
                // It never selects or changes the gameplay actor.
                var independent=(await control.Call(Op.AuthRegister,new AuthRequest{Username="qa"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")})).Json<AuthResult>();
                Check(independent.Success,"independent account obtains distinct unselected ticket");
                string sharedToken=f.Token;await using var third=await Wire.Connect(f.Host.Port);
                Check((await third.Call(Op.AuthResume,new ResumeRequest{Token=sharedToken})).Json<AuthResult>().Success,"third socket actually resumes shared ticket without selecting");
                var intent=await OpenIntent(f,w,finish?"xuan-ci":"yesou");string rpc=Guid.NewGuid().ToString("N");bool published=false;
                await f.Gate(control,()=>f.Host.AfterOutboundCheckForTest=async(op,ct)=>{if(op!=BusinessOp.State)return;paused.TrySetResult();await release.Task.WaitAsync(ct);});
                await w.SendOnly(BusinessOp.StateRequest,new EmptyRequest{RequestId="queued-old-before-revocation"});await paused.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await w.SendOnly(Quest283Op.Commit,intent with{RequestId=rpc});
                for(int n=0;n<100&&!published;n++)
                {
                    await f.Gate(control,()=>published=!f.Host.Store.WholeTransitionUnpublished&&new[]{f.Host.Store.State.AdventurePlayers[id].Quest283?.Acceptance,f.Host.Store.State.AdventurePlayers[id].Quest283?.Completion}.Any(q=>q?.Data.Request.RequestId==intent.OperationId));
                    if(!published)await Task.Delay(10);
                }
                Check(published&&!f.Host.UnpublishedRecoveryRequired,"publication queued before shared ticket revocation");byte[] disk=f.Disk;long beforeTime=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
                // Revocation must finish while the writer is still paused.
                // This bounded concurrent wait detects lock inversion/deadlock;
                // release is deliberately not signalled until it completes.
                Task<Packet> revokeCall=relogin?third.Call(Op.AuthLogin,f.Auth):third.Call(Op.Logout,new EmptyRequest());
                var revokedPacket=await revokeCall.WaitAsync(TimeSpan.FromSeconds(3));
                bool revoked=relogin?revokedPacket.Json<AuthResult>().Success:revokedPacket.Json<ActionResult>().Success;
                string newThirdToken=relogin?revokedPacket.Json<AuthResult>().Token:"";
                Check(revoked&&f.Clock.GetUtcNow().ToUnixTimeMilliseconds()==beforeTime&&!release.Task.IsCompleted,"third unselected socket revokes ticket within bounded wait while writer paused and time unchanged");
                Check(!(await control.Call(Op.AuthResume,new ResumeRequest{Token=sharedToken})).Json<AuthResult>().Success,"real revoked ticket no longer resumes");
                Check((await control.Call(Op.AuthResume,new ResumeRequest{Token=independent.Token})).Json<AuthResult>().Success,"revocation preserves different account independent ticket");
                if(relogin)Check((await control.Call(Op.AuthResume,new ResumeRequest{Token=newThirdToken})).Json<AuthResult>().Success,"revocation preserves replacement login ticket");
                release.TrySetResult();bool closed=false;
                try{await w.Receive(rpc);}catch(IOException){closed=true;}
                bool leaked=w.Observed.Any(p=>p.Opcode==BusinessOp.State&&p.Json<BusinessActorState>().RequestId=="queued-old-before-revocation"||p.Opcode==Quest283Op.Reply&&p.Json<Quest283Reply>().RequestId==rpc&&p.Json<Quest283Reply>().State is not null);
                protectedCases.Add(closed&&!leaked);
                Console.WriteLine("QUEUED_TICKET_REVOKED finish="+finish+" thirdAction="+(relogin?"login":"logout")+" connectionClosed="+closed+" actorStateLeaked="+leaked+" hostFatal="+f.Host.UnpublishedRecoveryRequired);
                f.Host.AfterOutboundCheckForTest=null;await using var current=await f.Login();await Ready(current);var state=await QuestState(current);
                Check((finish?state.CompletionOperationId:state.AcceptanceOperationId)==intent.OperationId&&f.Disk.SequenceEqual(disk),"third-socket revocation preserves exact committed bytes and discoverable receipt");
                Check(!f.Host.UnpublishedRecoveryRequired,"third-socket ticket revocation does not fault healthy Host");
            }
            finally{release.TrySetResult();f.Host.AfterOutboundCheckForTest=null;await w.DisposeAsync();}
        }
        Check(protectedCases.All(x=>x),"queued283 publication rejects third-socket shared-ticket revocation at final socket write");
    }

}
