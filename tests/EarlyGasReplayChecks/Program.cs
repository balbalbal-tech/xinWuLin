using System;
using System.IO;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.ActiveSkills;
internal static class Program
{
    private static void Need(bool ok,string name){if(!ok)throw new Exception(name);}
    private static void Reject(Action action,string name){try{action();}catch(InvalidDataException){return;}throw new Exception(name);}
    private static OrdinaryEarlyGasCommand Command()=>new(){Generation=1,MovementSession=new string('a',32),PositionRevision=20,ExpectedPlayerRevision=20,ExpectedActorRevision=30,ExpectedCombatRevision=40,CastSequenceCut=4,TargetId=3500000001,TargetGeneration=1,TargetRevision=5};
    private static StoredOrdinaryEarlyGasRecovery Receipt()=>new(){Intent=Command(),AcceptedUnixMs=11000,GasBefore=0,GasAfter=10,RequestId="synthetic",CharacterId=1,CharacterGeneration=1,CreationSha256=new string('b',64),RequestSha256=new string('c',64),WorldRevisionBefore=9};
    public static void Main()
    {
        var r=Receipt();int gas=0;
        OrdinaryEarlyGasRecoveryPolicy.Advance(r,null,4,1000,ref gas);Need(gas==10,"exact wait credit");
        Console.WriteLine("PASS 1 zero-to-ten at exact ten-second boundary");
        gas=0;r.AcceptedUnixMs=10999;Reject(()=>OrdinaryEarlyGasRecoveryPolicy.Advance(r,null,4,1000,ref gas),"early credit");
        r.AcceptedUnixMs=11000;gas=1;Reject(()=>OrdinaryEarlyGasRecoveryPolicy.Advance(r,null,4,1000,ref gas),"nonzero credit");
        gas=0;Reject(()=>OrdinaryEarlyGasRecoveryPolicy.Advance(r,null,4,DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),ref gas),"time overflow");
        Console.WriteLine("PASS 2 time and nonzero-balance rejection");
        gas=3;OrdinaryEarlyGasRecoveryPolicy.Advance(r,null,3,1000,ref gas);Need(gas==3,"other cut");
        OrdinaryEarlyGasRecoveryPolicy.Advance(null,null,4,1000,ref gas);Need(gas==3,"missing receipt");
        Console.WriteLine("PASS 3 unrelated cut and missing receipt are no-ops");
        var later=new StoredOrdinaryGasRecoveries();later.Receipts.Add(new(){Intent=new OrdinaryGasRecoveryRequest{CastSequenceCut=4}});
        gas=0;Reject(()=>OrdinaryEarlyGasRecoveryPolicy.Advance(r,later,4,1000,ref gas),"double credit");
        Console.WriteLine("PASS 4 same-cut post35 credit rejected");
        Need(OrdinaryEarlyGasRecoveryPolicy.Ordered(r,31,21,41,11000),"before");
        Need(OrdinaryEarlyGasRecoveryPolicy.Ordered(r,29,19,39,11000),"after");
        Need(!OrdinaryEarlyGasRecoveryPolicy.Ordered(r,31,21,40,11000),"same active cut");
        Need(!OrdinaryEarlyGasRecoveryPolicy.Ordered(r,29,21,41,11000),"mixed domain cuts");
        Need(!OrdinaryEarlyGasRecoveryPolicy.Ordered(r,31,21,41,10999),"later event time inversion");
        Need(!OrdinaryEarlyGasRecoveryPolicy.Ordered(r,29,19,39,11001),"earlier event time inversion");
        Console.WriteLine("PASS 5 strict three-domain ordering");
        var q=Command();var bytes=WireJson.Encode(q);var copy=JsonSerializer.Deserialize<OrdinaryEarlyGasCommand>(bytes,WireJson.Options);
        Need(copy==q,"DTO roundtrip");
        Console.WriteLine("PASS 6 actual command DTO roundtrip");
    }
}
