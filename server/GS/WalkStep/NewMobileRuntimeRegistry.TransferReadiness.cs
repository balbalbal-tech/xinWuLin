namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    // Actual authority observation under the registry gate; no caller evidence or
    // readiness flag is accepted. A frozen registration can still be diagnosed.
    public NewMobileTransferReadiness CaptureTransferReadiness(NewMobileRuntimeHandle handle)
    {lock(gate){return Resolve(handle,false).Authority.CaptureTransferReadiness();}}
}
