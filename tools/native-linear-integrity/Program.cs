using Jianxia2.BusinessHost.ActiveSkills;
using System.Text.Json;
int checks=0;
void Equal(float? actual,float? expected)
{checks++;if(actual!=expected)throw new Exception($"linear mismatch {actual} != {expected}");}
void Reject(Action action)
{checks++;try{action();}catch(InvalidDataException){return;}throw new Exception("missing rejection");}
var points=new NativeLinearPoint[]{new(1,12),new(2,15),new(7,30)};
foreach(var(x,y) in new(float,float?)[]{(0,null),(1,12),(1.5f,13.5f),(2,15),(3,18),(6.5f,28.5f),(7,30),(8,null)})
 Equal(NativeLinearValue.Evaluate(x,points),y);
Equal(NativeLinearValue.Evaluate(1,[]),null);
Equal(NativeLinearValue.Evaluate(1,[new(1,12)]),null);
Equal(NativeLinearValue.Evaluate(1,[new(1,12),new(1,99)]),12);
Equal(NativeLinearValue.Evaluate(2,[new(2,9),new(1,5)]),9);
Equal(NativeLinearValue.Evaluate(1.5,[new(2,9),new(1,5)]),null);
Equal(NativeLinearValue.Evaluate(1,[new(0,0),new(3,1)]),BitConverter.Int32BitsToSingle(0x3eaaaaab));
Equal(NativeLinearValue.Evaluate(16777217,[new(16777216,7),new(16777218,9)]),7);
Equal(NativeLinearValue.Evaluate(-1,[new(-2,-6),new(0,0)]),-3);
Reject(()=>NativeLinearValue.Evaluate(double.NaN,points));
Reject(()=>NativeLinearValue.Evaluate(double.MaxValue,points));
Reject(()=>NativeLinearValue.Evaluate(1,new NativeLinearPoint[33]));
Reject(()=>NativeLinearValue.Evaluate(1,[new(float.NaN,0),new(2,2)]));
string root=args[0];var helper=File.ReadAllBytes(Path.Combine(root,"skill_tree.lua"));
var luohan=SourceLearningExperienceParameters.Parse(Convert.FromBase64String(File.ReadAllText(Path.Combine(root,"luohan35.source.base64"))),helper,"38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3",35);
var flower=SourceLearningExperienceParameters.Parse(File.ReadAllBytes(Path.Combine(root,"teacher.lua")),helper,"dade0a4b34c7c095f5888fd2120bf0a4fb9add8a911ed1c5a8f6fe48fd3863e7",1228);
int[] a=[12,15,18,21,24,27,30],b=[40,41,43,45,47,49,51,53];
for(int i=0;i<a.Length;i++)Equal(luohan.RequiredPlayerLevel(i+1),a[i]);
for(int i=0;i<b.Length;i++)Equal(flower.RequiredPlayerLevel(i+1),b[i]);
long[] expA=[1500,1500,2700,5100,8700,13500,19500],expB=[90000,90000,114000,162000,234000,330000,450000,594000];
for(int i=0;i<a.Length;i++){checks++;if(luohan.Cost(i)!=expA[i])throw new Exception("experience regression");}
for(int i=0;i<b.Length;i++){checks++;if(flower.Cost(i)!=expB[i])throw new Exception("experience regression");}
foreach(var obj in new[]{luohan,flower})foreach(int level in new[]{-1,0,obj.MaximumLevel+1})
{checks++;try{obj.RequiredPlayerLevel(level);throw new Exception("missing level rejection");}catch(ArgumentOutOfRangeException){}}
Console.WriteLine(JsonSerializer.Serialize(new{status="NATIVE_LINEAR_FINITE_CONTRACT_PASS",checks,learningLevelEquivalence=15,learningExperienceEquivalence=15,luohanLevels=a,existing1228Levels=b,nativeExecution=false,gameplayExecution=false}));
