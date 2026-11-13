using Jianxia2.Client.UI;
public static class Program
{
    public static void Main()
    {
        int flows=0,snapshots=0;
        void Snap(ConfiguredWorldMapView view,string id,string step)
        { snapshots++;Console.WriteLine(JsonSerializer.Serialize(new{Case=id,Step=step,State=view.Snapshot(id+"/"+step)})); }
        foreach(string query in new[]{"#25","map:25"})
        {
            string prefix=query.StartsWith('#')?"hash":"map";
            {
                flows++;string id=prefix+"-rebuild-chain";var v=new ConfiguredWorldMapView();
                v.Write(query);Snap(v,id,"input");
                foreach(string action in new[]{"zoom","fit","sort","refresh"}){v.Perform(action);Snap(v,id,action);}
                v.ClickClear();Snap(v,id,"clear");v.Perform("refresh");Snap(v,id,"clear-refresh");
            }
            {
                flows++;string id=prefix+"-newer-write";var v=new ConfiguredWorldMapView();
                v.Write(query);Snap(v,id,"input");var oldAction=v.CaptureAction("zoom");var oldInput=v.Input;
                v.Perform("zoom");v.Write(query.Replace("25","125"));Snap(v,id,"newer");
                oldAction();Snap(v,id,"stale-action");oldInput.Text=query;Snap(v,id,"stale-text");
            }
            {
                flows++;string id=prefix+"-explicit-empty";var v=new ConfiguredWorldMapView();
                v.Write(query);Snap(v,id,"input");v.Write(query);v.Perform("fit");Snap(v,id,"same-word");
                v.Write("");v.Perform("sort");Snap(v,id,"empty");
            }
        }
        foreach(string kind in new[]{"close","reopen","map","catalog","epoch"})
        {
            flows++;string id="lifetime-"+kind;var v=new ConfiguredWorldMapView();
            v.Write(kind is "close" or "map" or "epoch"?"#25":"map:25");Snap(v,id,"input");
            v.Lifetime(kind);Snap(v,id,"retired");
        }
        foreach(string kind in new[]{"generation","catalog","detail"})
        {
            flows++;string id="owner-"+kind;var v=new ConfiguredWorldMapView();
            v.Write(kind=="catalog"?"map:25":"#25");Snap(v,id,"input");v.OwnerGate(kind);Snap(v,id,"retired");
        }
        foreach(string kind in new[]{"hidden","retired","detached"})
        {
            flows++;string id="control-"+kind;var v=new ConfiguredWorldMapView();
            v.Write(kind=="retired"?"map:25":"#25");Snap(v,id,"input");
            v.InvalidateControl(kind);v.Perform("zoom");Snap(v,id,"retired");
        }
        if(flows!=17||snapshots!=50)throw new Exception("controlled matrix count");
    }
}
