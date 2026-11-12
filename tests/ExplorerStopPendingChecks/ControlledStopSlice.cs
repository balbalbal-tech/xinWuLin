using Godot;
// Exact two production method slices below. This is NOT Main or its request/ACK path.
public sealed class ControlledStopSlice
{
    private Button? explorerStopButton;
    private (int Generation,long RequestId,long Epoch,long Revision)? explorerStopPending;
    private double explorerStopSeconds;
    private bool ExplorerStopProfile;
    private bool ExplorerStopAllowed;
    public int FailCalls { get; private set; }
    public string? FailReason { get; private set; }
    private void Fail(string reason){FailCalls++;FailReason=reason;}
    public ControlledStopSlice(Button? button){explorerStopButton=button;}
    public void Supply(bool profile,bool allowed,bool pending,double seconds=0)
    {ExplorerStopProfile=profile;ExplorerStopAllowed=allowed;explorerStopPending=pending?(1,1L,1L,1L):null;explorerStopSeconds=seconds;}
    public bool Pending=>explorerStopPending is not null;
    public double Seconds=>explorerStopSeconds;
    public void Refresh(double delta)=>RefreshExplorerStop(delta);
    public void Retire()=>RetireExplorerStop();
    private void RefreshExplorerStop(double delta)
    {
        if(explorerStopButton is not null&&GodotObject.IsInstanceValid(explorerStopButton))
        {
            explorerStopButton.Visible=ExplorerStopProfile;
            explorerStopButton.Disabled=!ExplorerStopAllowed;
            // NEW local request feedback, not a confirmed stop or an extra action.
            explorerStopButton.Text=explorerStopPending is not null?"等待停止确认…":"停止步行";
        }
        if(explorerStopPending is not null&&(explorerStopSeconds+=delta)>10)
        {RetireExplorerStop();Fail("停止步行未获确认；请重新连接核对服务器位置，不自动重试");}
    }
    private void RetireExplorerStop()
    {
        explorerStopPending=null;explorerStopSeconds=0;
        // Retirement may precede the next refresh or follow control disposal.
        if(explorerStopButton is not null&&GodotObject.IsInstanceValid(explorerStopButton))
            explorerStopButton.Text="停止步行";
    }
}
