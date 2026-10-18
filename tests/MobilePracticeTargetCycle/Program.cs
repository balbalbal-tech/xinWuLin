using Jianxia2.Client.Business;
int passed=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);passed++;Console.WriteLine("PASS "+name);}
MobilePracticeCycleEntry Entry(uint id,bool current=true,bool alive=true,bool visible=true)=>new(id,new object(),new object(),current,alive,visible);
var a=Entry(10);var b=Entry(20);var c=Entry(30);
Check(MobilePracticeTargetCycle.Next([],null) is null,"empty current visible set clears selection");
Check(ReferenceEquals(MobilePracticeTargetCycle.Next([c,a,b],null),a),"first selection uses stable ID order");
Check(ReferenceEquals(MobilePracticeTargetCycle.Next([c,a,b],a),b)&&ReferenceEquals(MobilePracticeTargetCycle.Next([c,a,b],c),a),"cycle advances then wraps current visible set");
Check(ReferenceEquals(MobilePracticeTargetCycle.Next([a],a),a),"single target stays selected; selection result contains no attack action");
Check(MobilePracticeTargetCycle.Next([Entry(1,current:false),Entry(2,alive:false),Entry(3,visible:false)],null) is null,"retired dead and offscreen or obstructed candidates excluded");
Check(ReferenceEquals(MobilePracticeTargetCycle.Next([a,b],a with{Creation=new object()}),a),"old creation cannot advance a respawned identity");
Check(ReferenceEquals(MobilePracticeTargetCycle.Next([a,b],a with{Life=new object()}),a),"old life identity cannot select through a death transition");
Check(ReferenceEquals(MobilePracticeTargetCycle.Next([Entry(0),b],c),b)&&ReferenceEquals(MobilePracticeTargetCycle.Next([b],a),b),"invalid zero ID and removed previous target are not retained");
Console.WriteLine($"FINALPASS {passed} pure cycle checks; no transport, attack, movement or rendered scene executed.");
