using Jianxia2.Shared;
// Exact projection expression; only root/owner dictionaries are outer doubles.
public sealed record Owner(uint CharacterId,object? MobileTaskFlow=null);
public sealed class Root{public Dictionary<uint,bool> MobileMetricRecords=new(); public Dictionary<uint,bool> MobileRuntimeRecords=new();}
public sealed class Gate{Root state; public Gate(Root value){state=value;} OrdinaryContinuationJournalSnapshot ProjectContinuationJournal(Owner p)=>new(1,p.CharacterId,1,1,[]); public OrdinaryContinuationJournalSnapshot? Read(Owner player,Root? itemAuthorityState=null)=>player.MobileTaskFlow is null && !(itemAuthorityState ?? state).MobileMetricRecords.ContainsKey(player.CharacterId) && !(itemAuthorityState ?? state).MobileRuntimeRecords.ContainsKey(player.CharacterId) ? ProjectContinuationJournal(player) : null; }
