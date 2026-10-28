using System.Text.Json;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Setup(Fixture f){f.FinalType=14;f.TargetUid=0xabcdef01;f.M.U(0x1e8df68,0x80000);f.M.U(0x80000,0x81000);f.M.U(0x81018,0x90000);f.M.U(0x90010,0);f.M.U(0x90040,0);for(int i=0;i<8;i++)f.M.I(0x90128+(ulong)i*4,-1);f.M.U(0x12d9e8,0xb0000);f.M.I(0xb0008,3);f.M.U(0xb0000,0xb1000);f.M.U(0xb1008,0x8000);f.M.U(0xb1010,0xa000);f.M.I(0x8008,unchecked((int)f.TargetUid));f.M.I(0xa008,unchecked((int)f.TargetUid));f.M.I(0x9380,99);f.M.I(0xb380,100);}
void List(Fixture f,ulong header,ulong node,int index){f.M.U(header+8,node);f.M.U(node+8,0xa2000);f.M.U(0xa2008,0);f.M.I(node+0x18,index);}
void ReadyTarget(Fixture f){Setup(f);List(f,0x90008,0xa1000,1);f.M.U(0x1e8cfb0,0x110000);f.M.U(0x110010,0x120000);f.M.U(0x120010,0);f.M.U(0x120018,0);f.M.I(0x120020,99);f.M.Put(0x120068,0,1);f.M.Put(0x1100a4,14,1);f.M.I(0x8074,0);f.M.I(0x807c,0);f.M.I(0x8080,2);f.M.I(0x8084,3);f.M.I(0x808c,1024);f.M.I(0x8090,-1024);f.M.Put(0x8094,0,1);f.M.I(0x81028,1);f.M.I(0x90168,1000);f.M.I(0x9016c,2000);f.M.U(0x1e8c050,0xd0000);f.M.U(0xd0000,0xd1000);f.M.I(0xd1000,1024);f.M.I(0xd1004,2048);f.M.U(0x1e8a8b0,0xe0000);f.M.U(0xe0000,0xe1000);f.M.I(0xe1000,-1024);f.M.I(0xe1004,-2048);}
void Owner(Fixture f,ulong a){f.M.I(a+0x74,0);f.M.I(a+0x7c,0);f.M.I(a+0x80,-2);f.M.I(a+0x84,5);f.M.I(a+0x8c,2048);f.M.I(a+0x90,31744);}
void Ready(Fixture f){ReadyTarget(f);Owner(f,0x1000);Owner(f,0xa000);f.M.U(0x1118,0x1000);f.M.I(0xd1004,1024);f.M.I(0xe1004,0);}
void Test(string name,Action<Fixture> run){var f=new Fixture();Ready(f);try{run(f);}catch(Exception e){throw new Exception(name+" "+string.Join("|",f.M.Trace),e);}rows.Add(new{name,flags=f.ProbeFlags,trace=f.M.Trace.ToArray()});}
void Angle1(Fixture f){f.AngleSolve=(x,y,tx,ty)=>{Eq(x,938);Eq(y,2191);Eq(tx,969);Eq(ty,2191);return 1;};}
Test("explicit-angle-flag-near-probe-caller-nonzero",f=>{Angle1(f);f.FlagRead=(w,x,y)=>{Eq(w,0x81000UL);Eq(x,969);Eq(y,2191);return 0;};Eq(f.Run(3),1);Eq(f.ProbeFlags,1);Eq(f.QueryCount,3);});
Test("world-flag-rejection-before-near",f=>{Angle1(f);f.FlagRead=(w,x,y)=>1;Eq(f.Run(3),0);Eq(f.ProbeFlags,1);Eq(f.QueryCount,2);});
Test("explicit-away-angle-exhaustion-rejects",f=>{f.AngleSolve=(x,y,tx,ty)=>0;f.FlagRead=(w,x,y)=>0;Eq(f.Run(3),0);Eq(f.ProbeFlags,100);Eq(f.QueryCount,2);});
Test("member-owner-rebind-not-caller-assumption",f=>{Angle1(f);f.FlagRead=(w,x,y)=>0;int reads=0;f.M.AfterRead=e=>{if(e=="R8@1118=1000"&&++reads==1)f.M.U(0x1118,0xa000);};Eq(f.Run(3),1);Eq(f.M.Trace.Contains("Bind@a000"),true);Eq(f.M.Trace.Contains("R4@a090=7c00"),true);});
Test("dead-member-owner-fails-required-identity",f=>{f.C.Live=false;f.M.U(0x1118,0xa000);bool t=false;try{f.Run(3);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.ProbeAngles,0);});
Test("unmapped-member-owner-no-clone",f=>{f.M.U(0x1118,0xbeef);bool t=false;try{f.Run(3);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.M.Actors.ContainsKey(0xbeef),false);});
Test("missing-required-angle-stops",f=>{bool t=false;try{f.Run(3);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.ProbeFlags,0);Eq(f.ProbeAngles,1);});
Test("missing-required-world-flag-stops",f=>{Angle1(f);bool t=false;try{f.Run(3);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.ProbeFlags,1);Eq(f.QueryCount,2);});
Test("same-canonical-actor-position-image",f=>{Eq(ReferenceEquals(f.M.RequirePositionActor(0x1000),f.A),true);Eq(ReferenceEquals(f.M.RequirePositionActor(0x8000),f.B),true);Angle1(f);f.FlagRead=(w,x,y)=>0;Eq(f.Run(3),1);});
Test("template14-shortcircuits-probe",f=>{f.M.Put(0x120068,14,1);Eq(f.Run(3),0);Eq(f.ProbeAngles,0);Eq(f.ProbeFlags,0);Eq(f.M.Trace.Any(x=>x.StartsWith("R8@1118")),false);});
Test("fresh-world-index-after-angle-not-cached",f=>{f.AngleSolve=(x,y,tx,ty)=>{f.M.I(0x1074,-1);return 1;};f.FlagRead=(w,x,y)=>{Eq(w,0x80390UL);return 1;};Eq(f.Run(3),0);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=rows.Count,checks,requiredUnknownNativeFunctions=2,positiveCallerBranchUsesExplicitFixtures=true,probeNonzeroMeansMovementSuccess=false,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
