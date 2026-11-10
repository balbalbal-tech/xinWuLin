using Jianxia2.Shared.ConfiguredWorld;
namespace NameOwnerProof;
public partial class Owner
{
 private bool LobbyCurrent=>!gracefulExitStarted&&options?.OrdinaryLobbyEnabled==true&&lobbyLease is not null&&ReferenceEquals(connection,lobbyTransport)&&generation==lobbyGeneration&&connection.Connected&&connection.IsReceiveGeneration(lobbyReceiveGeneration)&&!exiting;
 private NewCharacterDirectoryRow? CurrentLobbyCharacter=>LobbyCurrent&&lobbyWire?.EnteredWorld==true&&lobbyAdmittedCharacter is{} row&&ordinaryLifeCharacter==row.CharacterId?row:null;
 public string? Display(string character)=>CurrentLobbyCharacter is{} named&&named.CharacterId==character?named.Name:null;
}
