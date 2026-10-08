using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
if (args.Length != 2) throw new ArgumentException("usage: OrdinaryCrafting.Tests root report");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
string temporary = Path.Combine(Path.GetTempPath(), "craft-tests-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temporary);
int assertions = 0; List<string> checks = [];
void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException("craft_assert:" + name); }
void Bad(Action a, string name) { assertions++; try { a(); } catch(Exception e) when(e is InvalidDataException or JsonException or InvalidOperationException) { return; } throw new Exception("craft_unexpected_accept:"+name); }
string Dir(string name) => Path.Combine(temporary,name);
OrdinaryCraftingCancelRequest Cancel(CraftFixture f, string craft, string? id = null) => new() { RequestId = id ?? Guid.NewGuid().ToString("N"), CraftRequestId = craft, Generation = 1, ExpectedActorRevision = f.Actor.Revision, ExpectedPlayerRevision = f.Player.Revision };
foreach (string gender in new[]{"male","female"})
{
    var clock = new CraftClock(); string path = Dir(gender); OrdinaryCraftingStartRequest intent;
    using(var f = new CraftFixture(root,path,gender:gender,clock:clock))
    {
        var view = f.Service.View(f.Caller)!;
        Check(!view.Adopted && view.CanStart && view.Stamina==100 && view.Recipe.KnownLevel==1,"known initial policy:"+gender);
        intent=f.Intent(); Check(f.Service.Start(f.Caller,intent).Accepted,"start:"+gender);
        Check(f.Player.OrdinaryCrafting!.Stamina==98 && f.Player.Inventory.Items.Count==0 && f.Actor.Skills[1].Level==1,"paid pending no early output");
        Check(f.Service.Start(f.Caller,intent).WasReplay && f.Player.OrdinaryCrafting.Receipts.Count==1,"pending replay");
        Check(f.Service.Start(f.Caller,intent with{RecipeId=2}).Code=="craft_request_id_conflict","payload conflict");
        Check(f.Service.Start(f.Caller,f.Intent()).Code=="craft_pending","competing start");
        clock.Advance(2999); Check(f.Service.Tick(f.Caller).Code=="craft_not_due","2999ms no output");
        clock.Advance(1); Check(f.Service.Tick(f.Caller).Accepted,"exact 3000 output");
        var item=f.Player.Inventory.Items.Values.Single();
        Check(OrdinaryCraftingService.IsOwnedProduct(f.Player,item) && f.Player.Inventory.BagSlots.Contains(item.InstanceId),"owned bag singleton");
        Check(f.Player.OrdinaryCrafting.Stamina==98 && f.Player.Experience==0 && f.Player.Hp==100 && f.Actor.Economy!.Cash==850,"source2 stamina 0exp frozen stats");
        Check(f.Service.Start(f.Caller,intent).WasReplay && f.Service.Tick(f.Caller).Code=="craft_not_pending" && f.Player.Inventory.Items.Count==1,"lost reply no duplicate");
        Check(f.Bytes().SequenceEqual(File.ReadAllBytes(f.FilePath)),"durable exact snapshot");
    }
    using(var f=new CraftFixture(root,path,clock:clock))
    { Check(f.Service.Start(f.Caller,intent).WasReplay && f.Player.Inventory.Items.Count==1,"cold completed replay"); }
}
checks.Add("male/female initial ownership, exact timing, cost/zero EXP, actual output, pending/completed/cold replay");
using(var f=new CraftFixture(root,Dir("cancel")))
{
    var i=f.Intent(); Check(f.Service.Start(f.Caller,i).Accepted,"cancel start"); var c=Cancel(f,i.RequestId);
    Check(f.Service.Cancel(f.Caller,c).Accepted && f.Player.OrdinaryCrafting!.Stamina==100,"cancel refunds exactly2");
    Check(f.Service.Cancel(f.Caller,c).WasReplay && f.Player.OrdinaryCrafting!.Stamina==100,"cancel replay no double refund");
    Check(f.Service.Cancel(f.Caller,c with{ExpectedActorRevision=1}).Code=="craft_request_id_conflict","cancel mismatch");
    Check(f.Service.Start(f.Caller,f.Intent(c.RequestId)).Code=="craft_request_id_conflict","cross opcode durable id");
    Check(f.Fire().Code=="craft_not_pending" && f.Player.Inventory.Items.Count==0,"cancel never produces");
}
foreach(var reason in new[]{"restart","owner","move","death","fight","unselect-failed-save"})
{
    var clock=new CraftClock(); string path=Dir(reason);
    using(var f=new CraftFixture(root,path,clock:clock))
    {
        Check(f.Upgrade().Accepted,"interrupt start:"+reason);
        if(reason=="restart") { clock.Advance(10000); }
        else
        {
            if(reason=="owner")f.Owner++;
            if(reason=="move") { f.Player.Position=f.Player.Position with{XQ16=f.Player.Position.XQ16+65536}; f.Actor.X++; }
            if(reason=="death")f.Player.Hp=0;
            if(reason=="fight")f.Actor.Travel!.FightState=1;
            if(reason=="unselect-failed-save") { f.Store.BeforeReplace=()=>throw new IOException("test"); Check(f.Service.Interrupt(f.Caller).Code=="craft_save_failed","failed interrupt no publication"); f.Store.BeforeReplace=null; }
            clock.Advance(3000); Check(f.Service.Tick(f.Caller).Accepted,"interrupt finalize:"+reason);
            Check(f.Player.OrdinaryCrafting!.Stamina==100 && f.Player.Inventory.Items.Count==0 && f.Player.OrdinaryCrafting.Receipts[0].Code=="craft_interrupted","refund no offline output:"+reason);
        }
    }
    if(reason=="restart") using(var f=new CraftFixture(root,path,clock:clock))
    { Check(f.Service.Tick(f.Caller).Accepted && f.Player.OrdinaryCrafting!.Stamina==100 && f.Player.Inventory.Items.Count==0,"cold pending refund never finish"); }
}
checks.Add("cancel refund/replay; restart, replaced owner, changed position, death, fight, failed logout save all refund without output");
using(var f=new CraftFixture(root,Dir("authority")))
{
    var i=f.Intent(); var bytes=f.Bytes();
    Check(f.Service.Start(f.Caller with{Account="other"},i).Code=="craft_owner_required","account");
    Check(f.Service.Start(f.Caller with{OwnerToken=2},i).Code=="craft_owner_replaced","session");
    Check(f.Service.Start(f.Caller,i with{Generation=2}).Code=="craft_generation_stale","generation");
    Check(f.Service.Start(f.Caller,i with{ExpectedActorRevision=2}).Code=="craft_revision_stale","revision");
    Check(f.Service.Start(f.Caller,i with{RequestId="../bad"}).Code=="craft_request_invalid","invalid id");
    f.Denied="craft_movement_active";Check(f.Service.Start(f.Caller,i).Code==f.Denied,"moving admission");f.Denied=null;
    f.Saved=false;Check(f.Service.Start(f.Caller,i).Code=="craft_save_pending","other producer dirty");f.Saved=true;
    Check(bytes.SequenceEqual(f.Bytes()),"all denials immutable");
    Check(f.Service.Start(f.Caller,i).Accepted,"authority start"); f.Clock.Advance(3000);
    foreach(string gate in new[]{"craft_movement_active","craft_interaction_active","craft_transition_pending"})
    { f.Denied=gate;Check(f.Service.Tick(f.Caller).Code==gate && f.Player.Inventory.Items.Count==0,"terminal full admission:"+gate); }
    f.Denied=null;Check(f.Service.Tick(f.Caller).Accepted,"deferred live completion");
}
foreach(string fault in new[]{"before","replace","skip-publish","double-publish"})
{
    using var f=new CraftFixture(root,Dir(fault));var bytes=f.Bytes(); var disk=File.ReadAllBytes(f.FilePath);
    if(fault=="before")f.BeforeCommit=_=>throw new IOException("test");
    if(fault=="replace")f.Store.BeforeReplace=()=>throw new IOException("test");
    if(fault=="skip-publish")f.SkipPublish=true;
    if(fault=="double-publish")f.DoublePublish=true;
    var result=f.Upgrade(); Check(!result.Accepted && !result.Saved,"fault rejected:"+fault);
    if(fault is "before" or "replace") { Check(f.Bytes().SequenceEqual(bytes)&&File.ReadAllBytes(f.FilePath).SequenceEqual(disk),"rollback:"+fault); f.BeforeCommit=null;f.Store.BeforeReplace=null;Check(f.Upgrade().Accepted,"safe retry:"+fault); }
    else { Check(f.Service.Faulted,"ambiguous publication latched:"+fault); Bad(()=>f.Store.Save(),"durable unpublished blocks all writers"); }
}
using(var f=new CraftFixture(root,Dir("terminal-retry")))
{
    var i=f.Intent();Check(f.Service.Start(f.Caller,i).Accepted,"retry start");var before=f.Bytes();f.Clock.Advance(3000);
    f.Store.BeforeReplace=()=>throw new IOException("test");Check(f.Service.Tick(f.Caller).Code=="craft_save_failed" && before.SequenceEqual(f.Bytes()),"failed output rollback");
    f.Store.BeforeReplace=null;Check(f.Service.Tick(f.Caller).Accepted && f.Service.Start(f.Caller,i).WasReplay && f.Player.Inventory.Items.Count==1,"output retry one item");
}
checks.Add("ownership and stale payloads; full terminal movement/dialogue/transition admission; start/output write failures; skipped/double publication fail closed");
using(var f=new CraftFixture(root,Dir("capacity")))
{
    Check(f.Upgrade().Accepted,"reserve start");Check(OrdinaryCraftingService.ReserveBytes(f.Store.State)==2048,"terminal capacity reserved");
    f.Clock.Advance(3000);Check(f.Service.Tick(f.Caller).Accepted && OrdinaryCraftingService.ReserveBytes(f.Store.State)==0,"reserve released");
    var item=f.Player.Inventory.Items.Values.Single(); item.Weight=1;Bad(()=>BusinessStore.Validate(f.Store.State),"tampered output metadata");item.Weight=0;
    f.Player.OrdinaryCrafting!.Stamina++;Bad(()=>BusinessStore.Validate(f.Store.State),"stamina inflation");f.Player.OrdinaryCrafting.Stamina--;
    var r=f.Player.OrdinaryCrafting.Receipts[0];r.TerminalUnixMs=r.StartedUnixMs;Bad(()=>BusinessStore.Validate(f.Store.State),"early completion tamper");r.TerminalUnixMs=r.DueUnixMs;
    f.Player.Inventory.Items.Remove(item.InstanceId);f.Player.Inventory.BagSlots[f.Player.Inventory.BagSlots.IndexOf(item.InstanceId)]=0;
    BusinessStore.Validate(f.Store.State);Check(f.Service.Start(f.Caller,f.Intent(r.RequestId) with{ExpectedActorRevision=r.ExpectedActorRevision,ExpectedPlayerRevision=r.ExpectedPlayerRevision}).WasReplay,"consumed output receipt cannot remint");
}

using(var f=new CraftFixture(root,Dir("limits")))
{
    void Fill(int count, int weight=0)
    {
        for(int n=0;n<count;n++)
        {
            long id=f.Player.Inventory.NextInstanceId++;int slot=f.Player.Inventory.BagSlots.IndexOf(0);
            f.Player.Inventory.Items.Add(id,new(){InstanceId=id,Generation=1,Genre=2,Detail=999,Particular=999,Name="test capacity object",Quantity=1,Weight=weight,RequiredLevel=1,SourceCatalogSha256=new string('a',64)});
            f.Player.Inventory.BagSlots[slot]=id;
        }
    }
    Fill(1,1000);Check(f.Upgrade().Accepted,"zero-weight loaf allowed at exact max weight");Check(f.Fire().Accepted,"max weight output");
    Fill(62);Check(f.Upgrade().Code=="craft_inventory_full","full bag before payment");
    long remove=f.Player.Inventory.BagSlots[^1];f.Player.Inventory.BagSlots[^1]=0;f.Player.Inventory.Items.Remove(remove);
    Check(f.Upgrade().Accepted,"last cell pending");Fill(1);Check(f.Fire().Accepted&&f.Player.OrdinaryCrafting!.Receipts[^1].Code=="craft_inventory_full"&&f.Player.OrdinaryCrafting.Stamina==98,"late full bag refunds reservation");
}
using(var f=new CraftFixture(root,Dir("stamina")))
{
    for(int i=0;i<50;i++){Check(f.Upgrade().Accepted,"finite craft purchase"+i);Check(f.Fire().Accepted,"finite output"+i);}
    Check(f.Player.OrdinaryCrafting!.Stamina==0&&f.Player.Inventory.Items.Count==50&&f.Upgrade().Code=="craft_stamina_insufficient","50 crafts exhaust100 stamina no regeneration");
}
using(var f=new CraftFixture(root,Dir("interleave")))
{
    int calls=0;f.OnAuthorize=()=>{if(++calls==2){f.Player.Experience++;f.Player.Revision++;f.Actor.Revision++;f.Store.Save();}};
    Check(f.Upgrade().Code=="craft_revision_stale"&&f.Player.OrdinaryCrafting is null&&f.Player.Experience==1,"handoff rechecks canonical revisions no lost newer reward");
}
checks.Add("full bag prepayment and terminal refund, zero-weight at max carrying weight,50 crafts exhaust100 stamina,no passive regen,revision race does not overwrite newer EXP");
Directory.CreateDirectory(Path.GetDirectoryName(report)!);File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,assertions,checks},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS {assertions} crafting assertions");
