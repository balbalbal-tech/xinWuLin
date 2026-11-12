namespace Jianxia2.BusinessHost;
internal sealed class MobilePlayerSenderLease
{
    internal readonly object Host,Peer,Selection,PlayerLifetime;
    internal readonly NewMobileRuntimeHandle Runtime;
    internal readonly NewMobileRuntimeRegistry Registry;
    internal readonly long PeerId,SelectionEpoch,CharacterGeneration,RegistrationGeneration;
    internal readonly int Link;
    internal readonly uint Character;
    internal readonly ulong PlayerAddress;
    internal bool Retired;
    internal MobilePlayerSenderLease(object host,object peer,object selection,NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle runtime,
        object playerLifetime,ulong playerAddress,long peerId,long selectionEpoch,long characterGeneration,
        long registrationGeneration,int link,uint character)
        =>(Host,Peer,Selection,Registry,Runtime,PlayerLifetime,PlayerAddress,PeerId,SelectionEpoch,CharacterGeneration,RegistrationGeneration,Link,Character)=
          (host,peer,selection,registry,runtime,playerLifetime,playerAddress,peerId,selectionEpoch,characterGeneration,registrationGeneration,link,character);
}
