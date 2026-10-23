using Jianxia2.Shared;
int checks=0;
void Check(bool condition,string label){checks++;if(!condition)throw new InvalidOperationException(label);}
// Independent bit instruction model: store low WORD, then sign-extend bit15.
int Model(int input){long word=(long)input&65535L;return checked((int)(word<32768?word:word-65536));}
int[] slots=[0x1b,0x9e,0x1a,0x9d];
void Vector(int a,int b,int c,int d)
{
    int[] input=[a,b,c,d];var actual=SourceNpcDefenseInitialWrites.Project(a,b,c,d);
    Check(actual.Count==4,"four_writes");
    for(int i=0;i<4;i++)Check(actual[i].AttributeIndex==slots[i]&&actual[i].Value==Model(input[i]),"ordered_mode0_projection");
}
for(int word=0;word<65536;word++)Vector(word,word+65536,word-65536,word^int.MinValue);
foreach(int value in new[]{int.MinValue,int.MinValue+1,-65537,-65536,-32769,-32768,-1,0,1,32767,32768,65535,65536,65537,int.MaxValue-1,int.MaxValue})
    Vector(value,~value,value,~value);
var original=SourceNpcDefenseInitialWrites.Project(4,3,0,4);
Check(original[0]==new SourceNpcDefenseInitialWrites.Write(0x1b,4),"physical_slot_is_1b_not_1a");
Check(original[1]==new SourceNpcDefenseInitialWrites.Write(0x9e,3),"external_percent");
Check(original[2]==new SourceNpcDefenseInitialWrites.Write(0x1a,0),"internal_fixed_zero");
Check(original[3]==new SourceNpcDefenseInitialWrites.Write(0x9d,4),"internal_percent_four");
var other=SourceNpcDefenseInitialWrites.Project(1,2,3,4);
Check(original[0].Value==4&&!ReferenceEquals(original,other),"independent_immutable_results");
Check(original is System.Collections.ObjectModel.ReadOnlyCollection<SourceNpcDefenseInitialWrites.Write>,"read_only_output");
Console.WriteLine($"PASS {checks} original defense initial-write checks; no NPC mutation or gameplay activation");
