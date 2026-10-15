using System.Text;
using Jianxia2.BusinessScripts;

internal static class ConstructionPlayerCases
{
    // Adapter-level Lua checks; these are not substitute game modules. The
    // original TaskManager construction uses the same installed entry points.
    internal static int Run(New_FreshTaskGlobalValues globals)
    {
        int checks=0;
        void Reject<T>(Action call) where T:Exception
        {try{call();}catch(T){checks++;return;}throw new Exception("construction_player_expected_rejection");}
        byte[] source=Encoding.ASCII.GetBytes("""
            assert(select('#',GetTask())==1 and GetTask()==nil)
            assert(GetTask({})==nil)
            assert(select('#',SetTask())==0)
            assert(select('#',SetTask(1))==0)
            assert(select('#',SetTask(1,2))==0)
            assert(select('#',SetTask(1,2,3))==0)
            PlayerIndex=1
            assert(GetTask({},0)==nil)
            assert(select('#',SetTask(1,2,3,0))==0)
            assert(not pcall(GetTask,1))
            assert(not pcall(SetTask,1,2))
            assert(not pcall(GetTask,1,1))
            assert(not pcall(SetTask,1,2,3,1))
            PlayerIndex=1800
            assert(GetTask(1)==nil and select('#',SetTask(1,2))==0)
            PlayerIndex=0.9
            assert(GetTask(1)==nil)
            PlayerIndex=nil
            assert(GetTask(1,-1)==nil and select('#',SetTask(1,2,3,-1))==0)
            """);
        using var context=new New_InitializationWithoutPlayerContext();
        using var first=new New_FixedLuaModuleLoader(_=>source,globals);
        first.EnableInitializationWithoutPlayer(context);
        Reject<InvalidOperationException>(()=>first.EnableInitializationWithoutPlayer(context));
        first.Load(@"\construction-player-cases.lua");checks++;
        Reject<InvalidOperationException>(()=>first.EnableInitializationWithoutPlayer(context));
        first.Dispose();
        using var second=new New_FixedLuaModuleLoader(_=>source,globals);
        second.EnableInitializationWithoutPlayer(context);
        second.Load(@"\construction-player-cases.lua");checks++;
        using var third=new New_FixedLuaModuleLoader(_=>source,globals);
        third.EnableInitializationWithoutPlayer(context);context.Dispose();
        Reject<InvalidOperationException>(()=>third.Load(@"\closed-player-context.lua"));
        using var fourth=new New_FixedLuaModuleLoader(_=>source,globals);
        Reject<InvalidOperationException>(()=>fourth.Load(@"\unbound-player-context.lua"));
        return checks;
    }
}
