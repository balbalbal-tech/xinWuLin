using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
// Finite 6a7396 writer + 5d6f4c/5d6fac readers. Not a SkillManager or native skill constructor.
public sealed partial class SkillEffectRecords
{
    private readonly byte[] image;
    private readonly byte[][] names;
    private static readonly int[] Counts=[0x1d84,0x93f8,0x10a6c], Records=[0x1dd8,0x944c,0x10ac0];
    public SkillEffectRecords(byte[] observedImage,byte[] names3,byte[] names4,byte[] names5)
    {
        if(observedImage.Length!=0x180e0||names3.Length!=38*32||names4.Length!=578*64||names5.Length!=64*64)throw new ArgumentException("Exact observed layout required");
        image=(byte[])observedImage.Clone();names=[(byte[])names3.Clone(),(byte[])names4.Clone(),(byte[])names5.Clone()];
    }
    private static int Channel(int selector)=>selector==0?0:selector==1?1:2;
    private static void Level(int level){if(level<0||level>20)throw new ArgumentOutOfRangeException(nameof(level));}
    private int Read(int at)=>BinaryPrimitives.ReadInt32LittleEndian(image.AsSpan(at,4));
    private void Write(int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(at,4),value);
    public int Count(int selector,int level){Level(level);return Read(Counts[Channel(selector)]+4*level);}
    public byte[] CopyRecord(int selector,int level,int item){Level(level);if(item<0||item>=20)throw new ArgumentOutOfRangeException(nameof(item));return image.AsSpan(Records[Channel(selector)]+level*0x5a0+item*0x48,0x48).ToArray();}
    public byte[] CopyImage()=>(byte[])image.Clone();
    public bool Append(int category,int level,ReadOnlySpan<byte> input)
    {
        if(category<3||category>5)return false;
        Level(level);int channel=category-3,at=Counts[channel]+4*level,count=Read(at);
        if(count>19)return false;
        if(count<0)throw new InvalidOperationException("NEW nonnegative count domain required");
        // Isolated strtok comma semantics: skip delimiter runs, stop at first NUL.
        var tokens=new List<byte[]>();int end=input.IndexOf((byte)0);if(end<0)end=input.Length;
        for(int i=0;i<end;){while(i<end&&input[i]==44)i++;int start=i;while(i<end&&input[i]!=44)i++;if(i>start)tokens.Add(input[start..i].ToArray());}
        if(tokens.Count==0)throw new ArgumentException("Missing name is outside safe native strcmp domain");
        // NEW overflow preflight: libc atoi overflow is outside this supported slice.
        int take=Math.Min(15,tokens.Count-1);var values=new int[take];for(int i=0;i<take;i++)values[i]=Atoi(tokens[i+1]);
        int record=Records[channel]+level*0x5a0+count*0x48,stride=category==3?32:64;
        for(int i=0;i<names[channel].Length/stride;i++){
            var n=names[channel].AsSpan(i*stride,stride);int z=n.IndexOf((byte)0);if(z<0)throw new InvalidDataException("Terminated original name required");
            if(n[..z].SequenceEqual(tokens[0])){Write(record+0x3c,i+(category==5?0x242:0));break;}
        }
        // Unknown name still consumes an entry and leaves existing +3C unchanged.
        Write(at,count+1);
        for(int i=0;i<take;i++)Write(record+(i<10?0x14+4*i:4*(i-10)),values[i]);
        return true;
    }
    private static int Atoi(byte[] text)
    {
        int i=0;while(i<text.Length&&(text[i]==32||text[i] is >=9 and <=13))i++;
        bool neg=i<text.Length&&text[i]==45;if(i<text.Length&&(text[i]==45||text[i]==43))i++;
        long n=0;while(i<text.Length&&text[i] is >=48 and <=57){n=checked(n*10+text[i++]-48);if(n>(neg?2147483648L:2147483647L))throw new OverflowException("atoi outside supported int32 domain");}
        return (int)(neg?-n:n);
    }
}
