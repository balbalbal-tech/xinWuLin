using Jianxia2.SourceComponents;
int checks=0;
void Check(bool x){checks++;if(!x)throw new Exception($"check {checks}");}
int[] values=[0,1,-1,int.MinValue,int.MaxValue,0x12345678,unchecked((int)0x8001ffff)];
foreach(int a in values)foreach(int b in values){
 var owner=new Owner(a,b); NpcAttackCacheBinding.BindReached5ad8b8(owner);
 Check(owner.N[0x1814]==a>>16); Check(owner.N[0x1810]==(a&65535));
 Check(owner.N[0x180c]==b>>16); Check(owner.N[0x1824]==(b&65535));
 Check(string.Join(",",owner.Trace)=="T68,W1e,T68,W1f,R1f,N1814,R1e,N1810,T6c,W20,T6c,W21,R21,N180c,R20,N1824");
 NpcNonPlayerAttackRefresh.Run60877cNonKind5(owner);
 Check(owner.A[0x7c]==unchecked((a>>16)*100)/100);
 Check(owner.A[0x78]==(a&65535));Check(owner.A[0x84]==unchecked((b>>16)*100)/100);Check(owner.A[0x80]==(b&65535));
}
var changed=new Owner(0,0){Dynamic=true};NpcAttackCacheBinding.BindReached5ad8b8(changed);
Check(changed.N[0x1814]==-32768+7);Check(changed.N[0x1810]==1+7);
Check(changed.N[0x180c]==-32768+7);Check(changed.N[0x1824]==1+7);
var partial=new Owner(1,2){Fail=true};try{NpcAttackCacheBinding.BindReached5ad8b8(partial);throw new Exception("missing failure");}catch(InvalidOperationException){}
Check(partial.N.ContainsKey(0x1814));Check(!partial.N.ContainsKey(0x1810));Check(!partial.A.ContainsKey(0x20));
var fixture=new NpcTemplateRawTable(System.Text.Encoding.ASCII.GetBytes("h\n"+new string('\t',15)+"12;34\t56\n"),false);
var pair=NpcAttackTemplateSource.ReadReachedRow(fixture,1);Check(pair.Physical68==(34<<16)+12);Check(pair.Magic6c==56);
var bytes=File.ReadAllBytes("server-business/Online/CombatTestMap/Resources/npcs.original.txt");
Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant()=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47");
var table=new NpcTemplateRawTable(bytes,false);Check(table.RowCount==4953);
for(int row=1;row<table.RowCount;row++){
 var parsed=NpcAttackTemplateSource.ReadReachedRow(table,row);
 var real=new Owner(parsed.Physical68,parsed.Magic6c);
 NpcAttackCacheBinding.BindReached5ad8b8(real);NpcNonPlayerAttackRefresh.Run60877cNonKind5(real);
 Check(real.A[0x7c]==unchecked((parsed.Physical68>>16)*100)/100);
 Check(real.A[0x78]==(parsed.Physical68&65535));
 Check(real.A[0x84]==unchecked((parsed.Magic6c>>16)*100)/100);
 Check(real.A[0x80]==(parsed.Magic6c&65535));
}
Console.WriteLine($"PASS {checks} checks");
class Owner(int physical,int magic):INpcAttackCacheBinding,INonPlayerAttackOwner,INonPlayerAttackNpc{
 public Dictionary<int,int>N=new(){{0x15c,0}},A=new();public List<string>Trace=new();public bool Dynamic,Fail;int reads;
 public int ReadTemplateDword(int o){Trace.Add($"T{o:x}");return Dynamic?(++reads%2==1?1:int.MinValue):(o==0x68?physical:magic);}
 public void WriteAttribute(int i,int v,int m){if(m!=0)throw new Exception();Trace.Add($"W{i:x}");A[i]=v;}
 public int ReadAttribute(int i){Trace.Add($"R{i:x}");if(Fail&&i==0x1e)throw new InvalidOperationException();return A[i]+(Dynamic?7:0);}
 public void WriteNpcDword(int o,int v){Trace.Add($"N{o:x}");N[o]=v;}
 public INonPlayerAttackNpc ResolveNpcA90()=>this;
 int INonPlayerAttackNpc.ReadDword(int o)=>N[o];
 public int ReadDword(int o)=>A.GetValueOrDefault(o);
 public void WriteDword(int o,int v)=>A[o]=v;
}
