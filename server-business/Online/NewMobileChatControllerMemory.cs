using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerLeaves;
using Recovered.GS.Configuration;

namespace Jianxia2.BusinessHost;

// NEW address composition: a Host-owned, verified startup configuration and
// the exact current Player's live memory share one source leaf memory view.
// These symbol addresses are opaque identities, never native pointers.
internal sealed class NewMobileChatControllerMemory : IExternal_PlayerCallbackMemory
{
    private readonly IExternal_PlayerCallbackMemory playerMemory;
    private readonly New_FixedChatControllerConfiguration configuration;
    internal NewMobileChatControllerMemory(IExternal_PlayerCallbackMemory playerMemory,
        New_FixedChatControllerConfiguration configuration)
    {
        this.playerMemory=playerMemory??throw new ArgumentNullException(nameof(playerMemory));
        this.configuration=configuration??throw new ArgumentNullException(nameof(configuration));
    }
    public uint Read32(ulong address)
    {
        if(address==New_FixedChatControllerConfiguration.SourceObjectAddress)
            return configuration.ReadField32(0);
        if(address==New_FixedChatControllerConfiguration.SourceObjectAddress+4)
            return configuration.ReadField32(4);
        RejectReservedOverlap(address,4);
        return playerMemory.Read32(address);
    }
    public ulong Read64(ulong address)
    {
        if(address==Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot)
            return New_FixedChatControllerConfiguration.SourceObjectAddress;
        RejectReservedOverlap(address,8);
        return playerMemory.Read64(address);
    }
    public void Write32(ulong address,uint value)
    {
        RejectReservedOverlap(address,4);
        playerMemory.Write32(address,value);
    }
    private static void RejectReservedOverlap(ulong address,ulong width)
    {
        ulong end=checked(address+width);
        static bool Overlaps(ulong start,ulong end,ulong reserved)=>
            start<reserved+8&&end>reserved;
        if(Overlaps(address,end,New_FixedChatControllerConfiguration.SourceObjectAddress)||
            Overlaps(address,end,Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot))
            throw new InvalidOperationException("mobile_chat_configuration_unsupported_memory_access");
    }
}
