using Jianxia2.SourceComponents;
using System.Text;
using System.Buffers.Binary;
int checks=0;void Check(bool v){checks++;if(!v)throw new Exception($"check{checks}");}
string dir="docs/skill-effect-record-producer-20261108/source";
SkillEffectRecords Make(byte[]? image=null)=>new(image??new byte[0x180e0],File.ReadAllBytes(dir+"/names-3.bin"),File.ReadAllBytes(dir+"/names-4.bin"),File.ReadAllBytes(dir+"/names-5.bin"));
var owner=Make();int rows=0;
foreach(var line in File.ReadLines("docs/skill370-factor-execution-20261108/evaluated-records.txt").Skip(1)){
 var parts=line.Split('\t');if(parts[2]=="-1")continue;
 Check(owner.Append(4,int.Parse(parts[0]),Encoding.ASCII.GetBytes(parts[2])));rows++;
}
Check(rows==16);
int[] attrs=[int.MinValue,int.MaxValue,-101,-99,-1,0,1,99,100,12345];
int[] zs=[10,12,14,16,18,20,22,25];
for(int level=1;level<=8;level++)for(int item=0;item<2;item++){
 var rec=owner.CopyRecord(1,level,item);int d=item==0?6:2,z=item==0?zs[level-1]:level+2;
 Check(BinaryPrimitives.ReadInt32LittleEndian(rec.AsSpan(0x20))==d);Check(BinaryPrimitives.ReadInt32LittleEndian(rec.AsSpan(0x38))==z);
 if(item==0)Check(BinaryPrimitives.ReadInt32LittleEndian(rec.AsSpan(0x3c))==347);
 foreach(int attr in attrs){long wide=(long)d*attr;int low=unchecked((int)wide);int expected=low/100+z;
  Check(owner.WriteReachedDOnlyFactor(1,level,item,attr)==expected);
  Check(BinaryPrimitives.ReadInt32LittleEndian(owner.CopyRecord(1,level,item).AsSpan(0x44))==expected);
 }
}
// Actual STATE mode0, not damage mode2; maps are explicit complete synthetic observations.
var originalMap=new SkillModifierMap([new(0,370,347,347,3,50,1),new(2,370,347,347,999,999,1)]);
for(int level=1;level<=8;level++){
 int raw=owner.WriteReachedDOnlyFactor(1,level,0,100);
 int modified=owner.ApplyReachedStateFactorModifier(level,0,370,originalMap);
 Check(modified==3+unchecked(raw*150)/100);
 var probability=owner.WriteReachedNonProxyProbabilityForChannel(1,level,0,0,30,40,5,123,456);
 Check(probability.ProbabilityAt40==100);
 Check(BinaryPrimitives.ReadInt32LittleEndian(owner.CopyRecord(1,level,0).AsSpan(0x44))==modified);
}
// Missing mode0 does not borrow mode2 or substituted owner's map.
var wrongMode=new SkillModifierMap([new(2,370,347,347,999,999,1)]);
int rawOnly=owner.WriteReachedDOnlyFactor(1,1,0,100);
Check(owner.ApplyReachedStateFactorModifier(1,0,370,wrongMode)==rawOnly);
var mImage=owner.CopyImage();BinaryPrimitives.WriteInt32LittleEndian(mImage.AsSpan(0x944c+0x5a0+0x2c),1);
var mOwner=Make(mImage);bool mBlocked=false;try{mOwner.ApplyReachedStateFactorModifier(1,0,370,originalMap);}catch(NotSupportedException){mBlocked=true;}
Check(mBlocked&&mImage.SequenceEqual(mOwner.CopyImage()));
// CVTT overflow differs from unchecked integer sum.
var image=owner.CopyImage();int at=0x944c+0x5a0;
BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(at+0x38),int.MaxValue);
var overflow=Make(image);Check(overflow.WriteReachedDOnlyFactor(1,1,0,100)==int.MinValue);
foreach(int o in Enumerable.Range(0,9).Select(i=>0x14+4*i).Where(o=>o!=0x20)){
 var bad=owner.CopyImage();BinaryPrimitives.WriteInt32LittleEndian(bad.AsSpan(at+o),1);var p=Make(bad);bool blocked=false;
 try{p.WriteReachedDOnlyFactor(1,1,0,1);}catch(NotSupportedException){blocked=true;}
 Check(blocked&&bad.SequenceEqual(p.CopyImage()));
}
Console.WriteLine($"PASS {checks} checks;16 original evaluated records; actor attributes are explicit fixtures; no activation or Host");
