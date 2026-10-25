using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
GsTaskNativeItemRecord Row(int id,int location,byte genre,short stack)=>new(id,location,new(genre,2,300,stack,100));
var rows=new[]{Row(1,2,0,30),Row(2,2,0,-1),Row(3,1,0,99),Row(4,3,0,99),Row(5,0,0,99),Row(6,4,0,99),Row(7,2,1,4),Row(8,2,1,6),new GsTaskNativeItemRecord(9,2,null)};
var gear=GsTaskItemAvailability.CountDefault(0,2,300,rows,true);Check(gear.Count==2);Check(gear.Meets(2)==true&&gear.Meets(3)==false);
Check(GsTaskItemAvailability.CountDefault(1,2,300,rows,true).Count==10);
for(int location=0;location<=30;location++)Check(GsTaskItemAvailability.CountDefault(1,2,300,new[]{Row(1,location,1,7)},true).Count==(location==2?7:0));
foreach(short stack in new[]{short.MinValue,(short)-1,(short)0,(short)1,short.MaxValue})
{Check(GsTaskItemAvailability.CountDefault(1,2,300,new[]{Row(1,2,1,stack)},true).Count==stack);Check(GsTaskItemAvailability.CountDefault(0,2,300,new[]{Row(1,2,0,stack)},true).Count==1);}
foreach(int key in new[]{int.MinValue,-1,256,int.MaxValue})Check(GsTaskItemAvailability.CountDefault(key,2,300,rows,true).Count==0);
Check(GsTaskItemAvailability.CountDefault(0,258,300,rows,true).Count==0);Check(GsTaskItemAvailability.CountDefault(0,2,65836,rows,true).Count==0);
Check(GsTaskItemAvailability.CountDefault(0,2,300,rows,false).Meets(0) is null);
Check(GsTaskItemAvailability.CountDefault(0,2,300,Array.Empty<GsTaskNativeItemRecord>(),true).Count==0);
Check(GsTaskItemAvailability.CountDefault(0,2,300,new[]{rows[0],rows[0]},true).Count is null);
Check(GsTaskItemAvailability.CountDefault(0,2,300,new[]{Row(0,2,0,1)},true).Count is null);
Check(GsTaskItemAvailability.CountDefault(0,2,300,Enumerable.Range(1,4097).Select(i=>Row(i,2,0,1)).ToArray(),true).Count is null);
Check(GsTaskItemAvailability.CountDefault(0,2,300,Enumerable.Range(1,4096).Select(i=>Row(i,2,0,1)).ToArray(),true).Count==4096);
// Both calls are read-only; no inventory/equipment or original callback runs.
Check(GsTaskItemAvailability.CountDefault(1,2,300,rows,true).Count==10);Check(rows[6].ResolvedItem!.Stack==4);
Console.WriteLine(JsonSerializer.Serialize(new{checks,gameplayExecuted=false,consumptionImplemented=false}));
