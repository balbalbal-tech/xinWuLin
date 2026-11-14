using Jianxia2.Client.Business;
static class Program {
static void A(bool x,string m){if(!x)throw new Exception(m);}
static CombatTestSkillBook Make(){var b=new CombatTestSkillBook();A(b.Observe(new(1,1,1,"s",true,0,new[]{new CombatTestSkillView(1,"a",0,0,2,2,true,"","",MaximumExecutableLevel:2),new CombatTestSkillView(2,"b",0,0,1,1,true,"","")})),"observe");b.Select(1,2);A(b.Bind(0),"bind a");b.Select(2,1);A(b.Bind(1),"bind b");A(b.UpdateGates(1,1,new[]{new CombatTestSkillGate(1,true,""),new CombatTestSkillGate(2,true,"")},0),"gates");return b;}
static void Main(){
{var b=Make();var x=b.Bindings[0]!;var y=b.Bindings[1];long e=b.Epoch;var snap=b.Snapshot;A(b.TryCast(0,0,out var inflight),"cast");A(b.Transfer(0,1,e,b.BindingRevision,x,y),"swap");A(ReferenceEquals(b.Bindings[1],x)&&ReferenceEquals(b.Bindings[0],y)&&ReferenceEquals(inflight,x)&&b.Pending&&b.Epoch==e&&ReferenceEquals(snap,b.Snapshot),"inflight preserved");A(!b.TryCast(1,0,out _),"cannot resend");}
{var b=Make();var x=b.Bindings[0]!;long e=b.Epoch,v=b.BindingRevision;A(b.Transfer(0,8,e,v,x,null),"move empty");A(b.Bindings[0] is null&&ReferenceEquals(b.Bindings[8],x)&&b.Gate(1,2,0).CanCast,"move preserves gate");A(!b.Transfer(0,8,e,v,x,null),"stale duplicate");}
{var b=Make();var x=b.Bindings[0]!;long e=b.Epoch,v=b.BindingRevision;A(b.Bind(8)&&b.Unbind(8,e,b.Bindings[8]!),"null ABA");A(!b.Transfer(0,8,e,v,x,null),"null ABA denied");A(!b.Transfer(0,0,e,b.BindingRevision,x,x)&&!b.Transfer(-1,8,e,b.BindingRevision,x,null),"bounds");A(!b.Transfer(0,1,e,b.BindingRevision,x,null),"target mismatch");b.Suspend();A(!b.Transfer(0,8,e,b.BindingRevision,x,null),"owner epoch");}
Console.WriteLine("PASS swap/move, exact refs and null ABA, owner epoch, inflight/pending/gates preserved");}}
