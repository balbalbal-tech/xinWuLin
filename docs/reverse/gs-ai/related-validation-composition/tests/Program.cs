using System.Text.Json;
int checks=0;var rows=new List<object>();
void Eq<T>(T actual,T expected){checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{actual}!={expected}");}
void Before(Fixture f,string a,string b){checks++;if(f.M.Trace.IndexOf(a)<0||f.M.Trace.IndexOf(b)<=f.M.Trace.IndexOf(a))throw new Exception($"order {a} before {b}");}
void Test(string name,Action<Fixture> action){var f=new Fixture();try{action(f);}catch(Exception e){throw new Exception(name+" TRACE "+string.Join("|",f.M.Trace),e);}rows.Add(new{name,trace=f.M.Trace.ToArray()});}
void Throws(Action a){bool thrown=false;try{a();}catch(InvalidOperationException){thrown=true;}Eq(thrown,true);}
Test("masked-notify-canonical-same-backing",f=>{
 f.M.I(0x1138,0x200);f.M.Put(0x2360,1,1);
 f.OnNotify=a=>{Eq(ReferenceEquals(a,f.B),true);a.WriteI32(0x2fc,17);};
 Eq(f.Run(14),0);Eq(f.M.ReadI32(0x82fc),17);Eq(ReferenceEquals(f.Notified,f.B),true);
 Before(f,"R4@113c=0","R8@1e8e4c8=3000");Before(f,"Bind@8000","Message");Before(f,"Message","Notify");
});
Test("masked-outerflag-clear-no-resolve",f=>{f.M.Put(0x2360,1,1);Eq(f.Run(14),0);Eq(f.M.Trace.Contains("Resolve"),false);});
Test("masked-innerflag-changes-before-callee",f=>{
 f.M.I(0x1138,0x200);f.M.Put(0x2360,1,1);
 f.M.AfterRead=e=>{if(e=="R4@1138=200")f.M.I(0x1138,0);};
 Eq(f.Run(14),0);Eq(f.Notified,null);Eq(f.M.Trace.Contains("Resolve"),true);Eq(f.M.Trace.Any(x=>x.StartsWith("R8@1e8e4c8")),false);
});
Test("common-relatedflag-reject",f=>{f.M.I(0x1138,0x200);f.M.I(0x8f20c,0x1000);Eq(f.Run(1),0);Eq(f.M.Trace.Any(x=>x.StartsWith("R4@1460")),false);Before(f,"Bind@8000","R4@8f20c=1000");});
Test("common-relatedflag-other-continues",f=>{f.M.I(0x1138,0x200);f.M.I(0x8f20c,0x2000);Eq(f.Run(1),1);});
Test("common-negative-index-roots-before-reject",f=>{f.M.I(0x1138,0x200);f.M.I(0x113c,-1);Eq(f.Run(1),1);Eq(f.M.Trace.Contains("R8@12d9e0=4000"),true);Eq(f.M.Trace.Any(x=>x.StartsWith("R4@4008")),false);});
Test("common-null-slot",f=>{f.M.I(0x1138,0x200);f.M.U(0x5000,0);Eq(f.Run(1),1);Eq(f.M.Trace.Any(x=>x.StartsWith("Bind@")),false);});
Test("type50-callee-always-checks-flag",f=>{f.FinalType=50;Eq(f.Run(3),0);Eq(f.M.Trace.Contains("Resolve"),true);Eq(f.Invoked,null);Eq(f.M.Trace.Count(x=>x=="R4@1138=0"),2);});
Test("type50-invoke-mutation-fresh-index",f=>{
 f.M.I(0x1138,0x200);f.FinalType=50;
 f.OnInvoke=a=>{Eq(ReferenceEquals(a,f.B),true);a.WriteI32(0x2fc,-9);};
 Eq(f.Run(3),0);Eq(f.Sent,-9);Eq(f.M.ReadI32(0x82fc),-9);Eq(f.M.Trace.Count(x=>x=="Resolve"),2);
 Before(f,"Invoke","R4@82fc=fffffff7");Before(f,"R4@82fc=fffffff7","SenderRoot");Before(f,"SenderRoot","Send-9");
});
Test("type50-new-slot-between-two-resolves",f=>{
 f.M.I(0x1138,0x200);f.FinalType=50;f.OnQuery=n=>{if(n==3)f.M.I(0x113c,1);};
 Eq(f.Run(3),0);Eq(ReferenceEquals(f.Invoked,f.C),true);Eq(f.Sent,9);Before(f,"Bind@8000","Query3");Before(f,"Query3","Bind@a000");
});
Test("type50-new-root-between-two-resolves",f=>{
 f.M.I(0x1138,0x200);f.FinalType=50;f.M.U(0x12f9e0,0x6000);f.M.I(0x6008,1);f.M.U(0x6000,0x7000);f.M.U(0x7000,0xa000);
 f.OnQuery=n=>{if(n==3)f.M.U(0x1e8e4c8,0x5000);};
 Eq(f.Run(3),0);Eq(ReferenceEquals(f.Invoked,f.C),true);Eq(f.Sent,9);Before(f,"R8@1e8e4c8=3000","R8@1e8e4c8=5000");
});
Test("type50-negative-related-index-no-effect",f=>{f.M.I(0x1138,0x200);f.M.I(0x82fc,-1);f.FinalType=50;Eq(f.Run(3),0);Eq(f.Invoked,null);Eq(f.Sent,null);});
Test("type50-new-flag-after-common-zero",f=>{f.FinalType=50;f.OnQuery=n=>{if(n==3)f.M.I(0x1138,0x200);};Eq(f.Run(3),0);Eq(ReferenceEquals(f.Invoked,f.B),true);Eq(f.Sent,3);});
Test("stale-source-view-rejected",f=>{f.A.Live=false;Throws(()=>f.Adapter.Resolve5FFB94(f.A));Eq(f.M.Trace.Count,0);});
Test("unmapped-related-address-not-new-object",f=>{f.M.I(0x1138,0x200);f.M.U(0x5000,0xbeef);Throws(()=>f.Adapter.Resolve5FFB94(f.A));Eq(f.M.Actors.ContainsKey(0xbeef),false);});
Test("dead-related-not-default-null",f=>{f.M.I(0x1138,0x200);f.B.Live=false;Throws(()=>f.Adapter.Resolve5FFB94(f.A));});
Test("same-address-different-view-rejected",f=>{var impostor=new Actor(f.M,f.A.Address);Throws(()=>f.Adapter.Resolve5FFB94(impostor));Eq(f.M.Trace.Count,0);});
Test("same-address-different-backing-rejected",f=>{var other=new Backing();var impostor=other.Add(f.A.Address);Throws(()=>f.Adapter.Resolve5FFB94(impostor));Eq(f.M.Trace.Count,0);});
Test("type50-cleared-flags-not-cached",f=>{f.M.I(0x1138,0x200);f.FinalType=50;f.OnQuery=n=>{if(n==3)f.M.I(0x1138,0);};Eq(f.Run(3),0);Eq(f.Invoked,null);Eq(f.M.Trace.Count(x=>x=="Resolve"),2);Eq(f.M.Trace.Count(x=>x.StartsWith("R8@1e8e4c8")),1);});
Test("root-rebound-during-index-read",f=>{
 f.M.I(0x1138,0x200);f.M.U(0x12f9e0,0x6000);f.M.I(0x6008,1);f.M.U(0x6000,0x7000);f.M.U(0x7000,0xa000);f.M.I(0x9120c,0x1000);
 f.M.AfterRead=e=>{if(e=="R4@113c=0")f.M.U(0x1e8e4c8,0x5000);};Eq(f.Run(1),0);Before(f,"R4@113c=0","R8@1e8e4c8=5000");Before(f,"Bind@a000","R4@9120c=1000");
});
Test("related-flags-change-before-view-read",f=>{f.M.I(0x1138,0x200);f.M.AfterRead=e=>{if(e=="R8@5000=8000")f.B.WriteI32(0x8720c,0x1000);};Eq(f.Run(1),0);Eq(f.B.ReadI32(0x8720c),0x1000);});
Test("dead-related-after-pointer-read-required-boundary",f=>{f.M.I(0x1138,0x200);f.M.AfterRead=e=>{if(e=="R8@5000=8000")f.B.Live=false;};Throws(()=>f.Run(1));Eq(f.Notified,null);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=rows.Count,checks,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
