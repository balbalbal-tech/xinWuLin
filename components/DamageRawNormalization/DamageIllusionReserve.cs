using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public interface IDamageIllusionCalls
{
    int Identity4b9eca();
    void Notify64a1ae(int argument);
    void Send64844a(ReadOnlyMemory<byte> observedPacket,int budget);
    void Refresh60a824();
}
public sealed class DamageIllusionReserve
{
    private readonly IDamageRawSource target;private bool busy;
    public bool Faulted{get;private set;}
    public DamageIllusionReserve(IDamageRawSource target){this.target=target;}
    public void Set728ad2(int value,int mode)=>target.Write60abe0(0x168,mode==0?value:0,0);
    public void Set728b3c(int value,int mode)=>target.Write60abe0(0x16a,mode==0?value:0,0);
    public void Transition728ba6(int mode,ReadOnlySpan<byte> observedPacketTail4,IDamageIllusionCalls calls)
    {
        if(busy||Faulted)throw new InvalidOperationException("NEW no reentry or replay after partial failure.");
        // Native writes only the first5 bytes of a9-byte message. Do not invent zeros.
        if(mode==0&&observedPacketTail4.Length!=4)throw new ArgumentException("NEW complete observed tail required.");
        busy=true;
        try
        {
            int oldFlags=target.ReadAttribute(0xc1);
            if(mode!=0)
            {
                if((oldFlags&2)!=0){target.Write60abe0(0x169,0,0);target.Write60abe0(0x16b,0,0);}
                target.Write60abe0(0xc1,oldFlags&~6,0);
                calls.Notify64a1ae(-1);
            }
            else
            {
                if((oldFlags&2)==0)
                {
                    target.Write60abe0(0x169,target.ReadAttribute(0x168),0);
                    target.Write60abe0(0x16b,target.ReadAttribute(0x16a),0);
                }
                target.Write60abe0(0xc1,oldFlags|2,0);
                byte[] packet=new byte[9];packet[0]=0x29;
                BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(1),calls.Identity4b9eca());
                observedPacketTail4.CopyTo(packet.AsSpan(5));
                calls.Send64844a(packet,100);
            }
            calls.Refresh60a824(); // required dependency, not an assumed no-op
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
