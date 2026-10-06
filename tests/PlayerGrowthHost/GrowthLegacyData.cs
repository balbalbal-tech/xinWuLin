using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;

internal static class GrowthLegacyData
{
    internal static TrustedCharacterImport Characters() => new()
    {
        Version=1,ProvenanceKind="new-test-fixture",
        ProvenanceDescription="Explicit isolated level-86 business actors; these are not original player starting values",
        Characters=[Actor("turninqa","交付验收甲"),Actor("turninqb","交付验收乙")]
    };
    private static ImportedActor Actor(string account,string name)=>new()
    {
        Account=account,Name=name,Level=86,Map=100,X=1607,Y=2970,
        AuthorizedBusinessNpcs=[NpcLearningService.LiFengShou.Token.Key],Skills=[new(3,69,79,0)],
        Economy=new(){Cash=1234567,ForgetTask1941=0,Skill3Recipes=[501,502]},
        Travel=new(){FightState=1,PartyId=null,InteractionDomain="owned-npc-only"}
    };
    internal static TrustedWantedImport Assignments(WantedKillerCatalog catalog)=>new()
    {
        Version=1,ProvenanceKind="new-test-fixture",
        ProvenanceDescription="Source-selected logical wanted target for surrender and officer handoff; not world spawn or kill attribution",
        Assignments=[Assignment(1,catalog),Assignment(2,catalog)]
    };
    private static ImportedWantedAssignment Assignment(uint id,WantedKillerCatalog catalog)=>new()
    {
        CharacterId=id,CharacterGeneration=1,TargetIdentity=8800+id,TargetGeneration=3,
        TargetName=id==1?"通缉验收目标":"第二角色目标",PlayerSex="少侠",SourceCommit=WantedQuestSource.Commit,
        KillerId=1036,PositionId=1001,TemplateName=catalog.ResolveSelection(86,1036,1001).Template.TemplateName,
        Map=204,RawWorldX=1453,RawWorldY=3468,RawSpawnArguments=[204,1453,3468,-1,1,1,450],
        ScriptBinding=WantedQuestContext.TalkScript,LifetimeSeconds=450,Timer500Handle=9500+id,Timer500Active=true,
        Tasks=new(){[1100]=1,[1105]=8800+id}
    };
    internal static TrustedWantedTurnInImport TurnIns(OnlineState state)=>new()
    {
        Version=1,ProvenanceKind="new-test-fixture",
        ProvenanceDescription="NEW injected known-nil verification binding, fixed UTC test calendar, complete six-template inventory and empty mission listeners; not observed GS deployment",
        Profiles=state.Wanted.Keys.Select(id=>Profile(state,id)).ToList()
    };
    internal static ImportedWantedTurnIn Profile(OnlineState state,uint id)=>new()
    {
        CharacterId=id,CharacterGeneration=state.Gameplay.Actors[id].Generation,
        AssignmentId=state.Wanted[id].AssignmentId,AssignmentRevision=state.Wanted[id].Revision,
        OfficerAuthorized=true,Reputation=7,
        InitialTasks=new(){[0]=0,[1108]=261005*256+19,[1110]=86,[1115]=0},
        VerificationBinding=new(){Kind="known-nil",TaskId=null,Observation="Deliberate nil injected in isolated NEW test environment; original global binding remains Unknown"},
        Calendar=new(){OffsetMinutes=0,TimeZoneObservation="Explicit NEW test calendar fixed offset UTC+00:00; original deployment timezone is not inferred"},
        MissionSlots=Enumerable.Repeat(0,36).ToList(),
        TaskAccessCodes=WantedTaskAccess.SupportedIds.ToDictionary(x=>x,_=>0),
        TaskObserverMode="new-host-no-external-listeners",
        Inventory=new(){Version=1,CompleteSnapshot=true,Width=2,Height=2,Grid=[1,0,0,0],MaximumWeight=101,NextItemIndex=2,
            Items=[new(){ItemIndex=1,Genre=2,Detail=0,Particular=338,Quantity=1,RawStatus=1}]}
    };
}
