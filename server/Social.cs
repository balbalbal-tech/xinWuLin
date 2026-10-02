using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;

/// <summary>All methods execute under GameServer._gate. Social state never accepts client-owned item definitions.</summary>
public sealed partial class GameServer
{
    private const int SocialMaximumFriends=100, SocialMaximumParty=4, SocialMaximumTradeItems=8;
    private const float SocialTradeRange=6;
    private readonly Dictionary<string,SocialParty> _socialParties=[];
    private readonly Dictionary<uint,string> _socialPartyByCharacter=[];
    private readonly Dictionary<string,PendingPartyInvitation> _socialInvitations=[];
    private readonly Dictionary<string,SocialTrade> _socialTrades=[];
    private readonly Dictionary<uint,string> _socialTradeByCharacter=[];
    private readonly Dictionary<uint,long> _socialLastInvitation=[];
    private long _socialLastPresence;

    private bool HandleSocial(Peer peer,Packet packet,long now,string requestId)
    {
        if(packet.Opcode is not (SocialOp.StateRequest or SocialOp.FriendChange or SocialOp.PartyInvite or SocialOp.PartyRespond or SocialOp.PartyLeave or SocialOp.PartyKick or SocialOp.ChatSend or SocialOp.TradeInvite or SocialOp.TradeRespond or SocialOp.TradeOffer or SocialOp.TradeConfirm or SocialOp.TradeCancel))return false;
        if(peer.CharacterId is not uint id||!_players.TryGetValue(id,out var player)||player.PeerId!=peer.Id)
        {Reply(peer,packet.Opcode,false,"character_required",requestId);return true;}
        // Mutations have an explicit replay key; completed trades additionally disappear from the active-session index.
        if(packet.Opcode!=SocialOp.StateRequest&&string.IsNullOrWhiteSpace(requestId))
        {Reply(peer,packet.Opcode,false,"request_id_required",requestId);return true;}
        switch(packet.Opcode)
        {
            case SocialOp.StateRequest: SendSocialState(peer,requestId);break;
            case SocialOp.FriendChange: ChangeSocialFriend(peer,player,packet.Json<FriendChangeRequest>());break;
            case SocialOp.PartyInvite: InviteSocialParty(peer,player,packet.Json<SocialTargetRequest>(),now);break;
            case SocialOp.PartyRespond: RespondSocialParty(peer,player,packet.Json<SocialInvitationResponse>(),now);break;
            case SocialOp.PartyLeave: LeaveSocialParty(peer,player,requestId);break;
            case SocialOp.PartyKick: KickSocialParty(peer,player,packet.Json<SocialTargetRequest>());break;
            case SocialOp.ChatSend: SendSocialChat(peer,player,packet.Json<SocialChatRequest>(),now);break;
            case SocialOp.TradeInvite: InviteSocialTrade(peer,player,packet.Json<SocialTargetRequest>(),now);break;
            case SocialOp.TradeRespond: RespondSocialTrade(peer,player,packet.Json<SocialInvitationResponse>(),now);break;
            case SocialOp.TradeOffer: OfferSocialTrade(peer,player,packet.Json<TradeOfferRequest>(),now);break;
            case SocialOp.TradeConfirm: ConfirmSocialTrade(peer,player,packet.Json<TradeConfirmRequest>(),now);break;
            case SocialOp.TradeCancel: CancelSocialTradeRequest(peer,player,packet.Json<TradeCancelRequest>());break;
        }
        return true;
    }

    private CharacterRecord? ResolveSocialTarget(SocialTargetRequest request)
    {
        if(request.TargetCharacterId!=0)return _store.State.Characters.GetValueOrDefault(request.TargetCharacterId);
        string name=(request.TargetName??"").Trim();
        if(name.Length is <2 or >20)return null;
        return _store.State.Characters.Values.FirstOrDefault(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
    }
    private HashSet<uint> SocialFriends(uint id)
    {
        if(!_store.State.SocialState.TryGetValue("social_friends_v1:"+id,out var value)||value.ValueKind!=JsonValueKind.Array)return [];
        HashSet<uint> friends=[];
        foreach(var item in value.EnumerateArray())
        {
            if(item.ValueKind==JsonValueKind.Number&&item.TryGetUInt32(out uint friend)&&friend!=id&&_store.State.Characters.ContainsKey(friend))friends.Add(friend);
            if(friends.Count>=SocialMaximumFriends)break;
        }
        return friends;
    }
    private void ChangeSocialFriend(Peer peer,RuntimePlayer player,FriendChangeRequest request)
    {
        if(request.Action is not ("add" or "remove")){Reply(peer,SocialOp.FriendChange,false,"invalid_friend_action",request.RequestId);return;}
        var target=ResolveSocialTarget(request);
        if(target==null||target.Id==player.Record.Id){Reply(peer,SocialOp.FriendChange,false,"invalid_social_target",request.RequestId);return;}
        var friends=SocialFriends(player.Record.Id);
        if(request.Action=="add"&&friends.Count>=SocialMaximumFriends&&!friends.Contains(target.Id))
        {Reply(peer,SocialOp.FriendChange,false,"friend_limit",request.RequestId);return;}
        if(request.Action=="add")friends.Add(target.Id);else friends.Remove(target.Id);
        string key="social_friends_v1:"+player.Record.Id;
        bool existed=_store.State.SocialState.TryGetValue(key,out var previous);
        _store.State.SocialState[key]=JsonSerializer.SerializeToElement(friends.OrderBy(x=>x).ToArray(),WireJson.Options);
        try{SavePersistentState();}
        catch(Exception ex)when(ex is IOException or UnauthorizedAccessException)
        {
            if(existed)_store.State.SocialState[key]=previous;else _store.State.SocialState.Remove(key);
            FailSocialStorage();return;
        }
        Reply(peer,SocialOp.FriendChange,true,"",request.RequestId);SendSocialState(peer);
    }
    private SocialCharacter SocialCharacterInfo(uint id)
    {
        var c=_store.State.Characters[id];bool online=_players.TryGetValue(id,out var runtime);
        return new(){CharacterId=id,Name=c.Name,Level=c.Level,Online=online,MapId=c.MapId,ZoneId=online?runtime!.ZoneId:""};
    }
    private PartyState? SocialPartyInfo(uint id)
    {
        if(!_socialPartyByCharacter.TryGetValue(id,out string? partyId)||!_socialParties.TryGetValue(partyId,out var party))return null;
        return new(){PartyId=party.Id,LeaderId=party.LeaderId,MaximumMembers=SocialMaximumParty,Members=party.Members.Select(SocialCharacterInfo).ToList()};
    }
    private SocialInvitation SocialInvitationInfo(PendingPartyInvitation invitation)=>new()
    {
        InvitationId=invitation.Id,FromCharacterId=invitation.From,FromName=_store.State.Characters[invitation.From].Name,
        ToCharacterId=invitation.To,ToName=_store.State.Characters[invitation.To].Name,ExpiresAtUnixMs=invitation.Expires
    };
    private void SendSocialState(Peer peer,string requestId="")
    {
        if(peer.CharacterId is not uint id||!_players.TryGetValue(id,out var player)||player.PeerId!=peer.Id)return;
        SocialTrade? trade=null;
        if(_socialTradeByCharacter.TryGetValue(id,out string? tradeId))_socialTrades.TryGetValue(tradeId,out trade);
        Send(peer,SocialOp.State,new SocialState
        {
            RequestId=requestId,SelfId=id,Friends=SocialFriends(id).Select(SocialCharacterInfo).OrderByDescending(x=>x.Online).ThenBy(x=>x.Name).ToList(),
            Party=SocialPartyInfo(id),PartyInvitations=_socialInvitations.Values.Where(x=>x.From==id||x.To==id).Select(SocialInvitationInfo).ToList(),
            Trade=trade==null?null:SocialTradeInfo(trade)
        });
    }
    private void BroadcastSocialState()
    {
        foreach(var p in _peers.Values.Where(p=>p.CharacterId!=null))SendSocialState(p);
    }
    private bool SocialInvitationRateLimited(uint id,long now)
    {
        if(_socialLastInvitation.TryGetValue(id,out long last)&&now-last<1000)return true;
        _socialLastInvitation[id]=now;return false;
    }
    private IReadOnlyList<uint> GetPartyMembers(uint characterId)
    {
        return _socialPartyByCharacter.TryGetValue(characterId,out string? id)&&_socialParties.TryGetValue(id,out var party)?party.Members.ToArray():[characterId];
    }
    private bool IsPartyLeader(uint characterId)=>!_socialPartyByCharacter.TryGetValue(characterId,out string? id)||!_socialParties.TryGetValue(id,out var party)||party.LeaderId==characterId;
    private void InviteSocialParty(Peer peer,RuntimePlayer player,SocialTargetRequest request,long now)
    {
        uint self=player.Record.Id;var target=ResolveSocialTarget(request);
        if(target==null||target.Id==self||!_players.ContainsKey(target.Id)){Reply(peer,SocialOp.PartyInvite,false,"target_not_online",request.RequestId);return;}
        if(_socialPartyByCharacter.ContainsKey(target.Id)){Reply(peer,SocialOp.PartyInvite,false,"target_already_in_party",request.RequestId);return;}
        string partyId=_socialPartyByCharacter.GetValueOrDefault(self,"");
        if(partyId.Length>0&&(!IsPartyLeader(self)||_socialParties[partyId].Members.Count>=SocialMaximumParty))
        {Reply(peer,SocialOp.PartyInvite,false,IsPartyLeader(self)?"party_full":"party_leader_required",request.RequestId);return;}
        if(_socialInvitations.Values.Any(x=>x.From==self&&x.To==target.Id)){Reply(peer,SocialOp.PartyInvite,false,"invitation_pending",request.RequestId);return;}
        if(_socialInvitations.Count>=128||_socialInvitations.Values.Count(x=>x.To==target.Id)>=4||_socialInvitations.Values.Count(x=>x.From==self)>=4)
        {Reply(peer,SocialOp.PartyInvite,false,"invitation_limit",request.RequestId);return;}
        if(SocialInvitationRateLimited(self,now)){Reply(peer,SocialOp.PartyInvite,false,"invitation_rate_limited",request.RequestId);return;}
        string id=Guid.NewGuid().ToString("N");
        _socialInvitations.Add(id,new(){Id=id,From=self,To=target.Id,PartyId=partyId,Expires=now+30000});
        Reply(peer,SocialOp.PartyInvite,true,"",request.RequestId);BroadcastSocialState();
    }
    private void RespondSocialParty(Peer peer,RuntimePlayer player,SocialInvitationResponse request,long now)
    {
        if(request.InvitationId==null||!_socialInvitations.TryGetValue(request.InvitationId,out var invitation)||invitation.To!=player.Record.Id)
        {Reply(peer,SocialOp.PartyRespond,false,"invitation_not_found",request.RequestId);return;}
        if(invitation.Expires<=now)
        {_socialInvitations.Remove(invitation.Id);Reply(peer,SocialOp.PartyRespond,false,"invitation_expired",request.RequestId);BroadcastSocialState();return;}
        if(!request.Accept)
        {_socialInvitations.Remove(invitation.Id);Reply(peer,SocialOp.PartyRespond,true,"",request.RequestId);BroadcastSocialState();return;}
        string error="";SocialParty? party=null;
        if(!_players.ContainsKey(invitation.From))error="target_not_online";
        else if(_socialPartyByCharacter.ContainsKey(invitation.To))error="already_in_party";
        else if(_socialPartyByCharacter.TryGetValue(invitation.From,out string? existing))
        {
            party=_socialParties[existing];
            if(party.LeaderId!=invitation.From||(invitation.PartyId.Length>0&&invitation.PartyId!=party.Id))error="party_changed";
            else if(party.Members.Count>=SocialMaximumParty)error="party_full";
        }
        else if(invitation.PartyId.Length>0)error="party_changed";
        _socialInvitations.Remove(invitation.Id);
        if(error.Length>0){Reply(peer,SocialOp.PartyRespond,false,error,request.RequestId);BroadcastSocialState();return;}
        if(party==null)
        {
            party=new(){Id=Guid.NewGuid().ToString("N"),LeaderId=invitation.From,Members=[invitation.From]};
            _socialParties.Add(party.Id,party);_socialPartyByCharacter.Add(invitation.From,party.Id);
        }
        party.Members.Add(invitation.To);_socialPartyByCharacter.Add(invitation.To,party.Id);
        RemoveSocialInvitations(invitation.To);
        Reply(peer,SocialOp.PartyRespond,true,"",request.RequestId);BroadcastSocialState();
    }
    private void LeaveSocialParty(Peer peer,RuntimePlayer player,string requestId)
    {
        if(!_socialPartyByCharacter.ContainsKey(player.Record.Id)){Reply(peer,SocialOp.PartyLeave,false,"not_in_party",requestId);return;}
        RemoveSocialPartyMember(player.Record.Id);RemoveSocialInvitations(player.Record.Id);
        Reply(peer,SocialOp.PartyLeave,true,"",requestId);BroadcastSocialState();
    }
    private void KickSocialParty(Peer peer,RuntimePlayer player,SocialTargetRequest request)
    {
        var target=ResolveSocialTarget(request);uint self=player.Record.Id;
        if(!_socialPartyByCharacter.TryGetValue(self,out string? id)||!IsPartyLeader(self)){Reply(peer,SocialOp.PartyKick,false,"party_leader_required",request.RequestId);return;}
        if(target==null||target.Id==self||!_socialParties[id].Members.Contains(target.Id)){Reply(peer,SocialOp.PartyKick,false,"party_member_missing",request.RequestId);return;}
        RemoveSocialPartyMember(target.Id);RemoveSocialInvitations(target.Id);
        Reply(peer,SocialOp.PartyKick,true,"",request.RequestId);BroadcastSocialState();
    }
    private void RemoveSocialPartyMember(uint characterId)
    {
        if(!_socialPartyByCharacter.Remove(characterId,out string? id)||!_socialParties.TryGetValue(id,out var party))return;
        party.Members.Remove(characterId);
        if(party.Members.Count<2)
        {
            foreach(uint member in party.Members)_socialPartyByCharacter.Remove(member);
            _socialParties.Remove(id);
            foreach(var invitationId in _socialInvitations.Where(x=>x.Value.PartyId==id).Select(x=>x.Key).ToArray())_socialInvitations.Remove(invitationId);
        }
        else if(party.LeaderId==characterId)party.LeaderId=party.Members[0];
    }
    private bool RemoveSocialInvitations(uint characterId)
    {
        var ids=_socialInvitations.Where(x=>x.Value.From==characterId||x.Value.To==characterId).Select(x=>x.Key).ToArray();
        foreach(string id in ids)_socialInvitations.Remove(id);return ids.Length>0;
    }
    private void SendSocialChat(Peer peer,RuntimePlayer player,SocialChatRequest request,long now)
    {
        string text=(request.Text??"").Trim();
        if(text.Length<1||text.Length>Rules.ChatMaxLength||text.Any(char.IsControl)){Reply(peer,SocialOp.ChatSend,false,"invalid_chat",request.RequestId);return;}
        if(request.Channel is not ("private" or "party")){Reply(peer,SocialOp.ChatSend,false,"invalid_chat_channel",request.RequestId);return;}
        uint self=player.Record.Id,targetId=0;string partyId="";IEnumerable<uint> recipients;
        if(request.Channel=="private")
        {
            var target=ResolveSocialTarget(request);
            if(target==null||target.Id==self||!_players.ContainsKey(target.Id)){Reply(peer,SocialOp.ChatSend,false,"target_not_online",request.RequestId);return;}
            targetId=target.Id;recipients=[self,target.Id];
        }
        else
        {
            if(!_socialPartyByCharacter.TryGetValue(self,out string? existing)){Reply(peer,SocialOp.ChatSend,false,"not_in_party",request.RequestId);return;}
            partyId=existing;recipients=_socialParties[existing].Members;
        }
        if(now-player.LastChat<Rules.ChatCooldownMs){Reply(peer,SocialOp.ChatSend,false,"chat_rate_limited",request.RequestId);return;}
        player.LastChat=now;
        var line=new SocialChatLine{Sequence=++_chatSequence,UnixMilliseconds=now,Channel=request.Channel,CharacterId=self,Name=player.Record.Name,TargetCharacterId=targetId,PartyId=partyId,Text=text};
        foreach(uint recipient in recipients)
            if(_players.TryGetValue(recipient,out var online)&&_peers.TryGetValue(online.PeerId,out var connection))Send(connection,SocialOp.ChatLine,line);
        Reply(peer,SocialOp.ChatSend,true,"",request.RequestId);
    }

    private void InviteSocialTrade(Peer peer,RuntimePlayer player,SocialTargetRequest request,long now)
    {
        var target=ResolveSocialTarget(request);uint self=player.Record.Id;
        if(target==null||target.Id==self||!_players.TryGetValue(target.Id,out var other)){Reply(peer,SocialOp.TradeInvite,false,"target_not_online",request.RequestId);return;}
        if(target.Account==player.Record.Account){Reply(peer,SocialOp.TradeInvite,false,"trade_same_account",request.RequestId);return;}
        if(_socialTradeByCharacter.ContainsKey(self)||_socialTradeByCharacter.ContainsKey(target.Id)){Reply(peer,SocialOp.TradeInvite,false,"trade_busy",request.RequestId);return;}
        string eligibility=SocialTradeEligibility(player,other);
        if(eligibility.Length>0){Reply(peer,SocialOp.TradeInvite,false,eligibility,request.RequestId);return;}
        if(SocialInvitationRateLimited(self,now)){Reply(peer,SocialOp.TradeInvite,false,"invitation_rate_limited",request.RequestId);return;}
        string id=Guid.NewGuid().ToString("N");
        var trade=new SocialTrade{Id=id,From=self,To=target.Id,FromPeer=peer.Id,ToPeer=other.PeerId,CreatedAt=now,Expires=now+30000};
        _socialTrades.Add(id,trade);_socialTradeByCharacter.Add(self,id);_socialTradeByCharacter.Add(target.Id,id);
        Reply(peer,SocialOp.TradeInvite,true,"",request.RequestId);NotifySocialTrade(trade);BroadcastSocialState();
    }
    private string SocialTradeEligibility(RuntimePlayer one,RuntimePlayer two)
    {
        if(one.Record.Hp<=0||two.Record.Hp<=0)return "trade_player_dead";
        if(one.ZoneId!=two.ZoneId||one.Record.MapId!=two.Record.MapId)return "trade_different_zone";
        float distance=Vec3.Distance(one.Record.Position,two.Record.Position);
        if(!float.IsFinite(distance)||distance>SocialTradeRange)return "trade_out_of_range";
        return "";
    }
    private string ValidateSocialTradeParticipants(SocialTrade trade,long now)
    {
        if(now>=trade.Expires)return "trade_expired";
        if(!_players.TryGetValue(trade.From,out var one)||!_players.TryGetValue(trade.To,out var two)||one.PeerId!=trade.FromPeer||two.PeerId!=trade.ToPeer)return "trade_player_disconnected";
        return SocialTradeEligibility(one,two);
    }
    private SocialTrade? FindSocialTrade(Peer peer,uint self,string? tradeId,ushort opcode,string requestId)
    {
        if(tradeId==null||!_socialTrades.TryGetValue(tradeId,out var trade)||(trade.From!=self&&trade.To!=self))
        {Reply(peer,opcode,false,"trade_not_found",requestId);return null;}
        return trade;
    }
    private void RespondSocialTrade(Peer peer,RuntimePlayer player,SocialInvitationResponse request,long now)
    {
        var trade=FindSocialTrade(peer,player.Record.Id,request.InvitationId,SocialOp.TradeRespond,request.RequestId);if(trade==null)return;
        if(trade.To!=player.Record.Id||trade.Status!="invited"){Reply(peer,SocialOp.TradeRespond,false,"trade_response_not_allowed",request.RequestId);return;}
        if(!request.Accept){CancelSocialTrade(trade,"declined");Reply(peer,SocialOp.TradeRespond,true,"",request.RequestId);return;}
        string error=ValidateSocialTradeParticipants(trade,now);
        if(error.Length>0){CancelSocialTrade(trade,error);Reply(peer,SocialOp.TradeRespond,false,error,request.RequestId);return;}
        trade.Status="active";trade.Expires=now+120000;
        Reply(peer,SocialOp.TradeRespond,true,"",request.RequestId);NotifySocialTrade(trade);BroadcastSocialState();
    }
    private string ValidateSocialOffer(CharacterRecord owner,int gold,IReadOnlyList<InventoryItem> items)
    {
        if(gold<0||owner.Gold<gold)return "trade_insufficient_gold";
        if(items.Count>SocialMaximumTradeItems||items.Select(x=>x.InstanceId).Distinct().Count()!=items.Count)return "invalid_trade_items";
        foreach(var offered in items)
        {
            var owned=owner.Inventory.FirstOrDefault(x=>x.InstanceId==offered.InstanceId);
            if(owned==null||owned.Equipped||offered.Quantity<1||owned.Quantity<offered.Quantity)return "trade_item_unavailable";
            if(owned with{Quantity=offered.Quantity}!=offered)return "trade_item_changed";
        }
        return "";
    }
    private string ValidateSocialOffers(SocialTrade trade)
    {
        string error=ValidateSocialOffer(_store.State.Characters[trade.From],trade.FromGold,trade.FromItems);
        return error.Length>0?error:ValidateSocialOffer(_store.State.Characters[trade.To],trade.ToGold,trade.ToItems);
    }
    private void OfferSocialTrade(Peer peer,RuntimePlayer player,TradeOfferRequest request,long now)
    {
        var trade=FindSocialTrade(peer,player.Record.Id,request.TradeId,SocialOp.TradeOffer,request.RequestId);if(trade==null)return;
        if(trade.Status!="active"){Reply(peer,SocialOp.TradeOffer,false,"trade_not_accepted",request.RequestId);return;}
        string error=ValidateSocialTradeParticipants(trade,now);
        if(error.Length>0){CancelSocialTrade(trade,error);Reply(peer,SocialOp.TradeOffer,false,error,request.RequestId);return;}
        if(request.Revision!=trade.Revision){Reply(peer,SocialOp.TradeOffer,false,"trade_revision_changed",request.RequestId);NotifySocialTrade(trade);return;}
        if(request.Items==null||request.Items.Count>SocialMaximumTradeItems||request.Items.Any(x=>x==null||x.Quantity<=0)||request.Items.Select(x=>x.InstanceId).Distinct().Count()!=request.Items.Count)
        {Reply(peer,SocialOp.TradeOffer,false,"invalid_trade_items",request.RequestId);return;}
        List<InventoryItem> offered=[];
        foreach(var item in request.Items)
        {
            var owned=player.Record.Inventory.FirstOrDefault(x=>x.InstanceId==item.InstanceId);
            if(owned==null||owned.Equipped||owned.Quantity<item.Quantity){Reply(peer,SocialOp.TradeOffer,false,"trade_item_unavailable",request.RequestId);return;}
            offered.Add(owned with{Quantity=item.Quantity});
        }
        error=ValidateSocialOffer(player.Record,request.Gold,offered);
        if(error.Length>0){Reply(peer,SocialOp.TradeOffer,false,error,request.RequestId);return;}
        if(trade.Revision==int.MaxValue){CancelSocialTrade(trade,"trade_revision_limit");Reply(peer,SocialOp.TradeOffer,false,"trade_revision_limit",request.RequestId);return;}
        if(player.Record.Id==trade.From){trade.FromGold=request.Gold;trade.FromItems=offered;}else{trade.ToGold=request.Gold;trade.ToItems=offered;}
        trade.Revision++;trade.FromConfirmed=false;trade.ToConfirmed=false;trade.Expires=Math.Min(now+120000,trade.CreatedAt+300000);
        Reply(peer,SocialOp.TradeOffer,true,"",request.RequestId);NotifySocialTrade(trade);BroadcastSocialState();
    }
    private void ConfirmSocialTrade(Peer peer,RuntimePlayer player,TradeConfirmRequest request,long now)
    {
        var trade=FindSocialTrade(peer,player.Record.Id,request.TradeId,SocialOp.TradeConfirm,request.RequestId);if(trade==null)return;
        if(trade.Status!="active"){Reply(peer,SocialOp.TradeConfirm,false,"trade_not_accepted",request.RequestId);return;}
        string error=ValidateSocialTradeParticipants(trade,now);
        if(error.Length==0)error=ValidateSocialOffers(trade);
        if(error.Length>0){CancelSocialTrade(trade,error);Reply(peer,SocialOp.TradeConfirm,false,error,request.RequestId);return;}
        if(request.Revision!=trade.Revision){Reply(peer,SocialOp.TradeConfirm,false,"trade_revision_changed",request.RequestId);NotifySocialTrade(trade);return;}
        if(trade.FromGold==0&&trade.ToGold==0&&trade.FromItems.Count==0&&trade.ToItems.Count==0){Reply(peer,SocialOp.TradeConfirm,false,"empty_trade",request.RequestId);return;}
        if(player.Record.Id==trade.From)trade.FromConfirmed=true;else trade.ToConfirmed=true;
        if(!trade.FromConfirmed||!trade.ToConfirmed)
        {Reply(peer,SocialOp.TradeConfirm,true,"",request.RequestId);NotifySocialTrade(trade);BroadcastSocialState();return;}
        // The second confirmation rechecks both ownership sets and computes a complete replacement before touching either player.
        error=CommitSocialTrade(trade);
        if(error.Length>0)
        {trade.FromConfirmed=false;trade.ToConfirmed=false;Reply(peer,SocialOp.TradeConfirm,false,error,request.RequestId);NotifySocialTrade(trade);BroadcastSocialState();return;}
        trade.Status="completed";RemoveSocialTrade(trade);Reply(peer,SocialOp.TradeConfirm,true,"",request.RequestId);NotifySocialTrade(trade);BroadcastSocialState();
        foreach(uint id in new[]{trade.From,trade.To})if(_players.TryGetValue(id,out var online)&&_peers.TryGetValue(online.PeerId,out var connection))SendSnapshot(connection);
    }
    private string CommitSocialTrade(SocialTrade trade)
    {
        string validation=ValidateSocialOffers(trade);if(validation.Length>0)return validation;
        var from=_store.State.Characters[trade.From];var to=_store.State.Characters[trade.To];
        long fromGold=(long)from.Gold-trade.FromGold+trade.ToGold,toGold=(long)to.Gold-trade.ToGold+trade.FromGold;
        if(fromGold is <0 or >int.MaxValue||toGold is <0 or >int.MaxValue)return "trade_gold_overflow";
        var fromInventory=from.Inventory.ToList();var toInventory=to.Inventory.ToList();
        // IDs remain globally unique even after partial-stack transfers; no unchecked integer wrap is possible.
        var usedIds=_store.State.Characters.Values.SelectMany(x=>x.Inventory).Select(x=>x.InstanceId).ToHashSet();
        uint nextItemId=_store.State.NextItemId;
        string error=MoveSocialOfferedItems(fromInventory,toInventory,trade.FromItems,usedIds,ref nextItemId);
        if(error.Length==0)error=MoveSocialOfferedItems(toInventory,fromInventory,trade.ToItems,usedIds,ref nextItemId);
        if(error.Length>0)return error;
        if(fromInventory.Count>InventoryCapacity||toInventory.Count>InventoryCapacity)return "trade_inventory_full";
        if(fromInventory.Select(x=>x.InstanceId).Intersect(toInventory.Select(x=>x.InstanceId)).Any()||fromInventory.Select(x=>x.InstanceId).Distinct().Count()!=fromInventory.Count||toInventory.Select(x=>x.InstanceId).Distinct().Count()!=toInventory.Count)return "trade_duplicate_item_id";
        var previousFrom=from.Inventory;var previousTo=to.Inventory;int previousFromGold=from.Gold,previousToGold=to.Gold;uint previousNext=_store.State.NextItemId;
        from.Inventory=fromInventory;to.Inventory=toInventory;from.Gold=(int)fromGold;to.Gold=(int)toGold;_store.State.NextItemId=nextItemId;
        try{SavePersistentState();}
        catch(Exception ex)when(ex is IOException or UnauthorizedAccessException)
        {
            from.Inventory=previousFrom;to.Inventory=previousTo;from.Gold=previousFromGold;to.Gold=previousToGold;_store.State.NextItemId=previousNext;
            FailSocialStorage();return "storage_unavailable";
        }
        return "";
    }
    private static string MoveSocialOfferedItems(List<InventoryItem> source,List<InventoryItem> destination,IReadOnlyList<InventoryItem> offered,HashSet<uint> usedIds,ref uint nextItemId)
    {
        foreach(var transfer in offered)
        {
            int index=source.FindIndex(x=>x.InstanceId==transfer.InstanceId);
            if(index<0)return "trade_item_unavailable";
            var owned=source[index];
            if(owned.Equipped||owned.Quantity<transfer.Quantity||transfer.Quantity<1)return "trade_item_unavailable";
            if(owned.Quantity==transfer.Quantity){source.RemoveAt(index);destination.Add(owned);}
            else
            {
                while(nextItemId==0||usedIds.Contains(nextItemId))
                {if(nextItemId==uint.MaxValue)return "item_id_exhausted";nextItemId++;}
                if(nextItemId==uint.MaxValue)return "item_id_exhausted";
                uint allocated=nextItemId++;usedIds.Add(allocated);
                source[index]=owned with{Quantity=owned.Quantity-transfer.Quantity};destination.Add(owned with{InstanceId=allocated,Quantity=transfer.Quantity});
            }
        }
        return "";
    }
    private TradeState SocialTradeInfo(SocialTrade trade)=>new()
    {
        TradeId=trade.Id,Status=trade.Status,Reason=trade.Reason,InitiatorId=trade.From,RecipientId=trade.To,Revision=trade.Revision,ExpiresAtUnixMs=trade.Expires,MaximumRange=SocialTradeRange,
        Participants=[new(){CharacterId=trade.From,Name=_store.State.Characters[trade.From].Name,Gold=trade.FromGold,Items=trade.FromItems.ToList(),Confirmed=trade.FromConfirmed},new(){CharacterId=trade.To,Name=_store.State.Characters[trade.To].Name,Gold=trade.ToGold,Items=trade.ToItems.ToList(),Confirmed=trade.ToConfirmed}]
    };
    private void NotifySocialTrade(SocialTrade trade)
    {
        var state=SocialTradeInfo(trade);
        foreach(uint id in new[]{trade.From,trade.To})if(_players.TryGetValue(id,out var player)&&_peers.TryGetValue(player.PeerId,out var peer))Send(peer,SocialOp.TradeUpdate,state);
    }
    private void RemoveSocialTrade(SocialTrade trade)
    {
        _socialTrades.Remove(trade.Id);_socialTradeByCharacter.Remove(trade.From);_socialTradeByCharacter.Remove(trade.To);
    }
    private void CancelSocialTrade(SocialTrade trade,string reason)
    {
        trade.Status="cancelled";trade.Reason=reason;RemoveSocialTrade(trade);NotifySocialTrade(trade);BroadcastSocialState();
    }
    private void CancelSocialTradeRequest(Peer peer,RuntimePlayer player,TradeCancelRequest request)
    {
        var trade=FindSocialTrade(peer,player.Record.Id,request.TradeId,SocialOp.TradeCancel,request.RequestId);if(trade==null)return;
        CancelSocialTrade(trade,"cancelled_by_player");Reply(peer,SocialOp.TradeCancel,true,"",request.RequestId);
    }
    private void TickSocial(long now)
    {
        bool changed=false;
        foreach(var id in _socialInvitations.Where(x=>x.Value.Expires<=now||!_players.ContainsKey(x.Value.From)||!_players.ContainsKey(x.Value.To)).Select(x=>x.Key).ToArray())changed|=_socialInvitations.Remove(id);
        foreach(var trade in _socialTrades.Values.ToArray())
        {
            string error=ValidateSocialTradeParticipants(trade,now);
            if(error.Length==0&&trade.Status=="active")error=ValidateSocialOffers(trade);
            if(error.Length>0)CancelSocialTrade(trade,error);
        }
        if(changed||now-_socialLastPresence>=5000){_socialLastPresence=now;BroadcastSocialState();}
    }
    private void OnSocialDisconnect(Peer peer)
    {
        if(peer.CharacterId is not uint id)return;
        // An obsolete socket must not evict a replacement session's party or trade.
        if(_players.TryGetValue(id,out var current)&&current.PeerId!=peer.Id)return;
        if(_socialTradeByCharacter.TryGetValue(id,out string? tradeId)&&_socialTrades.TryGetValue(tradeId,out var trade))CancelSocialTrade(trade,"trade_player_disconnected");
        RemoveSocialInvitations(id);RemoveSocialPartyMember(id);_socialLastInvitation.Remove(id);BroadcastSocialState();
    }
    private void OnSocialZoneChange(uint characterId)
    {
        if(_socialTradeByCharacter.TryGetValue(characterId,out string? tradeId)&&_socialTrades.TryGetValue(tradeId,out var trade))CancelSocialTrade(trade,"trade_zone_changed");
        RemoveSocialInvitations(characterId);BroadcastSocialState();
    }
    private void FailSocialStorage()
    {
        // An atomic file replacement can fail after publication. Stop rather than continue on an ambiguous durable state.
        _stop.Cancel();_listener?.Stop();foreach(var peer in _peers.Values)peer.Close();
    }
    private sealed class SocialParty {public required string Id;public uint LeaderId;public List<uint> Members=[];}
    private sealed class PendingPartyInvitation {public required string Id;public uint From,To;public string PartyId="";public long Expires;}
    private sealed class SocialTrade
    {
        public required string Id;public uint From,To;public long FromPeer,ToPeer,CreatedAt,Expires;public string Status="invited",Reason="";public int Revision,FromGold,ToGold;
        public bool FromConfirmed,ToConfirmed;public List<InventoryItem> FromItems=[],ToItems=[];
    }
}
