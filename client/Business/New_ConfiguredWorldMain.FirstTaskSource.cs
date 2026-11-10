using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewFirstTaskSourceHudView? firstTaskSourceView;
 private NewFirstTaskSourceDisplay? firstTaskSourceDisplay;
 private NewTalkFamilyBindingInput? firstTaskSourceBinding;
 private readonly Dictionary<int,NewFirstTaskSource?> firstTaskSources=[];
 private Action<NewFirstTaskSourceDisplay>? firstTaskMapAction;
 private void CreateFirstTaskSource(CanvasLayer canvas)
 {firstTaskSourceView=new();canvas.AddChild(firstTaskSourceView);firstTaskMapAction=OpenFirstTaskSourceMap;}
 private NewFirstTaskSourceOwner? CurrentFirstTaskSourceOwner()
 {
  if(!SourceHudVisible||!PlayerHealthAllowsAction||!defaultGenericNegotiated||defaultGenericBinding is not{} binding||
   CurrentLobbyCharacter is not{} character||DefaultGenericContext is not{CanInteract:true} context||
   character.CharacterId!=context.CharacterId||character.Career is not(1 or 2 or 3)||character.Career==1&&options?.QuestPolicy is null)return null;
  return new(context.Transport,generation,context.TransportGeneration,context.ConnectionGeneration,character.CharacterId,character.Career,binding,context.Position.MapEpoch);
 }
 private void RefreshFirstTaskSource()
 {
  if(firstTaskSourceView is null||firstTaskMapAction is null)return;
  var owner=CurrentFirstTaskSourceOwner();
  if(owner is null){firstTaskSourceDisplay=null;firstTaskSourceView.Present(null,firstTaskMapAction);return;}
  if(!ReferenceEquals(firstTaskSourceBinding,defaultGenericBinding)){firstTaskSourceBinding=defaultGenericBinding;firstTaskSources.Clear();}
  if(!firstTaskSources.TryGetValue(owner.Career,out var source))
  {
   try{source=NewFirstTaskSource.Read(firstTaskSourceBinding,owner.Career);}
   catch(Exception error)when(error is System.Text.Json.JsonException or InvalidDataException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException){source=null;}
   firstTaskSources[owner.Career]=source;
  }
  if(source is null)firstTaskSourceDisplay=null;
  else if(firstTaskSourceDisplay is not{} old||!old.Owner.Same(owner)||!ReferenceEquals(old.Source,source))firstTaskSourceDisplay=new(owner,source);
  firstTaskSourceView.Present(firstTaskSourceDisplay,firstTaskMapAction);
 }
 private void OpenFirstTaskSourceMap(NewFirstTaskSourceDisplay shown)
 {
  if(!ReferenceEquals(firstTaskSourceDisplay,shown)||!shown.Owner.Same(CurrentFirstTaskSourceOwner())||!ReferenceEquals(firstTaskSourceBinding,defaultGenericBinding))return;
  OpenSourceHudWorldMap();
 }
}
