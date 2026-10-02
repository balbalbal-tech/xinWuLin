using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed partial class GameServer
{
    private void CharacterLifecycle(Peer peer,CharacterLifecycleRequest request,bool archive)
    {
        ushort op=archive?Op.CharacterArchive:Op.CharacterRestore;
        if(!_store.State.Characters.TryGetValue(request.CharacterId,out var character)||character.Account!=peer.Account)
        {Reply(peer,op,false,"character_not_owned",request.RequestId);return;}
        if(_players.ContainsKey(character.Id)){Reply(peer,op,false,"character_online",request.RequestId);return;}
        if(!string.Equals(request.ConfirmName,character.Name,StringComparison.Ordinal)){Reply(peer,op,false,"character_name_mismatch",request.RequestId);return;}
        if(!archive&&character.Archived&&_store.State.Accounts[peer.Account!].CharacterIds.Count(id=>!_store.State.Characters[id].Archived)>=4)
        {Reply(peer,op,false,"character_limit",request.RequestId);return;}
        bool old=character.Archived;character.Archived=archive;
        try{SavePersistentState();}
        catch(Exception ex)when(ex is IOException or UnauthorizedAccessException)
        {character.Archived=old;_stop.Cancel();_listener?.Stop();foreach(var connection in _peers.Values)connection.Close();throw;}
        Reply(peer,op,true,"",request.RequestId);SendCharacters(peer,"");
    }
}
