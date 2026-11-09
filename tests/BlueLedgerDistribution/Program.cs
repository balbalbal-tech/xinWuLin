using Jianxia2.SourceComponents;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int amount in new[]{int.MinValue,-101,-3,0,1,99,100,int.MaxValue})
foreach(int rate in new[]{int.MinValue,-101,0,1,50,100,int.MaxValue})
foreach(bool flags in new[]{false,true})foreach(bool half in new[]{false,true})foreach(bool blocked in new[]{false,true}){
 var f=new F{Rate=rate,Flags=flags,Half=half,Blocked=blocked};BlueLedgerDistribution.Run5e1c06(f,amount,f);
 int adjusted=flags?amount:unchecked((int)((long)rate*amount))/100;if(half)adjusted/=2;
 C(f.Applied==(blocked?null:Math.Max(1,adjusted)));C(f.Mode==(blocked?null:1));
 C(f.Log.Contains("rate")== !flags);C(f.Log.Contains("half")== !blocked);
 if(!flags)C(f.Levels==(-32768,32767,13));
}
{
 var f=new F{Eligible=0};BlueLedgerDistribution.Run5e1c06(f,9,f);C(f.Log.SequenceEqual(new[]{"eligible"}));
 f=new F{Missing=true};BlueLedgerDistribution.Run5e1c06(f,9,f);C(f.Log.SequenceEqual(new[]{"eligible","resolve"}));
 f=new F{Special=true};BlueLedgerDistribution.Run5e1c06(f,-12,f);
 C(f.Log.SequenceEqual(new[]{"eligible","resolve","mode","owner","value","dispatch"}));
 C(f.Dispatched==(-12,42)&&f.Applied is null&&ReferenceEquals(f.SentOwner,f));
 f=new F();BlueLedgerDistribution.Run5e1c06(f,100,f);
 C(f.Log.SequenceEqual(new[]{"eligible","resolve","mode","owner","flags","bonus","owner","ownerLevel","actorLevel","rate","gate","half","apply"}));
}
{
 var f=new F{FailGate=true};bool failed=false;try{BlueLedgerDistribution.Run5e1c06(f,100,f);}catch(ApplicationException){failed=true;}
 C(failed&&f.Applied is null&&!f.Log.Contains("half"));
}
// Later normal-path owner read is live; special dispatch retains its captured owner.
{
 var f=new F();f.AfterFlags=()=>f.NextOwner=new Other();BlueLedgerDistribution.Run5e1c06(f,100,f);
 C(f.Levels==(-32768,23,13));C(f.Applied==100);
 f=new F{Special=true};f.AfterValue=()=>f.NextOwner=new Other();BlueLedgerDistribution.Run5e1c06(f,100,f);
 C(ReferenceEquals(f.SentOwner,f));C(f.Dispatched==(100,42));
}
Console.WriteLine($"PASS {checks} checks; complete 5e1c06 dependency dispatch and signed arithmetic; no actual reward/Host claim");
sealed class F:IBlueDistributionActor,IBlueDistributionPlayer,IBlueDistributionOwner,IBlueDistributionCalls{
 public int Eligible=1,Rate=100;public Action? AfterFlags,AfterValue;public IBlueDistributionOwner? NextOwner;public bool Missing,Special,Flags,Half,Blocked,FailGate;public int? Applied,Mode;
 public (int,int,int) Levels;public (int,int)? Dispatched;public IBlueDistributionOwner? SentOwner;public List<string>Log=new();
 public int Eligible4b9eee(){Log.Add("eligible");return Eligible;}
 public IBlueDistributionPlayer? Resolve5ffb94(){Log.Add("resolve");return Missing?null:this;}
 short IBlueDistributionActor.ReadLevelD6(){Log.Add("actorLevel");return short.MinValue;}
 short IBlueDistributionOwner.ReadLevelD6(){Log.Add("ownerLevel");return short.MaxValue;}
 public void Apply5c3346(int amount,int mode){Log.Add("apply");Applied=amount;Mode=mode;}
 public int Mode53a262(){Log.Add("mode");return Special?1:0;}
 public int Value4dcef4(){Log.Add("value");AfterValue?.Invoke();return 42;}
 public int ReadBonus6874(){Log.Add("bonus");return 13;}
 public void Dispatch53afb8(int value,int amount,IBlueDistributionOwner owner){Log.Add("dispatch");Dispatched=(amount,value);SentOwner=owner;}
 public int GateAaa11c(){Log.Add("gate");if(FailGate)throw new ApplicationException();return Blocked?1:0;}
 public int HalfAaa0e8(){Log.Add("half");return Half?1:0;}
 public int Flags4d48e2(int mask){Log.Add("flags");if(mask!=0x4000)throw new Exception();AfterFlags?.Invoke();return Flags?1:0;}
 public IBlueDistributionOwner ReadOwnerA8(){Log.Add("owner");return NextOwner??this;}
 public int Rate4cdce8(int actorLevel,int ownerLevel,int bonus){Log.Add("rate");Levels=(actorLevel,ownerLevel,bonus);return Rate;}
}

sealed class Other:IBlueDistributionOwner{public int Flags4d48e2(int mask)=>0;public short ReadLevelD6()=>23;}
