using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed partial class Peer
    {
        internal bool ChanyuanAccepted;
        private bool AllowsChanyuanReply(byte[] frame)
        {
            if(!ChanyuanAccepted||!TumoDemoAccepted||MobileWorld is not{Ready:true,Runtime:not null} scope||
                System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))!=MobileChanyuanLearningContract.Reply)return false;
            try
            {
                var value=WireJson.Decode<MobileChanyuanLearningReply>(frame.AsSpan(4));
                return MobileChanyuanLearningContract.ValidReply(value)&&value.CharacterId==scope.Character&&value.MapId==scope.Map.MobileMapId;
            }
            catch(Exception e)when(e is System.Text.Json.JsonException or InvalidDataException or ArgumentException){return false;}
        }
    }
}
