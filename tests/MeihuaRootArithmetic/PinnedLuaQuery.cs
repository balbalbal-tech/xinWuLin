using System.Text;
using Jianxia2.BusinessScripts;

// Test-only modern source-built Lua5.5 data query, never old GS execution.
internal sealed class PinnedLuaQuery : IDisposable
{
    private readonly LuaVm vm;
    private int category, index, reads;
    private byte[]? reply;
    private bool running;
    internal PinnedLuaQuery(byte[] functions, byte[] script)
    {
        vm = new LuaVm(Transport, 2 * 1024 * 1024, 100000);
        const string prefix = "function getn(t) return #t end\nfunction floor(x) return (x // 1) | 0 end\n" +
            "function Include(p) if p ~= '\\\\script\\\\skill\\\\skillfunctions.lua' then MissingPinnedInclude() end\n";
        const string suffix = "\nlocal categories={'SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB'}\n" +
            "function OnDeath() local c=GetTask(1); local i=GetTask(2); local l=GetTask(3); local r=GetSkillLevelData(categories[c+1],i,l); if r == -1 then Msg2Player('\\0') else Msg2Player(r) end end\n";
        using var bytes = new MemoryStream(); bytes.Write(Encoding.ASCII.GetBytes(prefix)); bytes.Write(functions);
        bytes.Write(Encoding.ASCII.GetBytes("\nend\n")); bytes.Write(script); bytes.Write(Encoding.ASCII.GetBytes(suffix));
        var result = vm.Load(bytes.ToArray());
        if (!result.Success) { vm.Dispose(); throw new InvalidDataException("meihua_Lua_load:" + result.Error); }
    }
    internal string? Query(int category, int index)
    {
        if (running || category is < 0 or > 5 || index is < 1 or > 4) throw new InvalidOperationException("meihua_query_domain");
        this.category = category; this.index = index; reads = 0; reply = null; running = true;
        try
        {
            var result = vm.Run(1);
            if (!result.Success || reads != 3 || reply is null) throw new InvalidDataException("meihua_Lua_query:" + result.Error);
            return reply.SequenceEqual(new byte[] { 0 }) ? null : Encoding.ASCII.GetString(reply);
        }
        finally { running = false; }
    }
    private HostReply Transport(HostCall call)
    {
        if (!running || call.Player != 1) throw new NotSupportedException("meihua_no_gameplay_context");
        if (call.Operation == 1 && reply is null && call.A == reads + 1 && call.B == 0 && call.C == 0 && call.D == 0)
        {
            reads++; return new(call.A switch { 1 => category, 2 => index, 3 => 1, _ => throw new InvalidDataException("meihua_argument_count") });
        }
        if (call.Operation == 4 && reads == 3 && reply is null && call.Message.Length is > 0 and <= 319)
        { reply = call.Message.ToArray(); return new(); }
        throw new NotSupportedException("meihua_no_gameplay_host_operation");
    }
    public void Dispose() => vm.Dispose();
}
