using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
using var data=JsonDocument.Parse(File.ReadAllText(args[0]));int actualRows=0;
foreach(var row in data.RootElement.GetProperty("rows").EnumerateArray()){
 int source=row.GetProperty("column3").GetInt32();byte field=NonPlayerDefenseRefresh.DefendSeriesByteFromReachedColumn3(source);int baseline=unchecked((sbyte)field);actualRows++;
 int[] attrs=new int[0x2c4/4];attrs[0x9b]=baseline;var owner=new NonPlayerDefenseRefresh(attrs);
 var write=owner.WriteReachedDefendSeries(6,0,field);Check(write.RefreshRequired&&owner.ReadAttribute(0x9b)==6);
 // Explicitly reached AFTER the intervening lookup, not an implementation of that lookup.
 owner.RefreshReachedNonPlayer(new(4,100,20,0x0102));Check(owner.ReadAttribute(0x9b)==6);
 var undo=owner.WriteReachedDefendSeries(6,1,field);Check(undo.RefreshRequired&&owner.ReadAttribute(0x9b)==baseline);
}
for(int b=0;b<256;b++)foreach(int current in new[]{-128,0,6,127})foreach(int incoming in new[]{int.MinValue,-1,0,6,7,int.MaxValue})foreach(int mode in new[]{-1,0,1}){
 int[] attrs=new int[0x2c4/4];attrs[0x9b]=current;var owner=new NonPlayerDefenseRefresh(attrs);int d=unchecked((sbyte)b),n=incoming==7?0:incoming;
 bool wrote=mode!=0||(current==d&&n!=d);int expected=wrote?(mode!=0?d:n):current;
 Check(owner.WriteReachedDefendSeries(incoming,mode,(byte)b)==new DefendSeriesWrite(wrote,current,expected,true));
}
foreach(int n in new[]{int.MinValue,-257,-256,-129,-128,-1,0,127,128,255,256,int.MaxValue})Check(NonPlayerDefenseRefresh.DefendSeriesByteFromReachedColumn3(n)==unchecked((byte)n));
Console.WriteLine(JsonSerializer.Serialize(new{checks,actualRows,passed=true,sourceTableReal=true,npcAndLookupObservationSynthetic=true,fullChangeDefendSeries=false,hostIntegrated=false}));
