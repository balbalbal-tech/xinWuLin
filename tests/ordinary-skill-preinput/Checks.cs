using System;
using Jianxia2.Client.Business;
static class Checks
{
    static void Main()
    {
        if(OrdinarySkillPreinputWindow.Expired(100,100)||OrdinarySkillPreinputWindow.Expired(3099,100)||
           !OrdinarySkillPreinputWindow.Expired(3100,100)||!OrdinarySkillPreinputWindow.Expired(99,100)||
           OrdinarySkillPreinputWindow.Expired(ulong.MaxValue,ulong.MaxValue-2999)||
           !OrdinarySkillPreinputWindow.Expired(ulong.MaxValue,ulong.MaxValue-3000))
            throw new Exception("preinput_window");
        Console.WriteLine("PASS: local TTL boundary only; no owner, UI, network or gameplay execution");
    }
}
