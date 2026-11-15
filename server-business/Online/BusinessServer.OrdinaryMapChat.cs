using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed class ChatBucket(double capacity,long stamp)
    {
        internal double Tokens=capacity;
        internal long Stamp=stamp,LastUsed=stamp;
    }
    private sealed class ChatScopeState(OrdinaryMapChatScope scope)
    {
        internal readonly OrdinaryMapChatScope Scope=scope;
        internal long HighWater;
        internal string LastId="",LastText="";
        internal OrdinaryMapChatReply? LastAck;
    }
    private sealed partial class Peer
    {
        internal ChatScopeState? ChatScope;
        internal ChatBucket? ChatRate;
    }
    private readonly Dictionary<uint,ChatBucket> _chatCharacterRates=[];
    private ChatBucket? _chatGlobalRate;
    private long _chatMessageSequence;

    // No learning, gender, movement revision, combat contact or gameplay write gate.
    private bool TryOrdinaryMapChatScope(Peer peer,out OrdinaryMapChatScope scope)
    {
        scope=null!;
        if(_unpublishedRecoveryRequired||UnpublishedStateSignaled||peer.MobileBootstrap||peer.TravelTerminal||CombatTestIsolated(peer)||!OrdinaryCombatOwner(peer,out uint id)||
            !Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)||
            !_store.State.AdventurePlayers.TryGetValue(id,out var player)||!AdventureInitialPolicy.ProfileValid(player)||
            !_store.State.Gameplay.Actors.TryGetValue(id,out var actor)||actor.Generation!=player.CharacterGeneration||
            _adventureMovement?.State(id,peer.Id) is not{} movement||
            !_travelSelections.TryGetValue(peer.Id,out var travel)||!travel.Ready||
            movement.CharacterId!=id||movement.CharacterGeneration!=player.CharacterGeneration||
            movement.GsMap!=player.Position.Map||travel.Generation!=player.CharacterGeneration||travel.Session!=movement.Session||
            travel.Epoch!=(FactionTravelPolicy.Last(player)?.Sha256??"initial"))return false;
        scope=new(id,player.CharacterGeneration,movement.Session,movement.GsMap,movement.ClientMap,travel.Epoch);
        return OrdinaryMapChatBoundary.ScopeValid(scope);
    }
    private void RefillChat(ChatBucket bucket,double capacity,double rate,long stamp)
    {
        double elapsed=_time.GetElapsedTime(bucket.Stamp,stamp).TotalSeconds;
        if(elapsed>0){bucket.Tokens=Math.Min(capacity,bucket.Tokens+elapsed*rate);bucket.Stamp=stamp;}
    }
    private bool ChatRateAdmit(Peer peer,uint character)
    {
        long stamp=_time.GetTimestamp();
        peer.ChatRate??=new(3,stamp);_chatGlobalRate??=new(8,stamp);
        RefillChat(peer.ChatRate,3,.5,stamp);RefillChat(_chatGlobalRate,8,4,stamp);
        if(!_chatCharacterRates.TryGetValue(character,out var own))
        {
            if(_chatCharacterRates.Count>=OrdinaryMapChatBoundary.CharacterBuckets)
            {
                uint? remove=null;
                foreach(var entry in _chatCharacterRates)
                {
                    RefillChat(entry.Value,3,.5,stamp);
                    if(entry.Value.Tokens<3||_time.GetElapsedTime(entry.Value.LastUsed,stamp).TotalSeconds<6||
                        _peers.Values.Any(p=>p.Character==entry.Key&&!p.TravelTerminal&&HasLiveIdentity(p)&&p.ChatScope is not null))continue;
                    remove=entry.Key;break;
                }
                if(remove is null)return false;
                _chatCharacterRates.Remove(remove.Value);
            }
            _chatCharacterRates.Add(character,own=new(3,stamp));
        }
        RefillChat(own,3,.5,stamp);
        if(peer.ChatRate.Tokens<1||own.Tokens<1||_chatGlobalRate.Tokens<1)return false;
        peer.ChatRate.Tokens--;own.Tokens--;_chatGlobalRate.Tokens--;
        peer.ChatRate.LastUsed=own.LastUsed=_chatGlobalRate.LastUsed=stamp;
        return true;
    }
    private void HandleOrdinaryMapChat(Peer peer,Packet packet,string requestId)
    {
        // This branch runs before generic cached-reply replay/Capture and before
        // gameplay checkpoints. Recovery/ticket checks already ran in Handle.
        if(peer.Account is null){Result(peer,packet.Opcode,requestId,false,"authentication_required");return;}
        if(peer.Character is not uint character||!_selected.TryGetValue(character,out long owner)||owner!=peer.Id)
        {Result(peer,packet.Opcode,requestId,false,"character_required");return;}
        if(packet.Payload.Length>OrdinaryMapChatBoundary.RequestBytes)
        {Result(peer,packet.Opcode,requestId,false,"chat_request_too_large");return;}
        var request=Read<OrdinaryMapChatSend>(packet);
        if(!OrdinaryMapChatBoundary.ScopeValid(request.Scope)||request.ClientSequence<=0)
        {Result(peer,packet.Opcode,requestId,false,"chat_invalid_request");return;}
        void Deny(string code)=>Send(peer,OrdinaryMapChatOp.Reply,new OrdinaryMapChatReply
        {RequestId=requestId,Scope=request.Scope,ClientSequence=request.ClientSequence,Code=code});
        if(!TryOrdinaryMapChatScope(peer,out var scope)||scope!=request.Scope){Deny("chat_scope_unavailable");return;}
        if(!OrdinaryMapChatBoundary.TextValid(request.Text)){Deny("chat_invalid_text");return;}
        string storedName=_store.State.Characters[character].Name;
        // Store names are2..20 UTF16 code units with Trim/control validation,
        // which permits bidi/line separators. Only the chat display gets a fallback.
        string name=storedName.Length is >=2 and <=20&&OrdinaryMapChatBoundary.TextValid(storedName)
            ?storedName:"角色#"+character.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if(peer.ChatScope is not{} prior||prior.Scope!=scope)peer.ChatScope=new(scope);
        var state=peer.ChatScope!;
        if(request.ClientSequence<=state.HighWater)
        {
            if(request.ClientSequence==state.HighWater&&state.LastId==requestId&&state.LastText==request.Text&&state.LastAck is{} ack)
                Send(peer,OrdinaryMapChatOp.Reply,ack);
            else Deny("chat_sequence_conflict");
            return;
        }
        if(_chatMessageSequence==long.MaxValue){Deny("chat_sequence_capacity");return;}
        if(!ChatRateAdmit(peer,character)){Deny("chat_rate_limited");return;}
        long sequence=++_chatMessageSequence;
        var accepted=new OrdinaryMapChatReply{RequestId=requestId,Scope=scope,ClientSequence=request.ClientSequence,
            Accepted=true,Code="chat_admitted",MessageSequence=sequence};
        state.HighWater=request.ClientSequence;state.LastId=requestId;state.LastText=request.Text;state.LastAck=accepted;
        // Admission is not a delivery receipt. No rollback/retry if a bounded
        // connection queue rejects this ACK or one of the independent lines.
        Send(peer,OrdinaryMapChatOp.Reply,accepted);
        foreach(var recipient in _peers.Values)
        {
            if(!TryOrdinaryMapChatScope(recipient,out var recipientScope)||recipientScope.GsMap!=scope.GsMap)continue;
            var line=new OrdinaryMapChatLine{RecipientScope=recipientScope,MessageSequence=sequence,UnixMs=Now,
                SenderCharacterId=character,SenderGeneration=scope.CharacterGeneration,SenderName=name,Text=request.Text};
            byte[] frame=FrameCodec.EncodeJson(OrdinaryMapChatOp.Line,line);
            if(frame.Length-4>OrdinaryMapChatBoundary.LineBytes)continue;
            recipient.Enqueue(frame); // Not Send: never enter another request's Capture/publication frames.
        }
    }
}
