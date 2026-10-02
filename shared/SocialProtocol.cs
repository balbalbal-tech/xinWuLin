namespace Jianxia2.Shared;

/// <summary>New reconstruction protocol v1 social extensions; not recovered legacy opcodes.</summary>
public static class SocialOp
{
    public const ushort StateRequest=1800, State=1801, FriendChange=1802;
    public const ushort PartyInvite=1810, PartyRespond=1811, PartyLeave=1812, PartyKick=1813;
    public const ushort ChatSend=1820, ChatLine=1821;
    public const ushort TradeInvite=1830, TradeRespond=1831, TradeOffer=1832, TradeConfirm=1833, TradeCancel=1834, TradeUpdate=1835;
}
public record SocialTargetRequest : Versioned { public uint TargetCharacterId {get;init;} public string TargetName {get;init;}=""; }
public sealed record FriendChangeRequest : SocialTargetRequest { public string Action {get;init;}="add"; }
public sealed record SocialInvitationResponse : Versioned { public string InvitationId {get;init;}=""; public bool Accept {get;init;} }
public sealed record SocialChatRequest : SocialTargetRequest { public string Channel {get;init;}="private"; public string Text {get;init;}=""; }
public sealed record SocialChatLine : Versioned
{
    public long Sequence {get;init;} public long UnixMilliseconds {get;init;} public string Channel {get;init;}="";
    public uint CharacterId {get;init;} public string Name {get;init;}=""; public uint TargetCharacterId {get;init;} public string PartyId {get;init;}=""; public string Text {get;init;}="";
}
public sealed record SocialCharacter
{
    public uint CharacterId {get;init;} public string Name {get;init;}=""; public int Level {get;init;} public bool Online {get;init;} public uint MapId {get;init;} public string ZoneId {get;init;}="";
}
public sealed record PartyState { public string PartyId {get;init;}=""; public uint LeaderId {get;init;} public int MaximumMembers {get;init;}=4; public List<SocialCharacter> Members {get;init;}=[]; }
public sealed record SocialInvitation
{
    public string InvitationId {get;init;}=""; public uint FromCharacterId {get;init;} public string FromName {get;init;}="";
    public uint ToCharacterId {get;init;} public string ToName {get;init;}=""; public long ExpiresAtUnixMs {get;init;}
}
public sealed record SocialState : Versioned
{
    public uint SelfId {get;init;} public List<SocialCharacter> Friends {get;init;}=[]; public PartyState? Party {get;init;}
    public List<SocialInvitation> PartyInvitations {get;init;}=[]; public TradeState? Trade {get;init;}
}
public sealed record TradeItemOffer { public uint InstanceId {get;init;} public int Quantity {get;init;}=1; }
public sealed record TradeOfferRequest : Versioned
{
    public string TradeId {get;init;}=""; public int Revision {get;init;} public int Gold {get;init;} public List<TradeItemOffer> Items {get;init;}=[];
}
public sealed record TradeConfirmRequest : Versioned { public string TradeId {get;init;}=""; public int Revision {get;init;} }
public sealed record TradeCancelRequest : Versioned { public string TradeId {get;init;}=""; }
public sealed record TradeParticipant
{
    public uint CharacterId {get;init;} public string Name {get;init;}=""; public int Gold {get;init;} public List<InventoryItem> Items {get;init;}=[]; public bool Confirmed {get;init;}
}
public sealed record TradeState : Versioned
{
    public string TradeId {get;init;}=""; public string Status {get;init;}="invited"; public string Reason {get;init;}="";
    public uint InitiatorId {get;init;} public uint RecipientId {get;init;} public int Revision {get;init;}
    public long ExpiresAtUnixMs {get;init;} public float MaximumRange {get;init;}=6; public List<TradeParticipant> Participants {get;init;}=[];
}
