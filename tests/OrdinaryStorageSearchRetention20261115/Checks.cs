using System;using Jianxia2.Shared;
internal sealed class InputDouble {public string Text="";public bool IsQueuedForDeletion()=>false;}
internal static class GodotObject {internal static bool IsInstanceValid(object x)=>true;}
internal sealed partial class LifecycleProbe {
private (uint Character,int Generation)? _storageSearchOwner;
private int _storageSearchIndex,_storageRenderedPage,_storageBagPage;private long _storageRenderEpoch;private bool _storageSearchResetting;
private InputDouble? _storageSearchInput=new();private OrdinaryStorageState? _storageUiState;
internal bool Selected;private void ClearStorageSelection()=>Selected=false;
internal string Text=>_storageSearchInput!.Text;internal int Index=>_storageSearchIndex;
internal void SetQuery(string q){_storageSearchInput!.Text=q;_storageSearchIndex=3;Selected=true;}
internal void Close()=>ResetStorageSearch();
}
internal static class Checks {
static void Require(bool x,string why){if(!x)throw new Exception(why);}
static OrdinaryStorageState State(uint id,int gen=1)=>new(id,gen,1,1,"new-ordinary-storage279-24-singleton-v1",new string('a',32),24,true,[],[]){BagItems=[]};
static void Main(){var x=new LifecycleProbe();var a=State(1);x.Refresh(a,false,true);x.SetQuery("绷带");x.Refresh(a with{PlayerRevision=2},false,true);Require(x.Text=="绷带"&&x.Index==0&&!x.Selected,"same owner new reply preserves word, retires cursor and selection");
x.SetQuery("#11");x.Refresh(a,true,true);Require(x.Text=="#11"&&x.Index==0&&!x.Selected,"busy retains word not selection");
x.SetQuery("窝头");x.Refresh(a,false,false);Require(x.Text=="窝头"&&x.Index==0&&!x.Selected,"stale retains word not selection");
x.Refresh(null,false,false);Require(x.Text=="窝头","unknown reply no new owner");
x.Refresh(State(2),false,true);Require(x.Text=="","different owner clear");
x.SetQuery("绷带");x.Refresh(State(2,2),false,true);Require(x.Text=="","generation clear");
x.SetQuery("绷带");x.Close();Require(x.Text==""&&x.Index==0,"close clear");Console.WriteLine("PASS exact lifecycle cuts with explicit input/engine doubles; no native UI");}}
