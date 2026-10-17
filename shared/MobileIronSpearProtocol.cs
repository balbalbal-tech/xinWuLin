using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW explicitly negotiated one-item test supply; these are not original mobile opcodes.
public static class MobileIronSpearOp
{public const ushort StateRequest=2930,Open=2931,Claim=2932,State=2933,Reply=2934;}
public record MobileIronSpearOpenRequest:Versioned
{
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public long PositionRevision{get;init;}
}
public sealed record MobileIronSpearClaimRequest:MobileIronSpearOpenRequest
{
    [JsonRequired] public string ContactToken{get;init;}="";
    [JsonRequired] public long ExpectedPreviewRevision{get;init;}
}
public sealed record MobileIronSpearState:Versioned
{
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public long PositionRevision{get;init;}
    public long PreviewRevision{get;init;}
    public long SpearRevision{get;init;}
    public bool Enabled{get;init;}
    public bool Saved{get;init;}
    public bool Claimed{get;init;}
    public bool CanClaim{get;init;}
    public uint WireGuid{get;init;}
    public int BagSlot{get;init;}=-2;
    public string ContactToken{get;init;}="";
    public long ContactExpiresUnixMs{get;init;}
    public string Code{get;init;}="";
}
public sealed record MobileIronSpearReply:Versioned
{
    public ushort RequestOpcode{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public string Code{get;init;}="";
    public MobileIronSpearState? State{get;init;}
}
