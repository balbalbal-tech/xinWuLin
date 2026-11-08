using System.Security.Cryptography;
using XinWuLin.All31Combat;
namespace Jianxia2.BusinessHost.SourceItems;

// Read-only result from the existing real instance validator, never a grant or capability.
public sealed class TrainingEquipmentSourceBinding
{
    public OwnedTrainingWeapon Instance {get;}
    public OriginalEquipmentRow Definition {get;}
    public int NativePosition {get;}
    // Identity projection only: no bag location, owner lease or Store authority inferred.
    public EquipmentPlanInstance ToCandidateInstance()=>new(Instance.InstanceId,Instance.Generation,NativePosition);
    private TrainingEquipmentSourceBinding(OwnedTrainingWeapon instance,OriginalEquipmentRow definition,int position)
    {Instance=instance;Definition=definition;NativePosition=position;}
    public static TrainingEquipmentSourceBinding Verify(OwnedTrainingWeapon instance,string expectedCharacter,
        string expectedClaimReceipt,ReadOnlySpan<byte> originalWeaponTable,OriginalEquipmentPositions positions)
    {
        ArgumentNullException.ThrowIfNull(positions);
        // Existing policy checks owner/claim-derived ID, generation and source-derived
        // construction fields. It does not prove this caller holds a live Store lease.
        NewOwnedTrainingWeaponPolicy.Validate(instance,expectedCharacter,expectedClaimReceipt);
        var definition=OriginalEquipmentSource.Read(OriginalEquipmentFamily.Weapon,originalWeaponTable,68,5,29);
        int start=0;
        for(int line=1;line<68;line++)
        {
            int length=originalWeaponTable[start..].IndexOf((byte)'\n');
            if(length<0)throw new InvalidDataException("training_source_line_missing");
            start+=length+1;
        }
        var bytes=originalWeaponTable[start..];int end=bytes.IndexOf((byte)'\n');
        if(end>=0)bytes=bytes[..end];if(bytes.Length>0&&bytes[^1]=='\r')bytes=bytes[..^1];
        string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if(hash!=NewOwnedTrainingWeaponPolicy.RowSha256||hash!=instance.SourceRowSha256||
            definition.SourceSha256!=NewOwnedTrainingWeaponPolicy.FileSha256||positions.Find(definition.Detail)!=2)
            throw new InvalidDataException("training_source_instance_binding");
        return new(instance,definition,2);
    }
}
