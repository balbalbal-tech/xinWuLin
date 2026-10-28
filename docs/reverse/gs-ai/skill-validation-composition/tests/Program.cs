using System.Text.Json;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Test(string name,Action<Fixture> run){var f=new Fixture();try{run(f);}catch(Exception e){throw new Exception(name+" "+string.Join("|",f.M.Trace),e);}rows.Add(new{name,trace=f.M.Trace.ToArray()});}
Test("type20-selected-reject-after-actual14",f=>{f.M.I(0x40024,14);f.FinalType=20;Eq(f.Run(3),0);Eq(f.QueryCount,2);Eq(f.Invoked,null);});
Test("type20-attribute-gate-no-actual-query",f=>{f.M.I(0x1460,2);f.FinalType=20;Eq(f.Run(3),0);Eq(f.QueryCount,1);Eq(f.M.Trace.Any(x=>x=="R4@40024=e"),false);});
Test("actual-signed-short-missing-map-key",f=>{f.M.Put(0x2388,0xffff,2);Eq(f.Run(3),1);Eq(f.QueryCount,3);});
Test("selected-type14-explicit-required-region-result",f=>{f.FinalType=14;f.M.I(0x1074,2);f.M.I(0x107c,3);f.RegionLookup=(w,r,uid)=>{Eq(w,2);Eq(r,3);Eq(uid,0);return 0;};Eq(f.Run(3),0);Eq(f.QueryCount,2);Eq(f.Invoked,null);});
Test("type50-shared-backing-resolve-invoke",f=>{f.M.I(0x1138,0x200);f.FinalType=50;f.OnInvoke=a=>{Eq(ReferenceEquals(a,f.B),true);a.WriteI32(0x2fc,-19);};Eq(f.Run(3),0);Eq(f.QueryCount,3);Eq(f.Sent,-19);});
Test("type50-no-related-flag-no-effect",f=>{f.FinalType=50;Eq(f.Run(3),0);Eq(f.Invoked,null);Eq(f.Sent,null);});
Test("fresh-same-selected-type50-to0",f=>{f.M.I(0x40024,14);f.FinalType=50;f.OnQuery=n=>{if(n==3)f.FinalType=0;};Eq(f.Run(3),1);Eq(f.QueryCount,4);Eq(f.Invoked,null);});
Test("fresh-final-selected-type-becomes50",f=>{f.M.I(0x1138,0x200);f.OnQuery=n=>{if(n==3)f.FinalType=50;};Eq(f.Run(3),0);Eq(f.QueryCount,3);Eq(f.Sent,3);});
Test("new-manager-root-between-queries",f=>{
 f.M.U(0x50118,0x60000);f.M.U(0x60010,0);f.M.U(0x60018,0);f.M.I(0x60020,13);f.M.I(0x60024,0);f.M.U(0x500c8,0x70000);f.M.I(0x70024,20);
 f.M.I(0x40024,14);f.OnQuery=n=>{if(n==1)f.M.U(0x1e8d920,0x50000);};
 Eq(f.Run(3),0);Eq(f.QueryCount,2);Eq(f.M.Trace.Contains("R8@1e8d920=50000"),true);
});
Test("manager-captured-before-query-hook",f=>{f.OnQuery=n=>{if(n==1)f.M.U(0x1e8d920,0xdead);};bool fail=false;try{f.Run(3);}catch(KeyNotFoundException){fail=true;}Eq(fail,true);Eq(f.M.Trace.Contains("R4@40024=0"),true);Eq(f.QueryCount,2);});
Test("type-slot-mutates-before-array-read",f=>{f.M.AfterRead=e=>{if(e=="R4@31024=1")f.M.I(0x40070,50);};Eq(f.Run(3),0);Eq(f.QueryCount,3);});
Test("missing-selected-key-no-assumed-type",f=>{f.M.U(0x30018,0);f.FinalType=50;Eq(f.Run(3),1);Eq(f.QueryCount,3);Eq(f.Invoked,null);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=rows.Count,checks,unknownClassificationCallbacks=0,remainingRequiredRegionNavigationEffectBoundaries=true,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
