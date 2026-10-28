using System.Text.Json;
int checks=0;var rows=new List<object>();
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Setup(Fixture f){f.FinalType=14;f.TargetUid=0xabcdef01;f.M.U(0x1e8df68,0x80000);f.M.U(0x80000,0x81000);f.M.U(0x81018,0x90000);f.M.U(0x90010,0);f.M.U(0x90040,0);for(int i=0;i<8;i++)f.M.I(0x90128+(ulong)i*4,-1);f.M.U(0x12d9e8,0xb0000);f.M.I(0xb0008,3);f.M.U(0xb0000,0xb1000);f.M.U(0xb1008,0x8000);f.M.U(0xb1010,0xa000);f.M.I(0x8008,unchecked((int)f.TargetUid));f.M.I(0xa008,unchecked((int)f.TargetUid));f.M.I(0x9380,99);f.M.I(0xb380,100);}
void List(Fixture f,ulong header,ulong node,int index){f.M.U(header+8,node);f.M.U(node+8,0xa2000);f.M.U(0xa2008,0);f.M.I(node+0x18,index);}
void Ready(Fixture f){Setup(f);List(f,0x90008,0xa1000,1);f.TemplateLookup=id=>{Eq(id,99);return new TemplateByte(0);};f.M.I(0x8074,0);f.M.I(0x807c,0);f.M.I(0x8080,2);f.M.I(0x8084,3);f.M.I(0x808c,1024);f.M.I(0x8090,-1024);f.M.Put(0x8094,0,1);f.M.I(0x81028,1);f.M.I(0x90168,1000);f.M.I(0x9016c,2000);f.M.U(0x1e8c050,0xd0000);f.M.U(0xd0000,0xd1000);f.M.I(0xd1000,1024);f.M.I(0xd1004,2048);f.M.U(0x1e8a8b0,0xe0000);f.M.U(0xe0000,0xe1000);f.M.I(0xe1000,-1024);f.M.I(0xe1004,-2048);}
void Test(string name,Action<Fixture> run){var f=new Fixture();Ready(f);try{run(f);}catch(Exception e){throw new Exception(name+" "+string.Join("|",f.M.Trace),e);}rows.Add(new{name,trace=f.M.Trace.ToArray()});}
void RejectAt(Fixture f,int ex,int ey){f.Navigation=(a,o,x,y,one)=>{Eq(ReferenceEquals(a,f.A),true);Eq(o,0x118);Eq(one,1);Eq(x,ex);Eq(y,ey);return 0;};Eq(f.Run(3),0);}
Test("real-position-table-offset-to-required-navigation",f=>RejectAt(f,969,2191));
Test("direction-signed-byte-negative-reject-values",f=>{f.M.Put(0x8094,255,1);RejectAt(f,1066,2096);Eq(f.M.Trace.Any(x=>x.StartsWith("R4@d100")),false);});
Test("direction64-out-of-range",f=>{f.M.Put(0x8094,64,1);RejectAt(f,1066,2096);});
Test("fresh-y-direction-after-x-byte-read",f=>{f.M.AfterRead=e=>{if(e=="R1@8094=0")f.M.Put(0x8094,1,1);};RejectAt(f,969,2287);});
Test("fresh-y-table-pointer",f=>{f.M.I(0xf1000,-3072);f.M.AfterRead=e=>{if(e=="R4@d1000=400")f.M.U(0xe0000,0xf1000);};RejectAt(f,969,2383);});
Test("direction-arithmetic-wrap-before-shift",f=>{f.M.I(0xd1000,int.MaxValue);f.M.I(0xe1000,int.MinValue);RejectAt(f,1066,2095);});
Test("negative-target-region-zero-position",f=>{f.M.I(0x807c,-1);RejectAt(f,-96,96);Eq(f.M.Trace.Any(x=>x.StartsWith("R4@81028")),false);});
Test("region-capacity-equality-zero-position",f=>{f.M.I(0x81028,0);RejectAt(f,-96,96);Eq(f.M.Trace.Any(x=>x.StartsWith("R4@90168")),false);});
Test("fresh-origin-y-regionbase",f=>{f.M.I(0xf016c,5000);f.M.AfterRead=e=>{if(e=="R4@90168=3e8")f.M.U(0x81018,0xf0000);};RejectAt(f,969,5191);});
Test("required-navigation-missing-fails-not-success",f=>{bool t=false;try{f.Run(3);}catch(InvalidOperationException){t=true;}Eq(t,true);Eq(f.M.Trace.Contains("Navigate(280,969,2191,1)"),true);});
Test("position-views-identical-to-uid-views",f=>{var uid=f.Uid.ReadWorldTable641436();var pos=f.Uid.PositionWorlds();Eq(ReferenceEquals(uid,pos),true);var uw=uid.AtByteOffset(0);var pw=pos.AtByteOffset(0);Eq(ReferenceEquals(uw,pw),true);var ur=uw.ReadRegions18();var pr=pw!.ReadRegions18();Eq(ReferenceEquals(ur,pr),true);Eq(ReferenceEquals(ur.AtByteOffset(0),pr.AtByteOffset(0)),true);RejectAt(f,969,2191);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=rows.Count,checks,originalDirectionTableContentsProvided=false,templateLookupStillRequired=true,navigationStillRequired=true,navigationSuccessInvented=false,originalExecuted=false,productionAdapterProvided=false,rows},new JsonSerializerOptions{WriteIndented=true}));
