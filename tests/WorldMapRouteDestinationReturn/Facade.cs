global using System;
namespace Jianxia2.Client.UI;
public enum WorldMapEntityKind {All,Npc,Monster}
public sealed class WorldMapCatalog {public bool Exists=true;public object? Find(uint id)=>Exists?this:null;}
public sealed class State {public WorldMapCatalog Catalog=new();public uint CurrentMapId=1,SelectedMapId=1;public long OwnerEpoch=7;public bool Select(uint id){SelectedMapId=id;return true;}}
public partial class ConfiguredWorldMapView:Godot.Control {
 public State _state=new();public Godot.Container? _content;public bool _detail=true,Fresh=true,Allowed=true;public object? _portalDetailOrigin,_portalNearOrigin;public string _npcQuery="";public WorldMapEntityKind _npcKind;public int _npcPage,_localZoomStep,Builds;
 private bool Current(long g)=>Fresh&&g==10;private bool ExperimentalMapAllowed(uint m)=>Allowed;
 private void RetireRouteFirstLocation(){}private void ResetNpcMarkerLayer(){}private void BuildWindow(){Builds++;}
 public void Setup(){_content=new Godot.Container();AddChild(_content);AddRouteDestinationReturn(_state.Catalog,2,1,7,10,"目标",WorldMapEntityKind.Npc,3);}
}
