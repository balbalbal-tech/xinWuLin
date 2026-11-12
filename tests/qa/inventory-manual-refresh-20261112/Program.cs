using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
internal static class Program
{
 static int assertions,cases;
 static void A(bool value,string why){assertions++;if(!value)throw new InvalidDataException(why);}
 static void Run(string name,Action<NewConfiguredManualLevelClient> test){test(new());cases++;Console.WriteLine("CASE "+name+" PASS");}
 static NewManualLevelReply Reply(NewManualLevelRequest q,long connection=11,string character="manual-owner",long store=7)=>new(q.RequestId,true,q.Operation==NewManualLevelOperation.Read?"state":"cancelled",new(new(character,connection,q.MapId,q.MapEpoch,q.WorldRevision,store,new string('c',64)),14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.LedgerUiContract,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,1,100,0,100,10));
 static void Settle(NewConfiguredManualLevelClient h,NewManualLevelRequest q,long connection=11,string character="manual-owner"){h.Receive(NewConfiguredManualLevelProtocol.State,Reply(q,connection,character));A(!h.ReadPending,"read consumed");}
 static void Seed(NewConfiguredManualLevelClient h){h.RequestRefresh();h.Tick();Settle(h,h.Sent[^1]);A(h.Last is not null,"real state seeded");}
 public static void Main()
 {
  Run("coalesced_refresh_to_one_read",h=>{h.RequestRefresh();h.RequestRefresh();h.RequestRefresh();A(h.Sent.Count==0&&h.RefreshPending,"flag only");h.Tick();A(h.Sent.Count==1&&h.Sent[0].Operation==NewManualLevelOperation.Read&&!h.RefreshPending,"one actual state request");h.Tick();A(h.Sent.Count==1,"not each frame");Settle(h,h.Sent[0]);A((long)h.Metadata["manual_store_revision"]==7,"validated state projected to surface double");});
  Run("pending_read_keeps_next_refresh",h=>{h.RequestRefresh();h.Tick();var first=h.Sent[0];h.RequestRefresh();h.RequestRefresh();h.Tick();A(h.Sent.Count==1&&h.RefreshPending,"pending coalesces");Settle(h,first);h.Tick();A(h.Sent.Count==2&&!h.RefreshPending,"one follow-up after settle");});
  Run("focus_and_issue_gate_preserve_flag",h=>{h.Focus(false);h.RequestRefresh();h.Tick();A(h.Sent.Count==0&&h.RefreshPending,"unfocused deferred");h.Focus(true);h.CanIssue=false;h.Tick();A(h.Sent.Count==0&&h.RefreshPending,"issue gate deferred");h.CanIssue=true;h.Tick();A(h.Sent.Count==1,"release issues once");});
  Run("visible_panel_defers_read",h=>{h.PanelOpen(true);h.RequestRefresh();h.Tick();A(h.Sent.Count==0&&h.RefreshPending,"panel gate");h.PanelOpen(false);h.Tick();A(h.Sent.Count==1,"close then read");});
  Run("foreground_request_defers_read",h=>{Seed(h);h.BeginForeground();var open=h.Sent[^1];h.RequestRefresh();h.Tick();A(h.Foreground&&h.Sent.Count==2&&h.RefreshPending,"foreground gate");h.Receive(NewConfiguredManualLevelProtocol.Reply,new(open.RequestId,false,"world_or_owner",null));h.Tick();A(!h.Foreground&&h.Sent.Count==3,"settled rejection enables read");});
  Run("queued_refresh_uses_current_entry",h=>{h.CanIssue=false;h.RequestRefresh();h.Current=h.Current! with{MapId=26,MapEpoch=22,WorldRevision=32};h.CanIssue=true;h.Tick();var q=h.Sent[0];A(q.MapId==26&&q.MapEpoch==22&&q.WorldRevision==32,"new context at issue not old flag owner");Settle(h,q);A(h.Last!.Scope.MapId==26,"validated current entry");});
  Run("null_context_defers_without_losing_flag",h=>{var before=h.Current;h.Current=null;h.RequestRefresh();h.Tick();A(h.Sent.Count==0&&h.RefreshPending,"no context no request");h.Current=before;h.Tick();A(h.Sent.Count==1,"restored context");});
  Run("rejoin_retires_old_request_and_flag",h=>{h.RequestRefresh();h.Tick();var old=h.Sent[0];h.RequestRefresh();h.Rejoin();h.Tick();A(h.Sent.Count==1&&!h.RefreshPending,"old flag retired");h.Receive(NewConfiguredManualLevelProtocol.State,Reply(old));A(h.Last is null&&h.Metadata.Count==0,"old request cannot project new session");h.RequestRefresh();h.Tick();var current=h.Sent[^1];A(current.RequestId!=old.RequestId&&h.Sent.Count==2,"new correlated request");Settle(h,current,12,"new-owner");A(h.Last!.Scope.Connection==12&&h.Last.Scope.CharacterId=="new-owner","new session normal consumption");});
  Console.WriteLine($"PASS manual refresh scheduling seam: {cases} cases, {assertions} assertions; exact component methods and real state; sender/panel/metadata doubles, no Godot HUD proof.");
 }
}
