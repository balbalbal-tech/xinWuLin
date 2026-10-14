using Jianxia2.Shared;
internal static class HostClockAdmission
{
    private static bool MobileControlInbound(ushort op)=>op is Op.AuthRegister or Op.AuthLogin or Op.AuthResume or
        Op.Logout or Op.CharacterList or Op.CharacterSelect or Op.CharacterLeave or Op.Ping or
        AdventureOp.CreationCatalogRequest or AdventureOp.Create;
    private static bool MobileOutboundAllowed(ushort op,bool metric)=>(metric&&op is (49 or 56))||op is Op.AuthResult or Op.Result or Op.CharacterListResult or
        Op.Pong or AdventureOp.CreationCatalog or AdventureOp.CreateResult or 4 or 42 or 43 or 44 or 82 or 83;
 internal static bool Inbound(ushort op)=>MobileControlInbound(op);
 internal static bool Outbound(ushort op,bool metric)=>MobileOutboundAllowed(op,metric);
}
