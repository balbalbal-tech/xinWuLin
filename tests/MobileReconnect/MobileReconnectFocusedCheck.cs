using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using System.Reflection;

// Focused real BusinessMain retirement/UI check. No socket or fake server;
// the separate Host TCP driver verifies actual authentication and new selection.
public partial class MobileReconnectFocusedCheck : Node
{
    public override async void _Ready()
    {
        int checks=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;}
        // Asset-independent harness: skip login/font loading, then supply actual
        // Control roots. This verifies lifecycle and modal behavior, not visual assets.
        var ui=new GameUi{BusinessUiEnabled=true,AdventureUiEnabled=true,MobileBootstrapUiEnabled=true,WantedEnvelopeProbeOnly=true};AddChild(ui);
        var page=new Control();var modal=new Control{Visible=false};var status=new Label();
        ui.AddChild(page);ui.AddChild(modal);page.AddChild(status);
        foreach(var item in new (string Name,object Value)[]{("_page",page),("_modal",modal),("_status",status)})
            typeof(GameUi).GetField(item.Name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(ui,item.Value);
        var main=new BusinessMain();
        const BindingFlags fields=BindingFlags.NonPublic|BindingFlags.Instance;
        object? Field(string name)=>typeof(BusinessMain).GetField(name,fields)!.GetValue(main);
        void Set(string name,object value)=>typeof(BusinessMain).GetField(name,fields)!.SetValue(main,value);
        void Call(string name,params object[] args)=>typeof(BusinessMain).GetMethod(name,fields)!.Invoke(main,args);
        try
        {
            Set("_ui",ui);
            var state=(NewMobileReconnectState)Field("_mobileReconnect")!;
            string token=new('x',32);state.RememberLogin("fixture-owner",token);state.RememberCharacter(17);
            Check(state.Begin(0,"peer_closed"),"pending recovery");
            ui.ShowMobileReconnect(false);Check(ui.ModalOpen,"waiting modal");
            Call("MobileLogout");Check(!state.Active&&!state.CanRetry&&!state.Begin(0,"peer_closed"),"logout clears all ticket capability");
            Check(Field("_mobile") is null&&!(bool)Field("_authenticated")!,"logout no new owner");
            state.RememberLogin("fixture-owner",token);state.RememberCharacter(17);state.Begin(0,"peer_closed");state.StartDue(500);
            var retired=new MobileBootstrapClient();Set("_mobile",retired);
            long generation=(long)Field("_connectionGeneration")!;
            Call("FailMobileReconnect");Check(state.CanRetry&&!state.Active,"bounded failure only manual retry");
            Check((long)Field("_connectionGeneration")!>generation&&Field("_mobile") is null,"retirement advances business epoch");
            Check(retired.Phase==MobileBootstrapPhase.Disconnected,"retired facade disconnected");
            Check(ui.ModalOpen&&Find(ui,"MobileReconnectRetry") is Button&&Find(ui,"MobileReconnectCancel") is Button,"retry and login controls");
            Call("RetryMobileReconnect");Check(state.Current==NewMobileReconnectState.Stage.Waiting,"manual retry only queues");
            Call("MobileRetireConnection",false);Check(!state.Active&&!state.CanRetry&&!state.Begin(0,"peer_closed"),"explicit retirement cancels delayed work");
            Call("ProcessMobileReconnect");Check(Field("_mobile") is null,"cancelled delayed attempt cannot open socket");
            // Local transport-only race: cancellation before the original async
            // connect continuation runs must not authenticate a replacement owner.
            using(var listener=new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback,0))
            {
                listener.Start();Set("_port",((System.Net.IPEndPoint)listener.LocalEndpoint).Port);
                state.RememberLogin("fixture-owner",token);state.RememberCharacter(17);
                state.Begin(System.Environment.TickCount64-500,"peer_closed");state.StartDue(System.Environment.TickCount64);
                Call("StartMobileReconnect");var oldCandidate=(MobileBootstrapClient)Field("_mobile")!;
                Call("MobileLogout");long cancelled=(long)Field("_connectionGeneration")!;
                await System.Threading.Tasks.Task.Delay(100);
                Check(Field("_mobile") is null&&(long)Field("_connectionGeneration")! == cancelled,"late connect cannot replace cancelled owner");
                Check(!state.Active&&!state.CanRetry&&!state.Begin(0,"peer_closed"),"late connect cannot restore cleared ticket");
                Check(!oldCandidate.Connection.Connected,"cancelled candidate transport closed");
                listener.Stop();
            }
            ui.CloseMobileReconnect();Check(!ui.ModalOpen,"modal close");
            GD.Print($"MOBILE_RECONNECT_FOCUSED_PASS checks={checks}; no Business TCP end-to-end claim");
            GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("MOBILE_RECONNECT_FOCUSED_FAILED "+e.GetBaseException().Message);GetTree().Quit(1);}
        finally{main.Free();}
    }
    private static Node? Find(Node node,string name)
    {if(node.Name==name)return node;foreach(Node child in node.GetChildren()){var found=Find(child,name);if(found is not null)return found;}return null;}
}
