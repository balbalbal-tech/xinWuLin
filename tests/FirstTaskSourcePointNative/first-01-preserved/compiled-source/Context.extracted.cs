using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed record NewTalkFamilyClientContext(object Transport,int TransportGeneration,string CharacterId,long ConnectionGeneration,NewConfiguredWorldPosition Position,bool CanInteract)
{
 // Display-only admitted character name. Never serialized or used for task authority.
 internal string? PlayerDisplayName{get;init;}
}
