using System;
using Jianxia2.MobileWorldProtocol;
internal sealed partial class ServerOutcomeFixture
{
 private bool RouteActualErrorExcerpt(Peer peer,bool rootCommitted,MobileSpellCastRequest? decodedRequest,Scope? requestScope,long requestSelection,Exception error)
 {
            if(_store.WholeTransitionUnpublished||_store.WholeTransitionReplacementAttempted||_unpublishedRecoveryRequired)EnterMobileGlobalRecovery();
            else if(!peer.IsClosing)
            {
                if(rootCommitted&&decodedRequest?.SpellId is (11072 or 11073 or 11075))
                {
                    // A committed missile may have failed before its188 reached
                    // this peer. Do not send error1, refund, or infer completion
                    // from2435. Existing scope retirement closes the wait; a
                    // reconnect must read durable state, never repeat the SN.
                    peer.EnterRecoveryMode();peer.Close(MobileCloseReason.InternalException);return true;
                }
                // Original188 correlates failure by SN. Error1 is this bounded
                // adapter's NEW generic failure code; the original reason stays
                // in the announcement. Never recover SN from an unreadable187.
                // Basic retains its own reply path. Missiles now share the same
                // correlated precommit rejection, never an uncorrelated empty state.
                if(MobileCombatPracticeEnabled&&peer.CombatPracticeAccepted&&!rootCommitted&&decodedRequest is {SpellSerial:>0} rejected&&
                    rejected.SpellId!=11001&&
                    requestScope is {Ready:true}&&ReferenceEquals(requestScope,peer.MobileWorld)&&
                    requestSelection==peer.WholeSelectionEpoch&&MobileAuthority(peer)&&!MobilePlayerIsDead(peer))
                    SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(rejected.SpellSerial,0,1)));
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement((rootCommitted?"练习施招结果待同步：":"练习施招未执行：")+error.Message));PracticeChanged(peer);
            }
         return true;
 }
}
