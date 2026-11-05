using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private NpcDialogue? _sourceNpcDialogue;
    private string _sourceQuestId="";
    private int _sourceDialogueIndex;
    private bool _sourceDialogueCompleted;
    private SourceScrollRegion? _sourceDialogueScroll;
    private object? _sourceTaskViewIdentity;
    private readonly Dictionary<string,(string QuestId,object? TaskView)> _sourceQuestRequests=[];
    public int SourceDialogueRemaining=>_section=="source-dialogue"&&_sourceNpcDialogue!=null?Math.Max(0,_sourceNpcDialogue.Lines.Count-_sourceDialogueIndex):0;
    private void ResetSourceQuestPanel(){_sourceNpcDialogue=null;_sourceQuestId="";_sourceDialogueScroll=null;_sourceDialogueCompleted=false;_sourceTaskViewIdentity=null;}
    private void ShowSourceDialogue(NpcDialogue dialogue)
    {
        if(Page!="world")return;
        if(dialogue.Lines.Count==0){ShowSourceNpcMenu(dialogue);return;}
        var p=OpenRetainedPanel("LegacyDialogueForm","source-dialogue");_sourceNpcDialogue=dialogue;_sourceDialogueIndex=0;_sourceDialogueCompleted=false;
        if(p.Component<Button>("$closeBtn")is {} close)close.Name="CloseDialogue";
        p.Bind("$clicksBtn",AdvanceSourceDialogue,"DialogueNext");ShowSourceDialogueLine(p);
    }
    private void ShowSourceDialogueLine(SourcePrefabView p)
    {
        if(_sourceNpcDialogue==null)return;
        var rich=p.SetRichText("$connectLbl",_sourceNpcDialogue.Lines[_sourceDialogueIndex].Text,_sourceNpcDialogue.Title,_self?.Name??"");if(rich==null)return;
        rich.Name="DialogueText";
        if(_sourceDialogueScroll==null)
        {
            // Original text origin and width; viewport remains inside the source
            // backdrop. Long original lines scroll, never truncate or paginate.
            var owner=(Control)rich.GetParent();var bg=p.Object("bg")?.GetChildren().OfType<SourcePrefabImage>().FirstOrDefault();
            float height=rich.Size.Y;
            if(bg!=null){var frame=SourcePrefabView.BoundsIn(bg,owner);float inset=rich.Position.Y-frame.Position.Y;height=Math.Max(30,frame.End.Y-rich.Position.Y-Math.Max(0,inset));}
            var content=new Control{Name="SourceDialogueTextContent",Position=rich.Position,MouseFilter=MouseFilterEnum.Ignore};owner.AddChild(content);rich.Reparent(content,false);rich.Position=Vector2.Zero;
            _sourceDialogueScroll=p.MakeScroll(owner,new Rect2(content.Position,new Vector2(rich.Size.X,height)),content,"DialogueTextScroll");_sourceDialogueScroll.ZIndex=rich.ZIndex;_sourceDialogueScroll.ZAsRelative=false;_sourceDialogueScroll.Changed+=UpdateSourceDialogueNext;_sourceDialogueScroll.Activated+=AdvanceSourceDialogue;
        }
        _sourceDialogueScroll.RefreshBounds();_sourceDialogueScroll.SetOffset(0);UpdateSourceDialogueNext();
    }
    private void UpdateSourceDialogueNext()
    {
        if(_sourcePanel?.Component<Button>("$clicksBtn")is {} next){next.Disabled=_sourceDialogueScroll?.AtBottom==false;next.TooltipText=next.Disabled?"请滚动读完这段原对白":"点击继续原对白";}
    }
    private void AdvanceSourceDialogue()
    {
        var dialogue=_sourceNpcDialogue;var panel=_sourcePanel;if(dialogue==null||panel==null||_sourceDialogueCompleted||_section!="source-dialogue"||_sourceDialogueScroll?.AtBottom==false)return;
        _sourceDialogueIndex++;
        if(_sourceDialogueIndex<dialogue.Lines.Count){ShowSourceDialogueLine(panel);return;}
        _sourceDialogueCompleted=true;
        // Only the actual final user advance consumes the server challenge.
        // Esc, close, switching a panel, or receiving a snapshot never does.
        if(dialogue.TalkQuestId!=0&&dialogue.DialogueToken.Length>0)
            SendSourceQuest(new QuestRequest{QuestId=dialogue.TalkQuestId.ToString(),Action="talk",NpcId=dialogue.NpcId,DialogueToken=dialogue.DialogueToken,RequestId=RequestToken()});
        ShowSourceNpcMenu(dialogue);
    }
    private IEnumerable<QuestState> SourceNpcQuests(NpcDialogue d)
    {
        var current=_self?.Quests??[];IEnumerable<QuestState> items=d.Quests.Count>0?d.Quests:string.IsNullOrEmpty(d.Quest.Id)?[]:new[]{d.Quest};foreach(var q in items)yield return current.FirstOrDefault(x=>x.Id==q.Id)??q;
    }
    private void ShowSourceNpcMenu(NpcDialogue dialogue)
    {
        var p=OpenRetainedPanel("LegacyNpcMainWindow","source-npc");_sourceNpcDialogue=dialogue;
        if(p.Component<Button>("$closeBtn")is {} close)close.Name="CloseDialogue";p.Bind("$bgBtn",()=>{});
        var grid=p.Object("$selectGrid?");var template=grid==null?null:p.GridTemplate(grid);if(grid==null||template==null)return;template.Visible=false;
        var options=new List<(string Text,string Name,Action Action,bool Enabled,string Hint)>();
        foreach(var q in SourceNpcQuests(dialogue))
        {var quest=q;options.Add((q.Name+" · "+SourceQuestStatus(q),"NpcQuest_"+q.Id,()=>OpenSourceTask(quest,dialogue.NpcId),true,SourceQuestGoal(q)));}
        var npc=_snapshot?.Npcs.FirstOrDefault(n=>n.Id==dialogue.NpcId);
        if(UnityRuntimeEnabled&&npc!=null)foreach(var f in npc.Functions)options.Add(($"原服务 {f.Type} · 待恢复","NpcService_"+f.Id,()=>{},false,$"原服务编号 {f.Id}，类型 {f.Type}，业务宿主尚未恢复"));
        if(!UnityRuntimeEnabled)
        {
            if(npc?.Role=="shop")options.Add(("看看货品","DialogueShop",OpenShop,true,""));else if(npc?.Role=="forge")options.Add(("锻造兵刃","DialogueForge",OpenCrafting,true,""));
            options.Add(("查看任务","DialogueQuests",OpenSourceQuests,true,""));options.Add(("查看驿路","DialogueTravel",OpenTravel,true,""));
        }
        string text=dialogue.Lines.Count>0?dialogue.Lines[^1].Text:dialogue.Text;
        var rich=p.SetRichText("$connectLbl",text,dialogue.Title,_self?.Name??"");
        Rect2? original=p.PanelClip(grid);Rect2 bounds=original??default;float row=p.GridCell(grid).Y;
        if(rich!=null&&original is Rect2 clip)
        {
            var labelOwner=(Control)rich.GetParent();var gridParent=(Control)grid.GetParent();var labelRect=SourcePrefabView.BoundsIn(rich,gridParent);
            float bottom=grid.Position.Y+clip.End.Y;float maximum=Math.Max(30,bottom-labelRect.Position.Y-17-row);float shown=Math.Min(rich.Size.Y,maximum);
            var content=new Control{Name="SourceNpcTextContent",Position=rich.Position,MouseFilter=MouseFilterEnum.Ignore};labelOwner.AddChild(content);rich.Reparent(content,false);rich.Position=Vector2.Zero;var textScroll=p.MakeScroll(labelOwner,new Rect2(content.Position,new Vector2(rich.Size.X,shown)),content,"NpcTextScroll");textScroll.ZIndex=rich.ZIndex;textScroll.ZAsRelative=false;
            float top=labelRect.Position.Y+shown+17-grid.Position.Y;bounds=new Rect2(clip.Position.X,top,clip.Size.X,Math.Max(0,clip.End.Y-top));
        }
        float start=bounds.Position.Y-(original?.Position.Y??0);
        for(int i=0;i<options.Count;i++)
        {
            var option=options[i];var slot=p.CloneSubtree(template,grid);slot.Position=template.Position+new Vector2(0,start+i*row);TextIn(slot,"$nameLbl",option.Text);if(FirstButton(slot)is {} button){button.Name=option.Name;button.Disabled=!option.Enabled;button.TooltipText=option.Hint;button.Pressed+=option.Action;}
        }
        if(original!=null)
        {
            var content=new Control{Name="SourceNpcOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(content);foreach(var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray()){var pos=child.Position;child.Reparent(content,false);child.Position=pos;}p.MakeScroll(grid,bounds,content,"NpcOptionsScroll").BindOptionButtonDrag();
        }
    }
    private static string SourceQuestStatus(QuestState q)=>q.Claimed?"已完成":q.BlockedReason.Length>0?"有条件未满足":q.Accepted?(q.Progress>=q.Required?"待交付":"进行中"):"可接任务";
    private string SourceQuestGoal(QuestState q)
    {
        if(!UnityRuntimeEnabled)return $"进度 {q.Progress}/{q.Required}";
        var goals=q.Conditions.Select(c=>c.Type switch{1=>$"与 {q.VerifierName} 对话 {c.Progress}/{c.Required}",2=>$"击败源目标 {string.Join('、',c.TargetIds)}  {c.Progress}/{c.Required}",_=>$"原条件 {c.Type}，目标 {string.Join('、',c.TargetIds)}  {c.Progress}/{c.Required}"}).ToList();
        if(q.BlockedReason.Length>0)goals.Add("当前限制："+SourceQuestBlock(q.BlockedReason));
        if(!q.Accepted)goals.Add("接取："+q.PublisherName);else if(!q.Claimed)goals.Add("交付："+q.VerifierName);return string.Join("\n",goals);
    }
    private static string SourceQuestBlock(string code)=>code switch{"native_combat_host_unavailable"=>"原战斗宿主未恢复","native_condition_8_unresolved"=>"原条件类型8尚未恢复","quest_prerequisite_required"=>"前置任务未完成","level_required"=>"角色等级不足",_=>code};
    private void OpenSourceTask(QuestState quest,uint npcId)
    {
        var p=OpenRetainedPanel("LegacyTaskForm","source-task");_sourceQuestId=quest.Id;_sourceTaskViewIdentity=new object();
        p.SetText("$taskName",quest.Name);p.SetText("$taskTarget",SourceQuestGoal(quest));p.SetText("$taskDes",string.IsNullOrEmpty(quest.Description)?"原任务描述为空":quest.Description);p.SetText("$taskexp",UnityRuntimeEnabled?$"经验 {quest.RewardExperience}":$"经验 {quest.RewardExperience} · 银两 {quest.RewardGold}");p.SetVisible("$awardGrid?",false);
        if(p.Component<Button>("$helpBtn")is {} help){help.Disabled=true;help.TooltipText="原任务帮助回调未恢复";}
        p.SetVisible("$taskInBtn",!quest.Accepted&&!quest.Claimed);p.SetVisible("$FinishBtn",quest.Accepted&&!quest.Claimed);
        var accept=p.Bind("$taskInBtn",()=>SendSourceQuest(new QuestRequest{QuestId=quest.Id,Action="accept",NpcId=npcId,RequestId=RequestToken()}),"TaskAccept_"+quest.Id);
        if(accept!=null){accept.Disabled=UnityRuntimeEnabled?!quest.CanAccept:quest.Claimed||quest.RequiredLevel>(_self?.Level??0);accept.TooltipText=SourceQuestGoal(quest);}
        var claim=p.Bind("$FinishBtn",()=>SendSourceQuest(new QuestRequest{QuestId=quest.Id,Action="claim",NpcId=npcId,RequestId=RequestToken()}),"TaskClaim_"+quest.Id);
        if(claim!=null){claim.Disabled=UnityRuntimeEnabled?!quest.CanClaim:quest.Progress<quest.Required||quest.Claimed;claim.TooltipText=SourceQuestGoal(quest);}
        // The pinned TaskForm consumer is absent. Retain its authored group
        // positions; only expand downstream groups by original text growth.
        string[] groups={"tasknametitle","tasktargettitle","taskdesctitle","taskprizestitle"};float previousBottom=float.NegativeInfinity;
        foreach(string name in groups)if(p.Object(name)is {} group)
        {var bounds=SourcePrefabView.VisibleWidgetBounds(group);if(group.Position.Y+bounds.Position.Y<previousBottom)group.Position=new Vector2(group.Position.X,previousBottom-bounds.Position.Y);previousBottom=group.Position.Y+bounds.End.Y;}
        if(p.Object("Scroll View")is {} scroll)p.MakePanelScroll(scroll,"TaskTextScroll");
    }
    private void SendSourceQuest(QuestRequest request)
    {
        if(_sourceQuestRequests.Values.Any(p=>p.QuestId==request.QuestId))return;
        // Bind only the task page that sent this request. A dialogue's talk
        // receipt must not own a task page opened from the subsequent menu.
        _sourceQuestRequests[request.RequestId]=(request.QuestId,_section=="source-task"&&_sourceQuestId==request.QuestId?_sourceTaskViewIdentity:null);
        if(_sourcePanel!=null)foreach(var (_,button)in _sourcePanel.Buttons())if(button.Name.ToString().StartsWith("TaskAccept_",StringComparison.Ordinal)||button.Name.ToString().StartsWith("TaskClaim_",StringComparison.Ordinal))button.Disabled=true;
        Request?.Invoke(Op.Quest,request);
    }
    private bool HandleSourceQuestResult(ActionResult result)
    {
        if(result.RequestOpcode!=Op.Quest||!_sourceQuestRequests.Remove(result.RequestId,out var pending))return false;
        string quest=pending.QuestId;
        bool sameTaskView=pending.TaskView is not null&&ReferenceEquals(pending.TaskView,_sourceTaskViewIdentity)&&_section=="source-task"&&_sourceQuestId==quest;
        if(result.Success){if(sameTaskView)CloseModal();SetStatus("任务状态已由服务器确认");}
        else{SetStatus(SourceQuestBlock(result.Error),true);if(sameTaskView&&_self?.Quests.FirstOrDefault(q=>q.Id==quest)is {} current)OpenSourceTask(current,current.Accepted?current.VerifierNpcId:current.PublisherNpcId);}
        return true;
    }
    private void OpenSourceQuests()=>BuildSourceQuests(false,false);
    private void BuildSourceQuests(bool preserveScroll,bool selectionChanged)
    {
        float leftOffset=preserveScroll&&_sourcePanel!=null?SourcePrefabView.Descendants(_sourcePanel).OfType<SourceScrollRegion>().FirstOrDefault(c=>c.Name=="QuestListScroll")?.Offset??0:0;
        float rightOffset=preserveScroll&&!selectionChanged&&_sourcePanel!=null?SourcePrefabView.Descendants(_sourcePanel).OfType<SourceScrollRegion>().FirstOrDefault(c=>c.Name=="QuestDetailScroll")?.Offset??0:0;
        string selectedId=_sourceQuestId;var p=OpenRetainedPanel("LegacyQuestListForm","source-quests");_sourceQuestId=selectedId;if(_self==null)return;
        p.SetVisible("$recommendQuest",false);p.SetVisible("$questInfo",true);p.SetVisible("$giveUpBtn",true);
        if(p.Component<Button>("$giveUpBtn")is {} giveup){giveup.Disabled=true;giveup.TooltipText="原放弃任务协议尚未接通";}
        var grid=p.Object("$Grid?");var template=grid==null?null:p.GridTemplate(grid);if(grid==null||template==null)return;template.Visible=false;
        var quests=PlayerQuests().ToList();if(!quests.Any(q=>q.Id==_sourceQuestId))_sourceQuestId=quests.FirstOrDefault()?.Id??"";
        if(p.Object("$questListTable?")is {} table&&p.GridTemplate(table)is {} group){TextIn(group,"$name","任务");VisibleIn(group,"$showBtn",false);VisibleIn(group,"$hideBtn",true);}
        var cell=p.GridCell(grid);int i=0;
        foreach(var quest in quests){var q=quest;var slot=p.CloneSubtree(template,grid);slot.Position=template.Position+new Vector2(0,i++*cell.Y);TextIn(slot,"$name",q.Name);VisibleIn(slot,"$SelectOnObj",q.Id==_sourceQuestId);if(FirstButton(slot)is {} button){button.Name="QuestRow_"+q.Id;button.Pressed+=()=>{_sourceQuestId=q.Id;BuildSourceQuests(true,true);};}}
        if(!UnityRuntimeEnabled)
        {var slot=p.CloneSubtree(template,grid);slot.Position=template.Position+new Vector2(0,i*cell.Y);TextIn(slot,"$name",_snapshot?.Dungeon?.Name??"独立试炼");VisibleIn(slot,"$SelectOnObj",false);if(FirstButton(slot)is {} button){button.Name="DungeonTask";button.Pressed+=OpenSourceDungeonTask;}}
        var selected=quests.FirstOrDefault(q=>q.Id==_sourceQuestId);if(selected!=null)
        {p.SetText("$questName",selected.Name);p.SetText("$questStatus",SourceQuestGoal(selected));p.SetText("$questDesc",string.IsNullOrEmpty(selected.Description)?"原任务描述为空":selected.Description);p.SetText("$chequeReward",UnityRuntimeEnabled?$"经验 {selected.RewardExperience}":$"经验 {selected.RewardExperience} · 银两 {selected.RewardGold}");p.SetVisible("$questRewardGrid?",false);}
        if(p.Object("$rewardTable")is {} rewards)p.ReflowSourceTable(rewards);if(p.Object("$questInfo")is {} info)p.ReflowSourceTable(info);
        if(p.Object("Scroll View")is {} left)p.MakePanelScroll(left,"QuestListScroll",true)?.SetOffset(leftOffset);if(p.Object("$rightScrollView")is {} right)p.MakePanelScroll(right,"QuestDetailScroll",true)?.SetOffset(rightOffset);
    }
    private void OpenSourceDungeonTask()
    {
        var p=OpenRetainedPanel("LegacyTaskForm","source-dungeon");var d=_snapshot?.Dungeon;p.SetText("$taskName",d?.Name??"独立试炼");p.SetText("$taskTarget",d==null?"从营地进入独立试炼":$"第 {d.Wave}/{d.TotalWaves} 波");p.SetText("$taskDes","演示服务器的独立试炼，非原 Unity 副本还原");p.SetText("$taskexp",d==null?"进入后由服务器给出奖励":$"经验 {d.RewardExperience} · 银两 {d.RewardGold}");p.SetVisible("$awardGrid?",false);p.SetVisible("$taskInBtn",d==null);p.SetVisible("$FinishBtn",d!=null);
        SourceCaption(p,"$taskInBtn","进入试炼");SourceCaption(p,"$FinishBtn","领取奖励");SourceCaption(p,"$backBtn",d==null?"退出":"离开试炼");
        var enter=p.Bind("$taskInBtn",()=>SendEconomy(Op.DungeonEnter,new DungeonEnterRequest{DungeonId="bandit_trial",RequestId=RequestToken()}),"DungeonEnter");if(enter!=null)enter.Disabled=_self?.Dead==true||_pendingEconomy.Count>0;
        var claim=p.Bind("$FinishBtn",()=>SendEconomy(Op.DungeonClaim,new EmptyRequest{RequestId=RequestToken()}),"DungeonClaim");if(claim!=null)claim.Disabled=d==null||!d.Completed||d.RewardClaimed||_pendingEconomy.Count>0;
        if(d!=null)p.Bind("$backBtn",()=>SendEconomy(Op.DungeonLeave,new EmptyRequest{RequestId=RequestToken()}),"DungeonLeave");
        if(p.Object("Scroll View")is {} scroll)p.MakePanelScroll(scroll,"TaskTextScroll");
    }
}
