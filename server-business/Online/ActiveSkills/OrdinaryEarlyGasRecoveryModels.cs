using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
// NEW one-time early credit; separate from the unchanged post35 recovery ledger.
internal sealed class StoredOrdinaryEarlyGasRecovery
{
    [JsonRequired] public int Version{get;set;}=1;
    [JsonRequired] public string PolicyId{get;set;}=OrdinaryEarlyGasRecoveryPolicy.Id;
    [JsonRequired] public string RequestId{get;set;}="";
    [JsonRequired] public string RequestSha256{get;set;}="";
    [JsonRequired] public OrdinaryEarlyGasCommand Intent{get;set;}=null!;
    [JsonRequired] public uint CharacterId{get;set;}
    [JsonRequired] public int CharacterGeneration{get;set;}
    [JsonRequired] public string CreationSha256{get;set;}="";
    [JsonRequired] public long AcceptedUnixMs{get;set;}
    [JsonRequired] public AdventurePosition Position{get;set;}
    [JsonRequired] public long WorldRevisionBefore{get;set;}
    [JsonRequired] public int GasBefore{get;set;}
    [JsonRequired] public int GasAfter{get;set;}
}
