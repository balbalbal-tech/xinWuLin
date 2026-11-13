using Jianxia2.Client.UI;
using Godot;
int rows=0;
void Write(string id,ConfiguredWorldMapView v,Label label,Button previous,Button next,string beforeState,string beforeText)
{
    string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(label.Text))).ToLowerInvariant();
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{
        Case=id,TextSha256=hash,Lines=label.Text.Split('\n').Length,PreviousDisabled=previous.Disabled,NextDisabled=next.Disabled,
        StateUnchanged=v.State()==beforeState,OldTextUnchanged=label.Text==beforeText,
        QueuedValid=v.QueuedProbe?.Valid,QueuedInsideTree=v.QueuedProbe?.IsInsideTree(),QueuedFlag=v.QueuedProbe?.IsQueuedForDeletion()}));
    rows++;
}
var normal=new ConfiguredWorldMapView();
void Step(string id,Button? button)
{var label=normal.Label;var previous=normal.Previous;var next=normal.Next;string state=normal.State(),text=label.Text;button?.Press();Write(id,normal,label,previous,next,state,text);}
Step("initial",null);Step("next",normal.Next);Step("last",normal.Next);Step("disabled-next",normal.Next);
Step("previous",normal.Previous);Step("first",normal.Previous);Step("disabled-previous",normal.Previous);
foreach(string kind in new[]{"close","reopen","map","catalog","epoch","generation","content-replaced","content-detached","content-retired",
    "panel-hidden","panel-detached","panel-retired","label-retired","label-hidden","controls-retired","previous-retired","next-retired",
    "next-detached","next-hidden","scope-disabled","content-queued","panel-queued","label-queued","controls-queued","previous-queued","next-queued"})
{
    var view=new ConfiguredWorldMapView();var label=view.Label;var previous=view.Previous;var next=view.Next;
    string text=label.Text;view.Change(kind);string state=view.State();next.Press();
    Write(kind,view,label,previous,next,state,text);
}
if(rows!=33)throw new Exception("controlled rows");
