using Jianxia2.MobileWorldProtocol;
internal static class ServerRejectionExcerpt
{
 internal static bool TryEncode(bool rootCommitted,MobileSpellCastRequest? decodedRequest,out Packet? reply)
 {
  reply=null;
  if(!rootCommitted&&decodedRequest is {SpellSerial:>0} rejected&&
                    rejected.SpellId is not (11001 or 11072 or 11073 or 11075)) {reply=MobileWorldCodec.EncodeSpellCastResponse(new(rejected.SpellSerial,0,1));return true;}
  return false;
 }
}
