namespace Jianxia2.Client.Business;

// NEW presentation only. Keep the State's existing expiry rule and cancellation.
public static class NewConfiguredNpcReadExpiryNotice
{
    public static bool TryExpire(NewConfiguredNpcReadClientState state,out string notice)
    {
        bool pending=state.Pending is not null,menu=state.Menu is not null;
        notice="";
        if(!state.Expire())return false;
        notice=ForExpired(pending,menu);return true;
    }
    public static string ForExpired(bool pending,bool menu)=>pending
        ?menu?"NEW NPC 来源资料读取超时，未确认本次内容；已关闭本页，请重新点击NPC。"
             :"NEW NPC 来源菜单读取超时，未确认来源内容；请重新点击NPC。"
        :"NEW NPC 来源菜单已过期，请重新点击NPC";
}
