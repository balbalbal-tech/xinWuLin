using System.Security.Cryptography;
using Jianxia2.BusinessHost.OrdinaryCombat;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Deliberately no constructor option, CLI, opcode or menu binding in this candidate.
    private readonly bool _ordinaryThirdLessonEnabled = false;
    private sealed record ThirdLessonContact(long Peer,ThirdLessonIntent Intent,StarterMenuSession Menu,long Started,long Expires);
    private readonly Dictionary<long,ThirdLessonContact> _thirdLessonContacts=[];
    private (bool Accepted,string Code,string Token) OpenThirdCombatLesson(Peer peer,string menuToken)
    {
        if(!_ordinaryThirdLessonEnabled)return(false,"third_lesson_not_enabled","");
        if(peer.MobileBootstrap || !OrdinaryCombatOwner(peer,out uint id))return(false,"third_lesson_owner","");
        string code=OrdinaryCombatAdmission(peer,true);if(code.Length!=0)return(false,code,"");
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(!_store.State.ActiveSkills.TryGetValue(id,out var owner) || owner.SecondLesson is null ||
            !SecondCombatLessonPolicy.OwnershipValid(owner) || owner.Whole is null || owner.Whole.Casts.Any(c=>c.Status!="completed"))
            return(false,"third_lesson_complete_two_lessons","");
        if(_store.State.OrdinaryThirdLessons?.ContainsKey(id)==true)return(false,"third_lesson_already_recorded","");
        if(!_starterMenus.TryGetValue(peer.Id,out var menu) || menu.Token!=menuToken || menu.Npc.Key!="martial-teacher" ||
            menu.CharacterId!=id || menu.Generation!=a.Generation || menu.Revision!=p.Revision || menu.Position!=p.Position ||
            menu.ExpiresUnixMs<=Now || _time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=StarterMenuLifetimeSeconds)
            return(false,"third_lesson_menu_stale","");
        foreach(long retired in _thirdLessonContacts.Keys.Where(k=>!_peers.ContainsKey(k)).ToArray())_thirdLessonContacts.Remove(retired);
        var movement=_adventureMovement!.State(id,peer.Id)!;
        var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        if(movement.PositionRevision!=p.Revision)return(false,"third_lesson_revision_stale","");
        var intent=new ThirdLessonIntent(id,a.Generation,a.Revision,p.Revision,movement.Session,movement.PositionRevision,menuToken,token);
        _thirdLessonContacts[peer.Id]=new(peer.Id,intent,menu,_time.GetTimestamp(),Math.Min(menu.ExpiresUnixMs,checked(Now+60000)));
        return(true,"",token);
    }
    private (bool Accepted,bool Replay,string Code) LearnThirdCombatLesson(Peer peer,string requestId,ThirdLessonIntent intent)
    {
        if(!_ordinaryThirdLessonEnabled)return(false,false,"third_lesson_not_enabled");
        if(peer.MobileBootstrap || !OrdinaryCombatOwner(peer,out uint id) || id!=intent.Character ||
            !OrdinaryThirdLessonPolicy.IntentValid(intent) || !global::Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(requestId))
            return(false,false,"third_lesson_request");
        if(!AllBusinessSaved || _store.ThirdLessonUnpublished)return(false,false,"third_lesson_recovery_required");
        if(_store.State.Gameplay.Actors[id].Generation!=intent.Generation)return(false,false,"third_lesson_generation_stale");
        string hash=OrdinaryThirdLessonPolicy.Hash(intent);
        if(_store.State.OrdinaryThirdLessons?.GetValueOrDefault(id) is{} old)
            return old.RequestId==requestId ? old.RequestHash==hash ? (true,true,"third_lesson_replayed") : (false,false,"third_lesson_request_conflict") : (false,false,"third_lesson_already_recorded");
        string code=OrdinaryCombatAdmission(peer,true);if(code.Length!=0)return(false,false,code);
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(!_store.State.ActiveSkills.TryGetValue(id,out var owner) || owner.OrdinaryTraining is null || owner.SecondLesson is null ||
            owner.Whole is null || !SecondCombatLessonPolicy.OwnershipValid(owner) || owner.Whole.Casts.Any(c=>c.Status!="completed"))
            return(false,false,"third_lesson_complete_two_lessons");
        if(Now<SecondCombatLessonPolicy.LatestRecordedTime(p,owner))return(false,false,"third_lesson_clock_regressed");
        if(requestId==owner.OrdinaryTraining.RequestId || requestId==owner.SecondLesson.Receipt.RequestId)
            return(false,false,"third_lesson_request_conflict");
        if(!_thirdLessonContacts.TryGetValue(peer.Id,out var contact) || contact.Intent!=intent)return(false,false,"third_lesson_contact_stale");
        // This fence must NOT call AllBusinessSaved/Admission after replacement:
        // our own unpublished latch is expected during inline publication.
        void Fence()
        {
            var movement=_adventureMovement!.State(id,peer.Id);
            if(!OrdinaryCombatOwner(peer,out uint current)||current!=id ||
                !ReferenceEquals(_store.State.AdventurePlayers[id],p)||!ReferenceEquals(_store.State.Gameplay.Actors[id],a)||
                !ReferenceEquals(_store.State.ActiveSkills[id],owner)||!ReferenceEquals(_thirdLessonContacts.GetValueOrDefault(peer.Id),contact)||
                !ReferenceEquals(_starterMenus.GetValueOrDefault(peer.Id),contact.Menu)||contact.Peer!=peer.Id||
                a.Generation!=intent.Generation||p.CharacterGeneration!=intent.Generation||a.Revision!=intent.ActorRevision||p.Revision!=intent.PlayerRevision||
                p.Position!=contact.Menu.Position||contact.Expires<=Now||
                _time.GetElapsedTime(contact.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=60||
                _time.GetElapsedTime(contact.Menu.Started,_time.GetTimestamp()).TotalSeconds is <0 or >=StarterMenuLifetimeSeconds||
                movement is null||movement.Moving||!movement.Saved||movement.Session!=intent.MovementSession||movement.PositionRevision!=intent.PositionRevision)
                throw new InvalidOperationException("third_lesson_context_changed");
        }
        bool handedOff=false;
        try
        {
            Fence();BusinessStore.Validate(_store.State);
            var next=SecondCombatLessonPolicy.Copy(_store.State);
            var receipt=new StoredOrdinaryThirdLesson{RequestId=requestId,RequestHash=hash,Intent=intent,
                CreationIdentity=p.PolicySha256,SecondLessonHash=OrdinaryThirdLessonPolicy.Hash(owner.SecondLesson.Receipt),
                TrainingCompletionHash=OrdinaryThirdLessonPolicy.Hash(p.StarterTraining!.Completion),LearnedUnixMs=Now,
                CombatRevision=owner.Revision,CompletedCastCount=owner.Whole.Casts.Count,Position=p.Position,Hp=p.Hp,Gas=p.CombatResources!.Gas};
            next.OrdinaryThirdLessons ??= [];
            next.OrdinaryThirdLessons.Add(id,receipt);
            code=OrdinaryCombatAdmission(peer,true);if(code.Length!=0)return(false,false,code);
            handedOff=true;_store.CommitThirdCombatLesson(next,Fence);
            _thirdLessonContacts.Remove(peer.Id);
            return(true,false,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {if(_store.ThirdLessonUnpublished)_ordinaryCombatFaulted=true;return(false,false,_store.ThirdLessonUnpublished?"third_lesson_cold_reload_required":"third_lesson_save_failed");}
        catch{if(handedOff)_ordinaryCombatFaulted=true;throw;}
    }
}
