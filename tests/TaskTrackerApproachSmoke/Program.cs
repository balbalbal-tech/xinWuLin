using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
int n=0;void Check(bool v,string label){if(!v)throw new Exception(label);n++;}
var row=new NewSourceTaskTrackerSnapshot(new(),1,1205,"Active","source title","last inspected 0/3");
var npc=new NewConfiguredEntityState(new(1,1,1,1,1,"source NPC","Npc",0,0,0,0,"fixture-only",false,null,null,null,null,SourceRecordSha256:new string('a',64)),1,true);
var c=new NewTaskTrackerApproachContinuation();c.Bind(1,row,npc,true);
Check(c.Matches(row,npc,true,false),"exact admitted row and source");
Check(!c.Matches(row with{},npc,true,false),"equal copied row not same observed owner token");
Check(!c.Matches(row,npc with{Generation=2},true,false),"new NPC life mismatch");
Check(!c.Matches(row,npc with{Entity=npc.Entity with{ClientMapId=2}},true,false),"new map source mismatch");
Check(!c.Matches(row,npc,false,false),"retired owner mismatch");
Check(!c.Matches(row,npc,true,true),"unknown mutation blocks");
Check(!c.TryTake(1,npc,true,false,out _)&&c.Current is not null,"at endpoint but manual ledger lag retains bounded approach continuation");
Check(c.TryTake(1,npc,true,true,out var ready)&&ready!.Kill&&ReferenceEquals(ready.Row,row),"fresh readonly inspect continuation");
Check(!c.TryTake(1,npc,true,true,out _),"consume once no duplicate inspect");
c.Bind(2,row,npc,false);Check(!c.TryTake(1,npc,true,true,out _)&&c.Current?.IntentId==2,"late callback cannot cancel newer intent");
Check(!c.TryTake(2,npc,false,true,out _)&&c.Current is null,"scope or life owner loss retires");
c.Bind(3,row,npc,false);Check(!c.TryTake(3,npc with{Alive=false},true,true,out _)&&c.Current is null,"NPC died retires");
c.Bind(4,row,npc,false);var cancelled=c.Cancel();Check(cancelled?.IntentId==4&&c.Current is null,"input cancel retires before callback");Check(!c.TryTake(4,npc,true,true,out _),"cancelled cannot inspect");
foreach(var bad in new[]{row with{QuestId=0},row with{Phase="Completed"},row with{Phase="NotAccepted"}}){bool threw=false;try{c.Bind(5,bad,npc,false);}catch(ArgumentException){threw=true;}Check(threw&&c.Current is null,"invalid tracker task not navigable");}
foreach(var bad in new[]{npc with{Alive=false},npc with{Generation=0},npc with{Entity=npc.Entity with{Role="Monster"}}}){bool threw=false;try{c.Bind(5,row,bad,false);}catch(ArgumentException){threw=true;}Check(threw&&c.Current is null,"invalid source not navigable");}
c.Bind(6,row,npc,true);
Check(!c.TryRequestRead(198,false,true,true),"retired owner cannot schedule read");
Check(!c.TryRequestRead(198,true,false,true),"unACKed movement cannot schedule read");
Check(!c.TryRequestRead(198,true,true,false),"current ledger needs no refresh");
Check(!c.TryRequestRead(0,true,true,true),"invalid revision cannot schedule read");
Check(c.TryRequestRead(198,true,true,true),"missing current ledger requests existing readonly refresh");
Check(!c.TryRequestRead(198,true,true,true),"same revision no repeated refresh scheduling");
Check(!c.TryRequestRead(197,true,true,true),"late world cannot request old refresh");
Check(!c.TryTake(6,npc,true,false,out _)&&c.Current is not null,"requested read does not grant inspect");
Check(c.TryTake(6,npc,true,true,out _),"real ledger admission permits only original continuation");
Check(!c.TryRequestRead(199,true,true,true),"consumed continuation cannot schedule read");
c.Bind(7,row,npc,true);Check(c.TryRequestRead(198,true,true,true),"new owned intent has independent read scheduling");
c.Cancel();Check(!c.TryRequestRead(199,true,true,true),"cancelled continuation cannot schedule read");
Console.WriteLine($"PASS {n} readonly tracker continuation checks; actual path/timeout comes from unchanged NPC approach controller; no Main claim");
