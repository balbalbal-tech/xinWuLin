using System.Text.Json;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    internal async Task Diagnose(string source)
    {
        Directory.CreateDirectory(temporary);var login=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(source,"private-login.json"))).RootElement;
        var auth=new AuthRequest{Username=login.GetProperty("Username").GetString()!,Password=login.GetProperty("Password").GetString()!};uint id=login.GetProperty("CharacterId").GetUInt32();
        string save=Path.Combine(temporary,"diagnosis");CopySave(Path.Combine(source,"save"),save);
        try
        {
            await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:login.GetProperty("ClockTicks").GetInt64());await f.Host.StartAsync();await using var c=await f.Login(auth);await TrainingHostFixture.Select(c,id);
            var s=await Lesson(c);Console.WriteLine("state code="+s.Code);
            var open=(await c.Call(OrdinaryCombatOp.Open,OpenIntent(s))).Json<OrdinaryCombatReply>();Console.WriteLine("open "+open.Accepted+" "+open.Code);
            var request=LearnIntent(open.State!);await f.Fault(c,true);string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
            var packet=await c.Call(OrdinaryCombatOp.Learn,request);Console.WriteLine("opcode="+packet.Opcode+" error="+(packet.Opcode==Op.Result?packet.Json<ActionResult>().Error:""));var failed=packet.Json<OrdinaryCombatReply>();Console.WriteLine("failed "+failed.Accepted+" "+failed.Code+" same="+(before==f.StateJson())+" disk="+disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)));
            await f.Fault(c,false);var learned=(await c.Call(OrdinaryCombatOp.Learn,request)).Json<OrdinaryCombatReply>();Console.WriteLine("learned "+learned.Accepted+" "+learned.Code);
        }
        finally{Directory.Delete(temporary,true);}
    }
}
