using Jianxia2.MobileWorldProtocol;
internal static class ServerRejectionExcerpt
{
 internal static bool TryEncode(bool rootCommitted,MobileSpellCastRequest? decodedRequest,out Packet? reply)
 {
  reply=null;
  if(!rootCommitted&&decodedRequest is {SpellSerial:>0} rejected&&
                    rejected.SpellId!=11001) {reply=MobileWorldCodec.EncodeSpellCastResponse(new(rejected.SpellSerial,0,1));return true;}
  return false;
 }
}
