using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private bool HandleBusinessColdReload(Packet packet)
    {
        // Handle before per-domain failures can retry reads or retain stale Saved state.
        // The existing decoder validates the actual version and ActionResult shape,
        // including duplicate fields. It imposes no Wanted opcode whitelist.
        if(packet.Opcode!=Op.Result||!TryDecodeWantedLifecycleAction(packet,out var result)||
            result.Version!=1||result.Success||result.Error!="business_cold_reload_required")return false;
        // This error is a sticky Host-lifetime fault, not a result granting request
        // authority. The current Drain transport/receive lease owns this packet;
        // closing a menu or changing authentication cannot recover that Host.
        // A schema-valid empty request ID is also a legal server fatal response.
        var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration;
        // Retire only this captured transport. Do not remove generic pending first,
        // invoke domain failure handlers, resume travel, or manufacture a retry/result.
        RetireUnknownLegacyMove(transport,connection,authentication,message:
            "服务器保存状态需要冷重载核实，已退出当前连接。冷重载后请手动重新登录并先核对状态；未自动重试操作。");
        return true;
    }
}
