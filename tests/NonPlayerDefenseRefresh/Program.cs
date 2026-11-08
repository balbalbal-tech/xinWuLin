using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int Scale(int a,int b){long full=(long)a*unchecked(b+100);int low=unchecked((int)full);long high=((long)low*0x51eb851f)>>32;return (int)((high>>5)-(low>>31));}
for(int packed=0;packed<=65535;packed++){
 int[] input=new int[0x2c4/4];input[0x9b]=6;input[0x74/4]=17;input[0x70/4]=-19;
 var o=new NonPlayerDefenseRefresh(input);o.RefreshReachedNonPlayer(new(4,100,-20,(ushort)packed));
 Check(o.ReadAttribute(0x6c/4)==0&&o.ReadAttribute(0x68/4)==81);
 int high=(packed>>8)>=128?(packed>>8)-256:packed>>8;
 Check(o.ReadAttribute(0x278/4)==high&&o.ReadAttribute(0x274/4)==(packed&255));Check(o.ReadAttribute(0x9b)==6);
}
foreach(int v in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int percent in new[]{int.MinValue,-101,-100,-99,0,int.MaxValue})foreach(int state in new[]{-1,191,192,255,256}){
 int[] a=Enumerable.Repeat(v,0x2c4/4).ToArray();a[0x2a0/4]=state;a[0x1ec/4]=a[0x1e8/4]=a[0x1e4/4]=a[0x1e0/4]=percent;
 var o=new NonPlayerDefenseRefresh(a);o.RefreshReachedNonPlayer(new(-1,int.MaxValue,short.MinValue,0xff80));
 int reduction=(state>>6)==3?v:0;
 Check(o.ReadAttribute(0x6c/4)==Math.Max(0,Scale(unchecked(short.MinValue+v),percent)));
 Check(o.ReadAttribute(0x68/4)==Math.Max(0,Scale(unchecked(int.MaxValue+v),percent)));
 Check(o.ReadAttribute(0x278/4)==Scale(unchecked(-1+v-reduction),percent));Check(o.ReadAttribute(0x274/4)==Scale(unchecked(128+v-reduction),percent));
 for(int i=0;i<a.Length;i++)if(i!=0x6c/4&&i!=0x68/4&&i!=0x278/4&&i!=0x274/4)Check(o.ReadAttribute(i)==a[i]);
}
var holder=new NonPlayerDefenseRefresh(new int[0x2c4/4]);bool blocked=false;try{holder.RefreshReachedNonPlayer(new(5,1,2,3));}catch(NotSupportedException){blocked=true;}Check(blocked&&holder.CopyAttributes().All(x=>x==0));
int[] attrs=new int[0x2c4/4];attrs[0x9b]=6;var target=new NonPlayerDefenseRefresh(attrs);target.RefreshReachedNonPlayer(new(4,1,2,3));var absorber=new DamageAbsorption(target.ReadAttribute(0x9b),255,0,0);Check(absorber.ApplyReachedPostScale(10,100,7).Amount==107);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,nonPlayerRefreshPreservesDefenseSeries=true,npcAndAttributesSynthetic=true,hostIntegrated=false}));
