using Jianxia2.Client.Business;
static class Checks {
 static void Need(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);}
 static void Main(){
  var r=new CombatTestSkillActionRecord();Need(r.Begin(null,35,2,"技能",7,3)==0,"no owner no record");
  long first=r.Begin("owner",35,2,"技能",7,3);Need(r.Local("owner",first,"approaching","尚未施放")&&r.Current is{Level:2,TargetId:7,TargetLife:3},"choice survives approach");
  Need(r.Local("owner",first,"not-sent","放弃本地靠近")&&!r.Queue("owner",first,"req","op",35,2,7,3),"cancelled local intent cannot queue");
  long second=r.Begin("owner",35,2,"技能",7,3);Need(!r.Local("owner",first,"not-sent","旧回调")&&!r.Queue("foreign",second,"req","op",35,2,7,3)&&!r.Queue("owner",second,"req","op",35,1,7,3),"old owner token or level rejected");
  Need(r.Queue("owner",second,"req","op",35,2,7,3)&&r.Current!.Phase=="waiting"&&!r.Local("owner",second,"not-sent","取消"),"queued unknown result cannot local cancel");
  Need(!r.Confirm("owner","foreign","op",true,true,"")&&!r.Confirm("owner","req","other",true,true,""),"exact request and operation required");
  Need(r.Confirm("owner","req","op",true,true,"")&&r.Current!.Detail.Contains("不代表命中或伤害")&&!r.Confirm("owner","req","op",false,false,"late"),"saved confirmation not hit and duplicate cannot replace");
  long third=r.Begin("owner",35,1,"技能",7,3);r.Queue("owner",third,"r2","o2",35,1,7,3);Need(r.Unknown("owner","r2")&&r.Current!.Phase=="unconfirmed"&&!r.Local("owner",third,"not-sent","cancel"),"uncertain write not cancellation");
  long fourth=r.Begin("owner",35,1,"技能",7,3);r.Queue("owner",fourth,"r3","o3",35,1,7,3);Need(!r.Confirm("owner","r2","o2",true,true,"")&&r.Confirm("owner","r3","o3",false,false,"weapon"),"old reply cannot overwrite newer rejection");
  r.ObserveOwner("new-owner");Need(r.Current==null&&r.Text==null,"owner change clears display");
 }
}
