using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
FiniteHpAttributeWriter Hp(int hp)=>new(new(hp,0,0,0,0,0,0));
foreach(int hp in new[]{int.MinValue,-1,0,1,100,int.MaxValue})foreach(long amount in new[]{long.MinValue,(long)int.MinValue-1,-1L,0,1,100,(long)int.MaxValue+1,long.MaxValue})foreach(int index in new[]{10,11}){
 var target=Hp(hp);var b=new LifeDamageBucket(target,7,int.MaxValue,42);var r=b.StageReachedLifeTail(index,amount,1234);long capped=Math.Min(hp,amount);
 Check(r==new LifeBucketStage(capped,unchecked((int)capped),unchecked(int.MaxValue+(int)capped),1234));Check(target.Hp2==hp);
}
var held=Hp(100);var bucket=new LifeDamageBucket(held,0,0,0);
bucket.StageReachedLifeTail(10,30,2000);bucket.StageReachedLifeTail(10,120,4000);
Check(bucket.Bucket==100&&bucket.Total==130&&bucket.Target1248==4000);
Check(bucket.ApplyReachedHpWriter()==new HpBucketWrite(true,100,0,1));Check(held.Hp2==0);
bool blocked=false;try{bucket.ApplyReachedHpWriter();}catch(InvalidOperationException){blocked=true;}Check(blocked&&held.Hp2==0);
var partial=Hp(100);var p=new LifeDamageBucket(partial,0,0,0);p.StageReachedLifeTail(10,30,5000);blocked=false;try{p.ApplyReachedHpWriter();}catch(NotSupportedException){blocked=true;}Check(blocked&&partial.Hp2==100&&p.Bucket==30);blocked=false;try{p.ApplyReachedHpWriter();}catch(InvalidOperationException){blocked=true;}Check(blocked);
var negative=Hp(100);var n=new LifeDamageBucket(negative,0,0,0);n.StageReachedLifeTail(10,-7,88);Check(!n.ApplyReachedHpWriter().Written&&negative.Hp2==100);
var wrong=new LifeDamageBucket(Hp(100),9,10,11);blocked=false;try{wrong.StageReachedLifeTail(12,3,4);}catch(NotSupportedException){blocked=true;}Check(blocked&&wrong.Bucket==9&&wrong.Total==10&&wrong.Target1248==11);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,heldTailToHpWrite=true,processedAmountsSynthetic=true,factorToBucketClosed=false,hostIntegrated=false}));
