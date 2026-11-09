using Jianxia2.SourceComponents;
class N:IBlueAttackNpc {
 public List<string> Log;public string Name;public int Skill=695,Level=1,Range=10,Flag,Id,Index;public int Requests;public int Packed,Target;public bool Throw;
 public N(List<string> log,string name){Log=log;Name=name;}
 void L(string s)=>Log.Add(Name+s);
 public int CurrentSkill56d63c(){L("skill");return Skill;}public int CurrentLevel56d652(){L("level");return Level;}
 public void Synchronize5c115e(int s,int l){L("sync");Skill=s;Level=l;}
 public int Index4d48bc(){L("index");return Index;}public int Range56d66a(){L("range");return Range;}
 public int Flag4d4906(int s){if(s!=7)throw new Exception();L("flag");return Flag;}
 public int Identity4b9eca(){L("uid");return Id;}
 public int Request5aca52(int a,int m,int t,int p,int z0,int z1,int z2,int z3){if(a!=3||m!=-1||(z0|z1|z2|z3)!=0)throw new Exception();L("request");Requests++;Packed=p;Target=t;if(Throw)throw new InvalidOperationException();return 0;}
}
class C:IBlueAttackCalls,IBlueAttackSkill {
 public List<string> Log;public int Distance=5,Type=1,Mask;public bool Missing;
 public C(List<string> l){Log=l;}
 public int Distance4ca0a4(int s,int t){if(s!=11||t!=22)throw new Exception();Log.Add("distance");return Distance;}
 public IBlueAttackSkill? Lookup6c0140(int s,int l,int z,int m){if(z!=0||m!=-1)throw new Exception();Log.Add("lookup");return Missing?null:this;}
 public int Virtual10(int s){if(s!=4)throw new Exception();Log.Add("type");return Type;}
 public int Virtual18(int s,int l){if(s!=1)throw new Exception();Log.Add("mask");return Mask;}
}
class Program {
 static int checks;static void Check(bool x){checks++;if(!x)throw new Exception("check "+checks);}
 static void Main(){
 var log=new List<string>();var s=new N(log,"s"){Id=101,Index=11};var t=new N(log,"t"){Id=202,Index=22};var c=new C(log);
 int Run(int skill=695,int level=1)=>BlueAttackRequest.RunReachedE0a0a2(s,t,skill,level,c);
 Check(Run()==1);Check(s.Target==202&&s.Packed==66231&&s.Requests==1);
 Check(string.Join(",",log)=="sskill,slevel,tindex,sindex,distance,srange,lookup,type,mask,tuid,srequest");
 log.Clear();Check(Run(0)==0&&log.Count==0);
 log.Clear();c.Distance=10;Check(Run()==0);Check(!log.Contains("lookup"));
 c.Distance=-1;c.Missing=true;log.Clear();Check(Run()==1);Check(s.Requests==1&&!log.Contains("type"));
 c.Missing=false;foreach(int type in new[]{3,25}){c.Type=type;log.Clear();Check(Run()==1);Check(!log.Contains("mask")&&!log.Contains("sflag"));}
 c.Type=0;s.Flag=1;log.Clear();Check(Run()==1);Check(log.Contains("sflag")&&!log.Contains("mask"));
 s.Flag=0;c.Mask=2;Check(Run()==1&&s.Target==101&&s.Requests==2);
 c.Type=1;log.Clear();Check(Run(700,257)==1);Check(!log.Contains("slevel")&&log.Contains("ssync"));Check(s.Packed==unchecked((257<<16)+700));
 log.Clear();Check(Run(700,-1)==1);Check(log.Contains("slevel")&&log.Contains("ssync"));Check(s.Packed==unchecked((-1<<16)+700));
 s.Throw=true;bool threw=false;try{Run(700,-1);}catch(InvalidOperationException){threw=true;}Check(threw);
 Console.WriteLine($"PASS {checks} checks; observed dependency fixtures, no live NPC/Host or cast-success claim");
 }
}
