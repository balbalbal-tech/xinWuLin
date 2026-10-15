using Jianxia2.Server.GS.WalkStep;
int checks=0;
void Check(bool value){if(!value)throw new Exception("owner assertion");checks++;}
void Reject(Action action){try{action();}catch(InvalidOperationException){checks++;return;}throw new Exception("expected revoked owner");}
var data=new NewOwnedPlayerData(32);object first=new(),second=new();
var a=data.Claim(first);a.Bytes(first)[7]=91;a.Known(first)[7]=true;
Reject(()=>data.Claim(second));Reject(()=>a.RequireCurrent(second));
data.Detach(a,first);
Reject(()=>a.RequireCurrent(first));Reject(()=>a.Bytes(first));Reject(()=>a.Known(first));Reject(()=>data.Release(a,first));
var b=data.Attach(second);Check(b.Bytes(second)[7]==91&&b.Known(second)[7]);
Reject(()=>data.Attach(first));Reject(()=>a.RequireCurrent(first));
data.Release(b,second);Reject(()=>b.RequireCurrent(second));Reject(()=>data.Attach(first));
var c=data.Claim(first);Check(c.Bytes(first)[7]==0&&!c.Known(first)[7]);Reject(()=>a.RequireCurrent(first));
data.Release(c,first);Console.WriteLine($"PASS {checks} data-owner checks");
