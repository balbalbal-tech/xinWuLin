namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    // NEW Host persisted-history admission, preserving the source +310 read semantics.
    public void BindPlayerLoginHistory(NewMobileRuntimeHandle handle,int? previous,int current)
    {
        lock(gate)
        {
            var e=Resolve(handle,false);
            if(!IsMetric||e.Published||current<=0||previous is <0)
                throw new InvalidOperationException("mobile_login_history_bind_phase");
            e.Player.BindLoginHistory(previous,current);
        }
    }
    public int ReadPlayerLastLoginTime(NewMobileRuntimeHandle handle)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            return e.Player.LastLoginTime;
        }
    }
    private sealed partial class Player
    {
        internal void BindLoginHistory(int? previous,int current)
        {
            Live();
            // Same-data wrapper replacement keeps history; it must never advance it.
            if(known![0x308])
            {
                if(unchecked((int)Read(0x308,4))!=current||known[0x310]!=previous.HasValue||
                    previous.HasValue&&unchecked((int)Read(0x310,4))!=previous.Value)
                    throw new InvalidOperationException("mobile_login_history_existing_owner_mismatch");
                return;
            }
            if(known[0x310])throw new InvalidOperationException("mobile_login_history_partial_owner");
            Put32(0x308,checked((uint)current));
            if(previous is{} value)Put32(0x310,checked((uint)value));
        }
        internal int LastLoginTime
        {
            get
            {
                Live();
                if(!known![0x310])throw new NotSupportedException("mobile_last_login_history_unknown");
                return unchecked((int)Read(0x310,4));
            }
        }
    }
}
