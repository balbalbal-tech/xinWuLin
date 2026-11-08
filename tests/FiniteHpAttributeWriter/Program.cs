using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int[] hp=[int.MinValue,int.MinValue+1,-100,-1,0,1,100,int.MaxValue];int[] amounts=[1,2,100,101,int.MaxValue];
foreach(int before in hp)foreach(int amount in amounts){var w=new FiniteHpAttributeWriter(new(before,0,0,0,0,0,0));long sum=(long)before-amount;int expected=(int)Math.Max(int.MinValue,sum);if(expected>0){bool blocked=false;try{w.ConsumeReachedHpBucket(amount);}catch(NotSupportedException){blocked=true;}Check(blocked&&w.Hp2==before);}else{var r=w.ConsumeReachedHpBucket(amount);Check(r==new HpBucketWrite(true,before,expected,1));Check(w.Hp2==expected);}}
var baseline=new HpAttributeObservation(100,0,0,0,0,0,0);
foreach(var blockedInput in new[]{baseline with{AttributeA8=192},baseline with{Attribute188=1},baseline with{Attribute189=-1},baseline with{Attribute117=1},baseline with{Attribute118=1},baseline with{Root1104=1}}){var w=new FiniteHpAttributeWriter(blockedInput);bool blocked=false;try{w.ConsumeReachedHpBucket(101);}catch(NotSupportedException){blocked=true;}Check(blocked&&w.Hp2==100);}
var exact=new FiniteHpAttributeWriter(baseline);Check(exact.ConsumeReachedHpBucket(100).After==0);Check(exact.ConsumeReachedHpBucket(7).After==-7);
foreach(int ignored in new[]{int.MinValue,-1,0}){var w=new FiniteHpAttributeWriter(baseline with{Root1104=1});Check(!w.ConsumeReachedHpBucket(ignored).Written&&w.Hp2==100);}
var negatives=new FiniteHpAttributeWriter(baseline with{Attribute117=-1,Attribute118=-1});Check(negatives.ConsumeReachedHpBucket(101).After==-1);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,heldHpChanged=true,inputObservationsSynthetic=true,completeDamageChain=false,hostIntegrated=false}));
