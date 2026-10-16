using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;
void Check(bool condition,string reason){if(!condition)throw new Exception(reason);checks++;}
var s=new NewMobileReconnectState();string token=new('x',32);
Check(!s.Begin(0,"peer_closed"),"no_ticket");
s.RememberLogin("owner",token);s.RememberCharacter(17);
foreach(var reason in new[]{"invalid_frame","mobile_session_replaced","mobile_world_invalid_payload","keepalive_session_expired_or_revoked","receive_queue_full"})Check(!s.Begin(0,reason),"unsafe_reason");
Check(s.Begin(100,"peer_closed"),"start");Check(!s.Begin(100,"peer_closed"),"single_attempt");Check(!s.StartDue(599),"source_delay");Check(s.StartDue(600),"due");Check(s.TicketForAuthentication==token,"ticket");Check(!s.Expired(5599)&&s.Expired(5600),"new_budget");
s.Failed();Check(s.CanRetry&&!s.Active,"bounded_failure");Check(s.Retry(6000)&&s.StartDue(6000),"manual_retry");
Check(!s.AcceptAuthentication("other",token,true)&&!s.CanRetry&&s.CharacterId==0,"account_mismatch_clears");
s.RememberLogin("owner",token);s.RememberCharacter(17);s.Begin(0,"receive_io_error");s.StartDue(500);Check(!s.AcceptAuthentication("owner",token,false),"role_not_owned");
s.RememberLogin("owner",token);s.RememberCharacter(17);s.Begin(0,"keepalive_ack_timeout");s.StartDue(500);Check(s.AcceptAuthentication("owner",token,true)&&s.Current==NewMobileReconnectState.Stage.Selecting,"reauth_then_selection");Check(!s.Expired(100000),"phase_timeout_separate");s.SelectionComplete();Check(s.Current==NewMobileReconnectState.Stage.Idle&&s.CharacterId==17,"new_selection_complete");
s.Clear();Check(!s.Begin(1000,"peer_closed")&&!s.Retry(1000),"logout_clears");
s.RememberLogin("owner",token);s.Begin(0,"send_io_error");s.StartDue(500);Check(s.AcceptAuthentication("owner",token,true)&&s.Current==NewMobileReconnectState.Stage.Idle,"no_role_list");s.RememberCharacter(17);s.ForgetCharacter();Check(s.CharacterId==0,"explicit_leave_forgets");
Console.WriteLine($"FINALPASS {checks}");
