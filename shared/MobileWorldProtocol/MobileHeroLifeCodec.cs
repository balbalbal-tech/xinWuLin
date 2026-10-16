namespace Jianxia2.MobileWorldProtocol;
public static partial class MobileWorldCodec
{
    public static Packet EncodeDefaultReviveRequest(ProtocolLimits? limits=null)=>Encode(159,w=>w.I8(2),limits);
    public static void DecodeDefaultReviveRequest(Packet packet,ProtocolLimits? limits=null)=>Decode(packet,159,r=>{if(r.I8()!=2)throw new ProtocolException("revive_type_outside_default_domain");return true;},limits);
}
