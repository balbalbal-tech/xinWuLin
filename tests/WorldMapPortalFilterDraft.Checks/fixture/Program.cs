using Jianxia2.Client.UI;
public static class Program
{
    public static void Main()
    {
        var rows=new List<object>();
        void Case(string id,Action<ConfiguredWorldMapView> action){var view=new ConfiguredWorldMapView();action(view);rows.Add(view.Snapshot(id));}
        foreach(var kind in new[]{"zoom","fit","sort","refresh"})
            Case(kind+"-keep",v=>{v.Write("少林");v.Perform(kind);});
        Case("latest-write",v=>{var callback=v.CaptureAction("zoom");v.Write("少林");v.Write("野外");callback();});
        Case("same-word-new-write",v=>{v.Write("少林");v.Write("少林");v.Perform("zoom");});
        Case("explicit-empty",v=>{v.Write("少林");v.Write("");v.Perform("zoom");});
        Case("clear-button",v=>{v.Write("少林");v.ClickClear();v.Perform("refresh");});
        Case("spaces-preserved",v=>{v.Write("  少林  ");v.Perform("sort");});
        Case("numeric",v=>{v.Write("3");v.Perform("fit");});
        Case("stale-action",v=>{var old=v.CaptureAction("zoom");v.Write("少林");v.Perform("zoom");v.Write("野外");old();});
        Case("stale-text-signal",v=>{var old=v.Input;v.Write("少林");v.Perform("zoom");v.Write("野外");old.Text="少林";});
        foreach(var kind in new[]{"close","reopen","map","catalog","epoch"})
            Case(kind+"-retire",v=>{v.Write("少林");v.Lifetime(kind);});
        foreach(var kind in new[]{"hidden","retired","detached"})
            Case(kind+"-control",v=>{v.Write("少林");v.InvalidateControl(kind);v.Perform("zoom");});
        foreach(var kind in new[]{"generation","catalog","detail"})
            Case(kind+"-gate",v=>{v.Write("少林");v.OwnerGate(kind);});
        foreach(var kind in new[]{"closed","reopen","map","catalog","epoch","generation","invalid-advance"})
            Case("captured-"+kind,v=>{v.Write("少林");v.ReplayCaptured(kind);});
        if(rows.Count!=30)throw new Exception("matrix count");
        Console.WriteLine(JsonSerializer.Serialize(new{Schema="portal-filter-draft-controlled-v1",Cases=rows.Count,Rows=rows,Godot_Main_Transport=false}));
    }
}
