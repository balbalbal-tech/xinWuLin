using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;

internal static class FixtureData
{
    internal static TrustedCharacterImport Characters(string first = "lifecycleqa", string second = "lifecycleqb")=>new()
    {
        Version=1,ProvenanceKind="new-test-fixture",ProvenanceDescription="Explicit isolated level86 actors; no original starting values inferred",
        Characters=[Actor(first,"任务验收甲"),Actor(second,"任务验收乙")]
    };
    private static ImportedActor Actor(string account,string name)=>new()
    {
        Account=account,Name=name,Level=86,Map=100,X=1607,Y=2970,
        AuthorizedBusinessNpcs=[NpcLearningService.LiFengShou.Token.Key],Skills=[new(3,69,79,0)],
        Economy=new(){Cash=1234567,ForgetTask1941=0,Skill3Recipes=[501,502]},
        Travel=new(){FightState=1,PartyId=null,InteractionDomain="owned-npc-only"}
    };
    internal static TrustedWantedLifecycleImport Profiles()=>new()
    {
        Version=1,ProvenanceKind="new-test-fixture",
        ProvenanceDescription="NEW explicit player-state initialization only: no assignment, target, draws or triggers imported; known-nil is injected fixture observation",
        Profiles=[Profile(1),Profile(2)]
    };
    internal static ImportedWantedLifecycle Profile(uint id)
    {
        var tasks=WantedTaskAccess.LifecycleIds.ToDictionary(k=>k,_=>0L);
        tasks[1110]=86;tasks[1108]=261006*256;
        return new()
        {
            CharacterId=id,CharacterGeneration=1,OfficerAuthorized=true,Reputation=7,PlayerSex="少侠",Tasks=tasks,
            VerificationBinding=new(){Kind="known-nil",TaskId=null,Observation="Deliberately injected nil in NEW isolated test; original production global remains Unknown"},
            Calendar=new(){OffsetMinutes=0,TimeZoneObservation="Explicit NEW fixed UTC test calendar"},
            MissionSlots=Enumerable.Repeat(0,36).ToList(),TaskAccessCodes=WantedTaskAccess.LifecycleIds.ToDictionary(k=>k,_=>0),
            TaskObserverMode="new-host-no-external-listeners",
            Inventory=new(){Version=1,CompleteSnapshot=true,Width=2,Height=2,Grid=[0,0,0,0],MaximumWeight=101,NextItemIndex=1,Items=[]}
        };
    }
}
