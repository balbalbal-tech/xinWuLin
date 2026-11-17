using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

int checks=0;
void Check(bool condition,string name)
{
    if(!condition)throw new InvalidOperationException(name);
    checks++;
    Console.WriteLine("PASS "+name);
}

long now=1000;
var state=new NewDefault1267ClientState(()=>now);
var negotiation=new NewDefault1267Negotiation(1,NewDefault1267Protocol.Mode,22,
    NewDefault1267Protocol.Profile,new string('a',64),new string('b',64),"fresh-career3",1,1);
var agreement=new NewDefault1267Agreement(1,negotiation.Mode,22,negotiation.Profile,
    negotiation.ManifestIdentity,negotiation.BindingIdentity);
state.Admit(agreement,new(negotiation,"AwaitingRosterAck",null,null));
state.Observe(new(negotiation,"ReadOnly",null,null));

Check(!state.CanAct,"cold task scope remains non-actionable");
Check(state.AvailableAction=="","cold read-only scope emits no Submit or resume action");
Check(!state.IsOpen&&state.Display is null,"cold task modal remains closed");
string? notice=state.TakeNotice();
Check(notice is not null&&notice.Contains("只读",StringComparison.Ordinal)&&
    notice.Contains("接取",StringComparison.Ordinal)&&notice.Contains("提交",StringComparison.Ordinal),
    "read-only reconnect surfaces a clear task status");
Check(state.TakeNotice() is null,"read-only notice is emitted once");

state.Observe(new(negotiation,"ReadOnly",null,null));
Check(state.TakeNotice() is null,"repeated read-only snapshots do not spam status");

state.Observe(new(negotiation,"Ready",7,new string('c',64)));
Check(state.TakeNotice() is null,"ready state does not emit a stale read-only notice");
state.Observe(new(negotiation,"ReadOnly",null,null));
Check(state.TakeNotice()==notice,"a later read-only transition emits its own notice");
state.Observe(new(negotiation,"ReadOnly",null,null));
Check(state.TakeNotice() is null,"later repeated read-only snapshots remain quiet");

Console.WriteLine($"PASS TOTAL {checks} CURRENT_SOURCE_DEFAULT1267_COLD_READONLY_NOTICE");
