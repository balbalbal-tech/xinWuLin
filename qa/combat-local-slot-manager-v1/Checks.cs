using Jianxia2.Client.Business;
static class Program{
 static void A(bool x,string m){if(!x)throw new Exception(m);}static CombatTestSkillBook Make(){var b=new CombatTestSkillBook();A(b.Observe(new(1,1,1,"s",true,0,new[]{new CombatTestSkillView(1,"s",0,0,2,2,true,"","",MaximumExecutableLevel:2)})),"observe");b.Select(1,2);b.Bind(0);b.Bind(1);b.UpdateGates(1,1,new[]{new CombatTestSkillGate(1,true,"")},0);return b;}
 static void Main(){
 {var b=Make();var binding=b.Bindings[0]!;var other=b.Bindings[1];var snap=b.Snapshot;long e=b.Epoch;A(b.TryCast(0,0,out _),"cast");A(b.Unbind(0,e,binding),"unbind pending allowed locally");A(b.Bindings[0] is null&&ReferenceEquals(b.Bindings[1],other)&&ReferenceEquals(b.Snapshot,snap)&&b.Epoch==e&&b.Pending&&b.SelectedSkillId==1&&b.SelectedLevel==2,"no global mutations");A(!b.TryCast(1,0,out _),"pending cannot bypass via other slot");A(!b.Unbind(0,e,binding),"duplicate no op");}
 {var b=Make();var old=b.Bindings[0]!;long e=b.Epoch;b.Bind(0);A(b.Bindings[0]==old&&!ReferenceEquals(b.Bindings[0],old),"same-value replacement");A(!b.Unbind(0,e,old),"ABA rejected");A(b.Unbind(0,e,b.Bindings[0]!),"new binding can clear");}
 {var b=Make();var old=b.Bindings[0]!;long e=b.Epoch;b.Suspend();A(!b.Unbind(0,e,old)&&ReferenceEquals(b.Bindings[0],old),"old epoch refused");}
 {var b=Make();var old=b.Bindings[0]!;long e=b.Epoch;b.Clear();A(!b.Unbind(0,e,old),"old owner refused");}
 {var b=Make();var old=b.Bindings[0]!;A(!b.Unbind(-1,b.Epoch,old)&&!b.Unbind(9,b.Epoch,old)&&!b.Unbind(1,b.Epoch,old),"exact slot binding");A(b.Unbind(0,b.Epoch,old)&&b.Gate(1,2,0).CanCast,"gate unchanged");A(b.Bind(0)&&b.TryCast(0,0,out var cast)&&cast?.Level==2,"explicit rebind usable");}
 Console.WriteLine("PASS exact slot detach, pending/owner/learned/gates preserved, replacement ABA rejected, explicit rebind");}
}
