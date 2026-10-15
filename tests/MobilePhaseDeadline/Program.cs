using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
int count=0;
void Check(bool value,string label){if(!value)throw new Exception(label);count++;}
async Task PongStep(OrdinaryRepeatedFixture f)
{
    f.Now+=1000;f.Client.Pump();var packet=await f.Read();
    Check(packet.Opcode==Op.Ping,"responsive peer receives real ping");
    var ping=WireJson.Decode<EmptyRequest>(packet.Payload);
    await f.Send(Op.Pong,new ActionResult{RequestId=ping.RequestId,RequestOpcode=Op.Ping,Success=true});
    await f.WaitIncoming();f.Client.Pump();
}
async Task Expire(OrdinaryRepeatedFixture f)
{
    for(int i=0;i<119;i++)await PongStep(f);
    Check(f.Client.Phase!=MobileBootstrapPhase.Failed,"not early");
    f.Now+=1000;f.Client.Pump();
    Check(f.Client.Failure=="mobile_world_phase_timeout"&&f.Client.Phase==MobileBootstrapPhase.Failed,"phase expires despite Pongs");
}
SingleThread.Run(async()=>
{
    var timer=new MobilePhaseDeadline();timer.Begin(0);Check(!timer.IsExpired(119999),"helper before");timer.Begin(119999);Check(!timer.IsExpired(120000),"progress resets");timer.Clear();Check(!timer.IsExpired(999999),"retire clears");
    await using(var f=await OrdinaryRepeatedFixture.Open())
    {
        await f.Authenticate();string id=f.Client.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=77});await f.Read();
        await f.Send(Op.Result,new ActionResult{RequestId=id,RequestOpcode=Op.CharacterSelect,Success=true});await f.Reply();
        Check(f.Client.Phase==MobileBootstrapPhase.Selecting,"accepted selection waits44");await Expire(f);
    }
    await using(var f=await OrdinaryRepeatedFixture.Open())
    {
        await f.Authenticate();await f.Loading();
        //44 ends the preceding wait. Local assets are deliberately outside this timer.
        for(int i=0;i<121;i++)await PongStep(f);
        Check(f.Client.Phase==MobileBootstrapPhase.Loading,"no duplicate asset-loading deadline");
        Check(f.Client.CompleteMapLoad(f.Client.ScopeEpoch),"exact geometry completion");
        Check((await f.Read()).Opcode==45,"actual45 sent");await Expire(f);
    }
    await using(var f=await OrdinaryRepeatedFixture.Open())
    {
        await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();
        for(int i=0;i<121;i++)await PongStep(f);
        Check(f.Client.Phase==MobileBootstrapPhase.InMap,"42 clears wait");
        await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));
        await f.WaitIncoming();f.Client.Pump();Check(f.Client.Phase==MobileBootstrapPhase.AwaitingLoad,"43 waits next44");await Expire(f);
    }
});
Console.WriteLine($"PASS {count} checks; actual TCP three missing-phase waits, matched Pongs, Loading exclusion and42 completion.");
