using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Explicit NEW test-only K action. No NPC, medicine, MP/AP or native refill grant.
public sealed record MobileBladeGasSupplyPolicy(string PolicyId,int Version);
public sealed record MobileBladeGasSupplyReceipt(
    string PolicyId,int Version,long Sequence,string OperationId,string RequestHash,
    uint CharacterId,int Generation,string MovementSession,int MapId,long AcceptedMs,
    long AfterCastSequence,long OwnerRevisionBefore,long OwnerRevisionAfter,
    MobileBladeGasState GasBefore,int GasAdded,MobileBladeGasState GasAfter);
public sealed record MobileBladeGasSupplyRequest:Versioned
{
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public int MapId{get;init;}
    public long PositionRevision{get;init;}
    public long ExpectedOwnerRevision{get;init;}
    public long ExpectedGasRevision{get;init;}
    public int ExpectedGasCurrent{get;init;}
}
public sealed record MobileBladeGasSupplyReply:Versioned
{
    public string PolicyId{get;init;}="";
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public int MapId{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public bool WasReplay{get;init;}
    public string Code{get;init;}="";
    public MobileBladeGasSupplyReceipt? Receipt{get;init;}
}
public static class MobileBladeGasSupplyContract
{
    public const ushort Request=2962,Reply=2963;
    public const string PolicyId="NEW-root-explicit-K-gas-supply-v1";
    public const string GasPolicyId="NEW-root-gas10-explicit-refill-v1";
    public const int MaximumSupplies=1024;
    public const string PendingError="blade_root_gas_supply_pending";
    public const string FullError="blade_root_gas_supply_full";
    public const string StaleError="blade_root_gas_supply_stale";
    public const string CanonicalRules="NEW-explicit-K-gas10-only-v1|catalog18-world48-50-compatible|"+
        "missing-supplies-is-empty|first-supply-transitions-legacy-gas-policy|"+
        "same-owner-idle-no-pending|expected-owner-and-gas-revisions|wholecommit|"+
        "same-operation-replay|reply-before-once-authorized2961|"+
        "no-HP-MP-CD-RNG-monster-or-cast-history-change|cold-interleaved-supply-ledger";
    // Operation is scoped to the original movement session; the request hash uses
    // the shared typed encoder so harmless input JSON property order is irrelevant.
    public static string OperationIdFor(string requestId,string movementSession)=>
        Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("root-gas-supply|"+movementSession+"|"+requestId)));
    public static string RequestHashFor(MobileBladeGasSupplyRequest request)=>
        Convert.ToHexString(SHA256.HashData(WireJson.Encode(request)));
    public static MobileBladeGasSupplyPolicy Policy{get;}=new(PolicyId,1);
    public static bool IsPolicyValid(MobileBladeGasSupplyPolicy? policy)=>policy==Policy;
    public static bool IsGasStateValid(MobileBladeGasState? gas)=>gas is not null&&
        gas.PolicyId is MobileLuohanRootContract.GasPolicyId or GasPolicyId&&gas.Version==1&&
        gas.Maximum==10&&gas.Current is >=0 and <=10&&gas.Revision>0;
    public static bool IsStateValid(MobileBladeGasState? gas,MobileBladeGasSupplyPolicy? policy)=>
        IsGasStateValid(gas)&&(policy is null?gas!.PolicyId==MobileLuohanRootContract.GasPolicyId:IsPolicyValid(policy));
    public static bool IsReceiptValid(MobileBladeGasSupplyReceipt? r)=>r is not null&&
        r.PolicyId==PolicyId&&r.Version==1&&r.Sequence is >=1 and <=MaximumSupplies&&
        Hash(r.OperationId)&&Hash(r.RequestHash)&&r.CharacterId>0&&r.Generation>0&&
        r.MovementSession is{Length:32}&&r.MovementSession.All(char.IsAsciiHexDigit)&&r.MapId is 25 or 8&&
        r.AcceptedMs>=0&&r.AfterCastSequence>=1&&r.OwnerRevisionBefore>0&&r.OwnerRevisionBefore<long.MaxValue&&
        r.OwnerRevisionAfter==r.OwnerRevisionBefore+1&&IsGasStateValid(r.GasBefore)&&
        r.GasBefore.Current<10&&r.GasBefore.Revision<long.MaxValue&&
        r.GasAdded==10-r.GasBefore.Current&&r.GasAfter==new MobileBladeGasState(GasPolicyId,1,10,10,r.GasBefore.Revision+1);
    private static bool Hash(string? value)=>value is{Length:64}&&value.All(char.IsAsciiHexDigit);
}
