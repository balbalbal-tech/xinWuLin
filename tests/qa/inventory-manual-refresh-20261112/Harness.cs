using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
// All visual surfaces and sender are explicit doubles. No Godot class is impersonated.
internal sealed class Surface
{
 internal string Text="";internal bool Disabled;internal readonly Dictionary<string,object> Meta=[];
 internal void SetMeta(string k,object v)=>Meta[k]=v;internal bool HasMeta(string k)=>Meta.ContainsKey(k);internal void RemoveMeta(string k)=>Meta.Remove(k);internal void Hide(){}internal void Show(){}
}
internal sealed class Panel
{
 internal bool IsOpen;internal int Rejections;
 internal void Close()=>IsOpen=false;internal void Rejected()=>Rejections++;
 internal void ResetAuthenticatedSession(long c,bool trainingEquipment=false,bool default1267=false)=>Close();
 internal void Show(NewManualLevelSnapshot s,Action<NewManualLevelIntent> confirm,NewManualLevelUiReceipt? receipt)=>IsOpen=true;
}
internal partial class NewConfiguredManualLevelClient
{
 readonly NewConfiguredManualLevelClientState state=new();readonly Panel view=new();readonly Surface entry=new(),hud=new(),domain=new();
 bool trainingEquipment,genericTalk1204,talkFamily,authenticated,refresh,suppress,focused=true;NewDefault1267Agreement? default1267;NewManualClientContext? shown;
 Func<NewManualClientContext?> context;Func<bool> issueAllowed;Func<NewManualLevelRequest,Task> send;Action<string> status=_=>{},fatal;
 internal NewManualClientContext? Current=new(1,11,25,21,31);internal bool CanIssue=true;internal readonly List<NewManualLevelRequest> Sent=[];internal int Failures;
 internal NewConfiguredManualLevelClient(){context=()=>Current;issueAllowed=()=>CanIssue;send=q=>{Sent.Add(q);return Task.CompletedTask;};fatal=_=>Failures++;AuthenticateTrainingEquipment(Current!);}
 internal void Tick()=>TryRead();internal void Focus(bool value)=>focused=value;internal void PanelOpen(bool value)=>view.IsOpen=value;
 internal bool RefreshPending=>refresh;internal bool ReadPending=>state.ReadPending;internal bool Foreground=>state.ForegroundPending;
 internal NewManualLevelState? Last=>state.Last;internal IReadOnlyDictionary<string,object> Metadata=>hud.Meta;
 internal void BeginForeground(){var q=state.Open(Current!);if(q is null)throw new InvalidDataException("foreground setup");Send(q);}
 internal void Rejoin(){Invalidate();Current=new(2,12,25,22,32);AuthenticateTrainingEquipment(Current);}
}
