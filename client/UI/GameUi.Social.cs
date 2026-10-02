using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SocialState? _social;
    private TradeState? _trade;
    private string _socialTab="friends",_socialTargetName="",_tradeDraftKey="";
    private uint _socialTargetId;
    private OptionButton? _chatChannel;
    private readonly List<SocialChatLine> _socialChat=[];
    private readonly Dictionary<uint,int> _tradeDraftItems=[];
    private int _tradeDraftGold;
    private bool _socialPending;
    private long _socialRevision;
    private void ResetSocial(){_social=null;_trade=null;_socialTargetId=0;_socialTargetName="";_socialPending=false;_tradeDraftKey="";_tradeDraftItems.Clear();_socialChat.Clear();}
    public void UpdateSelection(uint characterId,string name)
    {if(characterId==_self?.Id)return;_socialTargetId=characterId;_socialTargetName=name;if(_section=="social")RenderSection();SetStatus($"已选中 {name} · 可在侠友面板私聊、组队或交易");}
    public void OpenSocial(){if(Page!="world")return;OpenNotebook("social");Request?.Invoke(SocialOp.StateRequest,new EmptyRequest());}
    private void SendSocial(ushort opcode,Versioned payload)
    {if(_socialPending)return;_socialPending=true;Request?.Invoke(opcode,payload);if(_section=="social")RenderSection();}
    private void HandleSocialResult(ActionResult result)
    {if(result.RequestOpcode<1800||result.RequestOpcode>=1900)return;_socialPending=false;if(_section=="social")RenderSection();}
    private bool HandleSocialPacket(Packet packet)
    {
        switch(packet.Opcode)
        {
            case SocialOp.State:
                var previousInvitations=_social?.PartyInvitations.Select(i=>i.InvitationId).ToHashSet()??[];
                _social=packet.Json<SocialState>();if(_social.Trade is not null)_trade=_social.Trade;_socialRevision++;
                var incoming=_social.PartyInvitations.FirstOrDefault(i=>i.ToCharacterId==_self?.Id&&!previousInvitations.Contains(i.InvitationId));
                if(incoming is not null)SetStatus($"{incoming.FromName} 邀请你加入队伍 · 请打开侠友面板处理");
                if(_section=="social"&&!TextFocused)RenderSection();return true;
            case SocialOp.TradeUpdate:
                var previousId=_trade?.TradeId;_trade=packet.Json<TradeState>();_socialPending=false;_socialRevision++;
                if(_trade.Status=="invited"&&_trade.RecipientId==_self?.Id&&previousId!=_trade.TradeId)SetStatus("收到一份交易邀请 · 打开交易面板选择接受或拒绝");
                if(_trade.Status=="completed")SetStatus("交易已完成，物品与银两已由服务器结算");
                if(_trade.Status=="cancelled")SetStatus("交易已取消"+(_trade.Reason==""?"":" · "+SocialReason(_trade.Reason)));
                if(_section=="social")RenderSection();return true;
            case SocialOp.ChatLine:
                var line=packet.Json<SocialChatLine>();_socialChat.Add(line);if(_socialChat.Count>80)_socialChat.RemoveRange(0,_socialChat.Count-80);
                if(line.Channel=="private"&&line.CharacterId!=_self?.Id)SetStatus($"{line.Name} 发来私聊 · 可切换私聊频道查看");
                UpdateChatLog();return true;
            default:return false;
        }
    }
    private void UpdateChatLog()
    {
        if(Page!="world"||_chatLog is null)return;var channel=_chatChannel?.Selected??0;
        if(channel==0)_chatLog.Text=string.Join("\n",(_snapshot?.Chat??[]).TakeLast(4).Select(m=>$"{m.Name}：{m.Text}"));
        else _chatLog.Text=string.Join("\n",_socialChat.Where(m=>m.Channel==(channel==1?"party":"private")).TakeLast(4).Select(m=>$"[{(channel==1?"队":"私")}] {m.Name}：{m.Text}"));
        if(_chatLog.Text=="")_chatLog.Text=channel switch{1=>"队伍频道 · 组队后可发言",2=>"私聊频道 · 先在侠友面板选择对象",_=>"世界频道 · 按 Enter 发言"};
        if(_chatInput is not null)_chatInput.PlaceholderText=channel==2?$"私聊给 {(_socialTargetName==""?"未选择对象":_socialTargetName)}":channel==1?"发送到队伍…":"发送到世界…";
    }
    private void RenderSocial()
    {
        if(_view is null||_self is null)return;Heading("侠友往来","结伴同行，传书问候；交易需双方核对当前出价后各自确认");
        var nav=Ui.Row(_view);foreach(var pair in new[]{("friends","侠 友"),("party","队 伍"),("trade","交 易")})
        {var tab=pair.Item1;var b=Ui.Button(pair.Item2,()=>{_socialTab=tab;RenderSection();},new Vector2(104,38));b.Name="SocialTab_"+tab;b.Modulate=tab==_socialTab?Ui.Gold:Colors.White;nav.AddChild(b);}
        Ui.Spacer(nav);nav.AddChild(Ui.Button("刷新",()=>Request?.Invoke(SocialOp.StateRequest,new EmptyRequest()),new Vector2(84,38)));
        var target=Ui.Row(_view);var name=Ui.Input("侠客姓名，或点击地图中的玩家");name.Text=_socialTargetName;name.Name="SocialTargetName";name.CustomMinimumSize=new Vector2(350,40);target.AddChild(name);
        var choose=Ui.Button("选择对象",()=>{_socialTargetName=name.Text.Trim();_socialTargetId=0;name.ReleaseFocus();RenderSection();},new Vector2(112,40));choose.Name="SocialChooseTarget";target.AddChild(choose);name.TextSubmitted+=_=>{_socialTargetName=name.Text.Trim();_socialTargetId=0;name.ReleaseFocus();RenderSection();};
        switch(_socialTab){case "friends":RenderFriends();break;case "party":RenderParty();break;case "trade":RenderTrade();break;}
    }
    private SocialTargetRequest SocialTarget()=>new(){TargetCharacterId=_socialTargetId,TargetName=_socialTargetName,RequestId=RequestToken()};
    private bool HasSocialTarget=>_socialTargetId!=0||!string.IsNullOrWhiteSpace(_socialTargetName);
    private void RenderFriends()
    {
        if(_view is null||_self is null)return;var actions=Ui.Row(_view);
        var add=Ui.Button("添加侠友",()=>SendSocial(SocialOp.FriendChange,new FriendChangeRequest{Action="add",TargetCharacterId=_socialTargetId,TargetName=_socialTargetName,RequestId=RequestToken()}),new Vector2(132,40));add.Name="AddFriend";add.Disabled=!HasSocialTarget||_socialPending;actions.AddChild(add);
        var whisper=Ui.Button("开始私聊",()=>{if(_chatChannel is not null)_chatChannel.Selected=2;CloseModal();UpdateChatLog();FocusChat();},new Vector2(132,40));whisper.Name="WhisperTarget";whisper.Disabled=!HasSocialTarget;actions.AddChild(whisper);
        _view.AddChild(Ui.Label($"侠友 {_social?.Friends.Count??0}/100",17,Ui.Muted));
        foreach(var friend in _social?.Friends??[])
        {
            var row=Ui.Row(Ui.Column(Ui.Card(_view),0));row.AddChild(SourceIcons.View("icon_haoYou",38));row.AddChild(Ui.Wrap($"{friend.Name} · Lv.{friend.Level}\n"+(friend.Online?"在线 · "+MapName(friend.MapId):"离线"),18,friend.Online?Ui.Jade:Ui.Muted));
            var select=Ui.Button("选中",()=>UpdateSelection(friend.CharacterId,friend.Name),new Vector2(76,38));select.Name="SelectFriend_"+friend.CharacterId;row.AddChild(select);
            var remove=Ui.Button("移除",()=>SendSocial(SocialOp.FriendChange,new FriendChangeRequest{Action="remove",TargetCharacterId=friend.CharacterId,RequestId=RequestToken()}),new Vector2(76,38));remove.Disabled=_socialPending;row.AddChild(remove);
        }
        if((_social?.Friends.Count??0)==0)_view.AddChild(Ui.Wrap("还没有添加侠友。输入角色名，或点击同图玩家后添加",18,Ui.Muted));
    }
    private void RenderParty()
    {
        if(_view is null||_self is null)return;
        foreach(var invitation in _social?.PartyInvitations??[])
        {
            if(invitation.ToCharacterId!=_self.Id){_view.AddChild(Ui.Wrap($"已邀请 {invitation.ToName}，等待对方回应",17,Ui.Muted));continue;}
            var row=Ui.Row(Ui.Column(Ui.Card(_view,Ui.Gold),0));row.AddChild(Ui.Wrap(invitation.FromName+" 邀请你结伴同行",18,Ui.Gold));
            var accept=Ui.Button("接受",()=>SendSocial(SocialOp.PartyRespond,new SocialInvitationResponse{InvitationId=invitation.InvitationId,Accept=true,RequestId=RequestToken()}),new Vector2(88,40));accept.Name="PartyAccept_"+invitation.InvitationId;accept.Disabled=_socialPending;row.AddChild(accept);
            var decline=Ui.Button("婉拒",()=>SendSocial(SocialOp.PartyRespond,new SocialInvitationResponse{InvitationId=invitation.InvitationId,Accept=false,RequestId=RequestToken()}),new Vector2(88,40));decline.Disabled=_socialPending;row.AddChild(decline);
        }
        var controls=Ui.Row(_view);var invite=Ui.Button("邀请选中侠友",()=>SendSocial(SocialOp.PartyInvite,SocialTarget()),new Vector2(172,42));invite.Name="InviteParty";invite.Disabled=!HasSocialTarget||_socialPending;controls.AddChild(invite);
        var party=_social?.Party;
        if(party is null){_view.AddChild(Ui.Wrap("当前尚未组队。小队最多四人，对方接受邀请后加入",18,Ui.Muted));return;}
        var leave=Ui.Button("离开队伍",()=>SendSocial(SocialOp.PartyLeave,new EmptyRequest{RequestId=RequestToken()}),new Vector2(132,42));leave.Name="LeaveParty";leave.Disabled=_socialPending;controls.AddChild(leave);
        _view.AddChild(Ui.Label($"队伍 {party.Members.Count}/{party.MaximumMembers}",19,Ui.Gold));
        foreach(var member in party.Members)
        {
            var row=Ui.Row(Ui.Column(Ui.Card(_view),0));row.AddChild(Ui.Wrap($"{member.Name} · Lv.{member.Level}"+(member.CharacterId==party.LeaderId?" · 队长":"")+"\n"+(member.Online?"在线 · "+MapName(member.MapId):"离线"),18));
            if(member.CharacterId!=_self.Id)row.AddChild(Ui.Button("选中",()=>UpdateSelection(member.CharacterId,member.Name),new Vector2(76,38)));
            if(party.LeaderId==_self.Id&&member.CharacterId!=_self.Id){var kick=Ui.Button("移出",()=>SendSocial(SocialOp.PartyKick,new SocialTargetRequest{TargetCharacterId=member.CharacterId,RequestId=RequestToken()}),new Vector2(76,38));kick.Disabled=_socialPending;row.AddChild(kick);}
        }
        _view.AddChild(Ui.Button("切换队伍聊天",()=>{if(_chatChannel is not null)_chatChannel.Selected=1;CloseModal();UpdateChatLog();FocusChat();},new Vector2(0,42)));
    }
    private void RenderTrade()
    {
        if(_view is null||_self is null)return;
        var trade=_trade;
        if(trade is null||trade.Status is "completed" or "cancelled")
        {
            if(trade is not null)_view.AddChild(Ui.Label(trade.Status=="completed"?"上次交易已完成":"上次交易已取消",19,trade.Status=="completed"?Ui.Jade:Ui.Muted));
            _view.AddChild(Ui.Wrap("双方需在同地图、相距六米内且存活。出价修改后，双方原有确认都会撤销；只有同一版本的双方确认才会结算",18));
            var invite=Ui.Button("向选中侠友发起交易",()=>SendSocial(SocialOp.TradeInvite,SocialTarget()),new Vector2(270,46));invite.Name="InviteTrade";invite.Disabled=!HasSocialTarget||_socialPending||_self.Dead;_view.AddChild(invite);return;
        }
        if(trade.Status=="invited")
        {
            var from=trade.Participants.FirstOrDefault(p=>p.CharacterId==trade.InitiatorId)?.Name??"对方";
            _view.AddChild(Ui.Wrap(trade.RecipientId==_self.Id?$"{from} 希望与你交易。接受后可查看并提交出价":"交易邀请已发出，等待对方接受",21,Ui.Gold));var row=Ui.Row(_view);
            if(trade.RecipientId==_self.Id)
            {
                var accept=Ui.Button("接受交易邀请",()=>SendSocial(SocialOp.TradeRespond,new SocialInvitationResponse{InvitationId=trade.TradeId,Accept=true,RequestId=RequestToken()}),new Vector2(180,46));accept.Name="AcceptTrade";accept.Disabled=_socialPending;row.AddChild(accept);
                var refuse=Ui.Button("拒绝",()=>SendSocial(SocialOp.TradeRespond,new SocialInvitationResponse{InvitationId=trade.TradeId,Accept=false,RequestId=RequestToken()}),new Vector2(110,46));refuse.Name="DeclineTrade";refuse.Disabled=_socialPending;row.AddChild(refuse);
            }
            else row.AddChild(CancelTradeButton(trade));return;
        }
        var own=trade.Participants.FirstOrDefault(p=>p.CharacterId==_self.Id);if(own is null){_view.AddChild(Ui.Wrap("等待服务器同步交易参与者…",18,Ui.Muted));return;}
        var draftKey=trade.TradeId+":"+trade.Revision;
        if(_tradeDraftKey!=draftKey){_tradeDraftKey=draftKey;_tradeDraftGold=own.Gold;_tradeDraftItems.Clear();foreach(var item in own.Items)_tradeDraftItems[item.InstanceId]=item.Quantity;}
        _view.AddChild(Ui.Label($"当前出价版本 {trade.Revision} · 保持双方相距 {trade.MaximumRange:0.#} 米以内",17,Ui.Gold));
        var offers=Ui.Row(_view);
        foreach(var participant in trade.Participants)
        {
            var c=Ui.Column(Ui.Card(offers,participant.Confirmed?Ui.Jade:null),0);c.AddChild(Ui.Label(participant.Name+(participant.CharacterId==_self.Id?"（你）":""),21,Ui.Gold));c.AddChild(Ui.Label(participant.Confirmed?"已确认当前版本":"尚未确认",16,participant.Confirmed?Ui.Jade:Ui.Muted));c.AddChild(Ui.Label($"银两：{participant.Gold}",18));
            foreach(var item in participant.Items)c.AddChild(Ui.Wrap($"{item.Name} ×{item.Quantity}"+(item.UpgradeLevel>0?$" +{item.UpgradeLevel}":""),16));
            if(participant.Items.Count==0)c.AddChild(Ui.Label("尚未放入物品",16,Ui.Muted));
        }
        Ui.Divider(_view);_view.AddChild(Ui.Label("编辑我的出价",20,Ui.Gold));
        var goldRow=Ui.Row(_view);goldRow.AddChild(Ui.Label("银两",17));var gold=new SpinBox{MinValue=0,MaxValue=_self.Gold,Step=1,Value=_tradeDraftGold,CustomMinimumSize=new Vector2(170,40)};gold.Name="TradeGold";gold.ValueChanged+=v=>_tradeDraftGold=(int)v;goldRow.AddChild(gold);goldRow.AddChild(Ui.Label($"持有 {_self.Gold}",16,Ui.Muted));
        var eligible=_self.Inventory.Where(i=>!i.Equipped).ToList();
        if(eligible.Count>0)
        {
            var itemRow=Ui.Row(_view);var choice=new OptionButton{CustomMinimumSize=new Vector2(340,42)};choice.Name="TradeItemChoice";
            foreach(var item in eligible)choice.AddItem($"{item.Name} ×{item.Quantity}");itemRow.AddChild(choice);
            var quantity=new SpinBox{MinValue=1,MaxValue=eligible[0].Quantity,Value=1,Step=1,CustomMinimumSize=new Vector2(110,42)};quantity.Name="TradeQuantity";itemRow.AddChild(quantity);choice.ItemSelected+=i=>{quantity.MaxValue=eligible[(int)i].Quantity;quantity.Value=1;};
            var add=Ui.Button("加入出价",()=>{var item=eligible[choice.Selected];if(_tradeDraftItems.Count>=8&&!_tradeDraftItems.ContainsKey(item.InstanceId)){SetStatus("一次交易最多放入8种物品",true);return;}_tradeDraftItems[item.InstanceId]=(int)quantity.Value;RenderSection();},new Vector2(130,42));add.Name="TradeAddItem";add.Disabled=_socialPending;itemRow.AddChild(add);
        }
        foreach(var (id,count) in _tradeDraftItems.ToList())
        {var item=_self.Inventory.FirstOrDefault(i=>i.InstanceId==id);var row=Ui.Row(_view);row.AddChild(Ui.Wrap($"待提交：{item?.Name??id.ToString()} ×{count}",16,Ui.Muted));row.AddChild(Ui.Button("移除",()=>{_tradeDraftItems.Remove(id);RenderSection();},new Vector2(80,34)));}
        var foot=Ui.Row(_view);
        var submit=Ui.Button("提交我的出价",()=>SendSocial(SocialOp.TradeOffer,new TradeOfferRequest{TradeId=trade.TradeId,Revision=trade.Revision,Gold=_tradeDraftGold,Items=_tradeDraftItems.Select(kv=>new TradeItemOffer{InstanceId=kv.Key,Quantity=kv.Value}).ToList(),RequestId=RequestToken()}),new Vector2(174,46));submit.Name="SubmitTradeOffer";submit.Disabled=_socialPending;foot.AddChild(submit);
        var confirm=Ui.Button(own.Confirmed?"已确认，等待对方":$"确认第 {trade.Revision} 版出价",()=>{
            if(!TradeDraftMatches(own)){SetStatus("出价尚有未提交的修改，请先提交我的出价",true);return;}
            SendSocial(SocialOp.TradeConfirm,new TradeConfirmRequest{TradeId=trade.TradeId,Revision=trade.Revision,RequestId=RequestToken()});
        },new Vector2(228,46));confirm.Name="ConfirmTrade";confirm.Disabled=own.Confirmed||_socialPending;foot.AddChild(confirm);foot.AddChild(CancelTradeButton(trade));
        _view.AddChild(Ui.Wrap("确认前请核对上方双方银两、物品数量与强化等级。关闭手记不会替你确认交易",15,Ui.Muted));
    }
    private bool TradeDraftMatches(TradeParticipant own)=>_tradeDraftGold==own.Gold&&_tradeDraftItems.Count==own.Items.Count&&own.Items.All(i=>_tradeDraftItems.GetValueOrDefault(i.InstanceId)==i.Quantity);
    private Button CancelTradeButton(TradeState trade)
    {var b=Ui.Button("取消交易",()=>SendSocial(SocialOp.TradeCancel,new TradeCancelRequest{TradeId=trade.TradeId,RequestId=RequestToken()}),new Vector2(126,46));b.Name="CancelTrade";b.Disabled=_socialPending;return b;}
    private static string SocialReason(string reason)=>reason switch{"out_of_range"=>"距离过远","disconnected"=>"一方断开连接","declined"=>"对方婉拒","expired"=>"邀请已过期","cancelled"=>"一方取消",_=>reason};
}
