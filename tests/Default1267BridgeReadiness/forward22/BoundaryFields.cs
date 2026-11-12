using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// UI/owner fields only. Authentication and clearing methods are exact extracted production spans.
public partial class NewConfiguredManualLevelClient
{
 private readonly NewConfiguredManualLevelClientState state=new();
 private NewDefault1267Agreement? default1267;
 private bool trainingEquipment,genericTalk1204,talkFamily,authenticated,refresh,suppress;
 private NewManualClientContext? shown;
 private Func<NewManualClientContext?>? context;
 private sealed class Label {public string Text="";public bool Disabled;public void Hide(){}public bool HasMeta(string k)=>false;public void RemoveMeta(string k){}}
 private sealed class View {public long LastConnection;public bool LastDefault1267;public void Close(){}public void ResetAuthenticatedSession(long c,bool trainingEquipment=false,bool default1267=false,bool normalGeneric=false){LastConnection=c;LastDefault1267=default1267;}}
 private Label domain=new(),hud=new(),entry=new();private View view=new();
 internal NewConfiguredManualLevelClient(NewManualClientContext c){context=()=>c;}
 internal void SetTestContext(NewManualClientContext c)=>context=()=>c;
 internal NewConfiguredManualLevelClientState ActualState=>state;
 internal bool WrapperAuthenticated=>authenticated;
 internal bool ViewMarked22=>view.LastDefault1267;
}
public partial class NewConfiguredWorldMain
{
 internal NewConfiguredManualLevelClient manualLevel=null!;
 internal NewManualClientContext? ManualContext;
 internal NewDefault1267Agreement? admittedDefault1267;
 internal bool trainingEquipmentNegotiated=true,defaultGenericNegotiated,SourceTalkFamilyEnabled;
 internal sealed record Options(bool KillTaskEnabled=false,bool GenericTalkEnabled=false);
 internal Options? options;
 internal sealed record Character(string CharacterId);
 internal sealed record Handoff(Character Character);
 internal Handoff? lobbyJoining;
}
