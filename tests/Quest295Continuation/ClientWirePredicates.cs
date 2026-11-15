using System; using Jianxia2.Shared;
internal static class ClientPredicates {
 internal sealed record Expected(string Id,uint Character,int Generation);
 internal static bool State(OrdinaryQuest295State state,Expected w){
 if(state.Version!=1||state.RequestId!=w.Id||state.Code is null)return false;
 if(state.CharacterId!=w.Character||state.Generation!=w.Generation||state.Identity is not {Version:1,Policy:"NEW-ordinary-quest293-fresh-v1",SourceSha256:"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0"}||state.ActorRevision<1||state.PlayerRevision<1) return false;
 return true;
 }
 internal static bool Reply(OrdinaryQuest295WireReply wire,Expected w,OrdinaryQuest295WireCommand attempted){
 var reply=wire.Reply;
 if(wire.Version!=1||wire.RequestId!=w.Id||reply is null||reply.Request!=attempted.Command||reply.Action!=attempted.Action||reply.Code is null)return false;
 if(reply.Outcome==OrdinaryQuest295Outcome.OutcomeUnknown)return true;
 if(reply.Outcome==OrdinaryQuest295Outcome.Committed){if(reply.Code!=""||reply.ReceiptSha256 is not {Length:64}||reply.ActorRevision!=attempted.Command.ActorRevision+1||
                reply.PlayerRevision!=attempted.Command.PlayerRevision+1)return false;}
 else if(reply.Outcome!=OrdinaryQuest295Outcome.NotCommitted||reply.Code.Length==0||reply.ReceiptSha256 is not null||reply.ActorRevision!=0||reply.PlayerRevision!=0)return false;
 return true;
 }
}
