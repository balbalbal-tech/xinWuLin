using System.Buffers.Binary;
using System.Globalization;
using System.Text;
namespace Jianxia2.SourceComponents;
public interface IAssociationCapacityOwner
{
    byte? ReadNpcD2After4e3452();
    int ReadCapacity68e0();
    void WriteCapacity68e0(int value);
    int ReadMaximum68e4();
    int ReadClient2fc();
}
public sealed partial class DamageAssociationRegistration
{
    public bool NotificationStarted {get;private set;}
    public bool ReachedAssociationEvent94f60e {get;private set;}
    public void ContinueAt94f5b7(IAssociationCapacityOwner owner,int reachedCost74,
        Action<IAssociationNewNpc,int> notify64a1ae,Action<int,byte[]> send64e25a)
    {
        if(!BoundBefore94f5b7||Faulted||NotificationStarted)
            throw new InvalidOperationException("Reached bound association required; no replay.");
        NotificationStarted=true;
        try
        {
            notify64a1ae(boundNpc!,-1); // real packet/state dependencies remain explicit
            owner.WriteCapacity68e0(unchecked(owner.ReadCapacity68e0()-reachedCost74));
            if(owner.ReadNpcD2After4e3452()==20)
            {
                // Native evaluates maximum first, each integer→float32 /100→double.
                double maximum=(double)((float)owner.ReadMaximum68e4()/100.0f);
                double current=(double)((float)owner.ReadCapacity68e0()/100.0f);
                string text=current.ToString("F1",CultureInfo.InvariantCulture)+"/"+maximum.ToString("F1",CultureInfo.InvariantCulture);
                byte[] body=Encoding.ASCII.GetBytes(text);
                // NEW safe domain: original sprintf buffer is only sixteen bytes.
                if(body.Length>=16)throw new NotSupportedException("Native capacity text buffer would overflow.");
                byte[] packet=new byte[body.Length+8];packet[0]=0x51;
                BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(1),body.Length+7);
                BinaryPrimitives.WriteUInt16LittleEndian(packet.AsSpan(5),0x32);
                body.CopyTo(packet,7); // final NUL from new array
                send64e25a(owner.ReadClient2fc(),packet);
            }
            ReachedAssociationEvent94f60e=true; // 4e03b2 still not executed
        }
        catch{Faulted=true;throw;}
    }
}
