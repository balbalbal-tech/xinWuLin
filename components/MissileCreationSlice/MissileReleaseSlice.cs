using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public enum ReleaseBoundary { InvalidIndex, IdentityMismatch, TemplateObservationMissing, AssociationCleanupUnsupported, ReleasedFiniteObject }
public readonly record struct ReleaseTemplateObservation(int TemplateId,int Field20);
public readonly record struct ReleaseCheckpoint(uint SourcePc,int ActiveCount,int MembershipCount,int BodyIdentity);
public sealed partial class MissileCreationSlice
{
    private readonly List<ReleaseCheckpoint> releaseCheckpoints=[];
    public ReleaseCheckpoint[] CopyReleaseCheckpoints()=>releaseCheckpoints.ToArray();
    /// <summary>NEW preflight restricts the original695770 chain to no association callbacks.
    /// The template lookup is an explicit observation, not the object's offset20.</summary>
    public ReleaseBoundary ReleaseOwned(int index,ReleaseTemplateObservation? template)
    {
        RequireLive();releaseCheckpoints.Clear();
        if(index<=0||index>=bodies.Length)return ReleaseBoundary.InvalidIndex;
        byte[] body=bodies[index];
        if(Read(body,0x2c)!=index)return ReleaseBoundary.IdentityMismatch;
        if(template is not{} t||t.TemplateId!=Read(body,0x28))return ReleaseBoundary.TemplateObservationMissing;
        if(t.Field20==1||BinaryPrimitives.ReadInt64LittleEndian(body.AsSpan(0x30,8))!=0)
            return ReleaseBoundary.AssociationCleanupUnsupported;
        int region=Read(body,0x90);var member=membership.Inspect(index);
        if(Read(body,0x3c)!=world||region<0||member.Region!=region||member.MembershipCount!=1||Read(body,0x114)!=1)
            throw new InvalidOperationException("Finite same-world canonical created object required");
        faulted=true;
        membership.DetachOwned(index,region);Write(body,0x114,0);
        releaseCheckpoints.Add(new(0x69588c,indices.ActiveCount,0,Read(body,0x2c)));
        MissileBodyReset.Apply(body);
        releaseCheckpoints.Add(new(0x695b36,indices.ActiveCount,0,Read(body,0x2c)));
        if(indices.Release(index)!=IndexMutation.Changed)throw new InvalidOperationException("Expected active release");
        releaseCheckpoints.Add(new(0x695b47,indices.ActiveCount,0,Read(body,0x2c)));
        faulted=false;return ReleaseBoundary.ReleasedFiniteObject;
    }
}
