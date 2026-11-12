using System;
using Jianxia2.MobileWorldProtocol;
internal sealed partial class ServerOutcomeFixture
{
 private bool RouteActualErrorExcerpt(Peer peer,bool rootCommitted,MobileSpellCastRequest? decodedRequest,Scope? requestScope,long requestSelection,Exception error)
 {
            if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired)EnterMobileGlobalRecovery();
            else if(!peer.IsClosing)
            {
                // Original188 correlates failure by SN. Error1 is this bounded
                // adapter's NEW generic failure code; the original reason stays
                // in the announcement. Never recover SN from an unreadable187.
                // Basic and missile roots retain their existing reply paths.
                if(MobileCombatPracticeEnabled&&peer.CombatPracticeAccepted&&!rootCommitted&&decodedRequest is {SpellSerial:>0} rejected&&
                    rejected.SpellId is not (11001 or 11072 or 11073 or 11075)&&
                    requestScope is {Ready:true}&&ReferenceEquals(requestScope,peer.MobileWorld)&&
                    requestSelection==peer.WholeSelectionEpoch&&MobileAuthority(peer)&&!MobilePlayerIsDead(peer))
                    SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(rejected.SpellSerial,0,1)));
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("练习施招未执行："+error.Message));PracticeChanged(peer);
            }
         return true;
 }
}
