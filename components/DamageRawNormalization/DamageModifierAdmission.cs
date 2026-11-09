using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.SourceComponents;

// Immutable proof domain: successful construction from the fixed seven-rule resource,
// with no later rule additions. This does not inspect or install a live manager.
public sealed class DamageModifierAdmission
{
    private DamageModifierAdmission() { }
    public static DamageModifierAdmission FromFixedRuleSource(ReadOnlySpan<byte> source)
    {
        byte[] header=Encoding.ASCII.GetBytes($"blob {source.Length}\0");
        byte[] blob=new byte[header.Length+source.Length];header.CopyTo(blob,0);source.CopyTo(blob.AsSpan(header.Length));
        if(Convert.ToHexString(SHA1.HashData(blob))!="FACEAC7AE6F7F35213E7C1EDC3748EE0B5CB9EE4")
            throw new NotSupportedException("NEW fixed-source domain rejects changed or incomplete rule resources.");
        return new();
    }
    public bool IsMissingModifierRule(int effectId) => effectId is 368 or 369 or 445 or 446;
    public bool Admit710f22(int effectId,bool targetPresent,ref int value,ref int duration)
    {
        if(effectId!=368&&effectId!=369&&effectId!=445&&effectId!=446)
            throw new NotSupportedException("Only the four proven general-tail paths.");
        // Managed ref arguments supply the original non-null value/time pointers.
        if(!targetPresent)return false;
        // All four skip the countermeasure branches. The fixed source has no rule
        // for them. The tail preserves both values and succeeds for every duration.
        return true;
    }
    public byte[]? PrepareAcceptedItem(int effectId,int processedRecord44,int duration,int stack18,
        Func<int> selector6,Func<int,int> receiverAttribute,bool targetPresent,
        ReadOnlySpan<byte> observedItem8)
    {
        if(observedItem8.Length!=8)throw new ArgumentException("NEW complete reached item required.");
        if(BinaryPrimitives.ReadInt16LittleEndian(observedItem8)!=(short)effectId)
            throw new ArgumentException("NEW item identity must match the reached effect.");
        int value=DamageModifierStateValue.Prepare(effectId,processedRecord44,stack18,selector6,receiverAttribute);
        if(!Admit710f22(effectId,targetPresent,ref value,ref duration))return null;
        byte[] item=observedItem8.ToArray();
        BinaryPrimitives.WriteInt32LittleEndian(item.AsSpan(4),value);
        return item; // accepted item at5c58a0; duration/registration caller continues separately
    }
}
