namespace Jianxia2.SourceComponents;
public interface IBlueCastSuccessorOwner:IBlueCastOwner
{
    void WriteWord(int offset,ushort value); void WriteByte(int offset,byte value);
}
public interface IBlueCastSuccessorCalls
{
    int Virtual10(int selector);
    (int X,int Y) Position5ffc8a(IBlueCastSuccessorOwner owner);
    void Consume5b880c(IBlueCastSuccessorOwner owner);
}
public static class BlueCastSuccessor
{
    // Reached 5bedae, AFTER stop/reset, associated callbacks and event3 script callback.
    // The previously resolved skill object remains the receiver for all selectors.
    public static void RunReached5bedae(IBlueCastSuccessorOwner owner,IBlueCastSuccessorCalls calls)
    {
        int next=calls.Virtual10(19);
        if(next>0)
        {
            int mode=calls.Virtual10(20);
            if(mode==0||mode==1)
            {
                if(calls.Virtual10(21)==0)
                {
                    var position=calls.Position5ffc8a(owner);
                    owner.WriteDword(0x12f4,position.X);owner.WriteDword(0x12f8,position.Y);
                }
                int level=unchecked((sbyte)owner.ReadByte(0x138a));
                owner.WriteDword(0x12fc,unchecked((level<<16)+next));
                int low=owner.ReadByte(0x1440),high=owner.ReadByte(0x1441);
                owner.WriteDword(0x1300,unchecked(low+(high<<8)));
                calls.Consume5b880c(owner);
                owner.WriteDword(0x18b0,unchecked(owner.ReadDword(0x18b0)-1));
                return;
            }
        }
        owner.WriteWord(0x1388,0);owner.WriteByte(0x138a,0);
    }
}
