using System.Text.Json;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Setup(Fixture f){f.FinalType=14;f.TargetUid=0xabcdef01;f.M.U(0x1e8df68,0x80000);f.M.U(0x80000,0x81000);f.M.U(0x81018,0x90000);f.M.U(0x90010,0);f.M.U(0x90040,0);for(int i=0;i<8;i++)f.M.I(0x90128+(ulong)i*4,-1);f.M.U(0x12d9e8,0xb0000);f.M.I(0xb0008,3);f.M.U(0xb0000,0xb1000);f.M.U(0xb1008,0x8000);f.M.U(0xb1010,0xa000);f.M.I(0x8008,unchecked((int)f.TargetUid));f.M.I(0xa008,unchecked((int)f.TargetUid));f.M.I(0x9380,99);f.M.I(0xb380,100);}
void List(Fixture f,ulong header,ulong node,int index){f.M.U(header+8,node);f.M.U(node+8,0xa2000);f.M.U(0xa2008,0);f.M.I(node+0x18,index);}
void Ready(Fixture f){Setup(f);List(f,0x90008,0xa1000,1);f.M.U(0x1e8cfb0,0x110000);f.M.U(0x110010,0x120000);f.M.U(0x120010,0);f.M.U(0x120018,0);f.M.I(0x120020,99);f.M.Put(0x120068,0,1);f.M.Put(0x1100a4,14,1);f.M.I(0x8074,0);f.M.I(0x807c,0);f.M.I(0x8080,2);f.M.I(0x8084,3);f.M.I(0x808c,1024);f.M.I(0x8090,-1024);f.M.Put(0x8094,0,1);f.M.I(0x81028,1);f.M.I(0x90168,1000);f.M.I(0x9016c,2000);f.M.U(0x1e8c050,0xd0000);f.M.U(0xd0000,0xd1000);f.M.I(0xd1000,1024);f.M.I(0xd1004,2048);f.M.U(0x1e8a8b0,0xe0000);f.M.U(0xe0000,0xe1000);f.M.I(0xe1000,-1024);f.M.I(0xe1004,-2048);}
void Test(string name,Action<Fixture> run){var f=new Fixture();Ready(f);try{run(f);}catch(Exception e){throw new Exception(name+" "+string.Join("|",f.M.Trace),e);}rows.Add(new{name,trace=f.M.Trace.ToArray()});}
void RejectAt(Fixture f,int ex,int ey){f.Navigation=(a,o,x,y,one)=>{Eq(ReferenceEquals(a,f.A),true);Eq(o,0x118);Eq(one,1);Eq(x,ex);Eq(y,ey);return 0;};Eq(f.Run(3),0);}
Test("actual-inline-template14-rejects",f=>{f.M.Put(0x120068,14,1);Eq(f.Run(3),0);Eq(f.M.Trace.Contains("R1@120068=e"),true);Eq(f.M.Trace.Any(x=>x.StartsWith("R4@8090")),false);});
Test("actual-inline-template0-to-navigation-required",f=>RejectAt(f,969,2191));
Test("miss-real-fallback14-rejects",f=>{f.M.I(0x9380,100);Eq(f.Run(3),0);Eq(f.M.Trace.Contains("R1@1100a4=e"),true);Eq(f.M.Trace.Any(x=>x.StartsWith("R1@120068")),false);});
Test("miss-real-fallback0-to-navigation-required",f=>{f.M.I(0x9380,100);f.M.Put(0x1100a4,0,1);RejectAt(f,969,2191);});
Test("unsigned-template-negative-bit-id",f=>{f.M.I(0x9380,-1);f.M.I(0x120020,-1);f.M.Put(0x120068,14,1);Eq(f.Run(3),0);Eq(f.M.Trace.Contains("TemplateLookup-1"),true);Eq(f.M.Trace.Contains("R1@120068=e"),true);});
Test("fresh-template-byte-after-find",f=>{int n=0;f.M.AfterRead=e=>{if(e=="R4@120020=63"&&++n==2)f.M.Put(0x120068,14,1);};Eq(f.Run(3),0);Eq(n,2);Eq(f.M.Trace.Any(x=>x.StartsWith("Navigate")),false);});
Test("fresh-template-root-after-id-read",f=>{f.M.U(0x130010,0);f.M.Put(0x1300a4,14,1);f.M.AfterRead=e=>{if(e=="R4@9380=63")f.M.U(0x1e8cfb0,0x130000);};Eq(f.Run(3),0);Eq(f.M.Trace.Contains("R1@1300a4=e"),true);});
Test("inline-template-not-pointer-indirection",f=>{f.M.Put(0x120068,14,1);Eq(f.Run(3),0);Eq(f.M.Trace.Any(x=>x.StartsWith("R8@120024")),false);});
Test("missing-fallback-byte-no-default",f=>{f.M.I(0x9380,100);f.M.Bytes.Remove(0x1100a4);bool t=false;try{f.Run(3);}catch(KeyNotFoundException){t=true;}Eq(t,true);});
Test("all-lookup-algorithms-no-navigation-default",f=>{bool t=false;try{f.Run(3);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.M.Trace.Contains("Navigate(280,969,2191,1)"),true);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=rows.Count,checks,unknownTemplateLookupCallbacks=0,navigationStillRequired=true,navigationSuccessInvented=false,actualOriginalTableContentsProvided=false,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
