using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.RegionUid;

// Opaque pointer images, not a guessed standard linked-list or original struct.
public interface IUidNodeImage
{
    IUidNodeImage? ReadNext08();
    int ReadI32(int offset);
}
public interface IUidRoots
{
    IUidWorldTable ReadWorldTable641436(); // GOT1E8DF68 then root+0, one captured base
    IPredicatePoolImage? ReadActorPool641938(); // GOT1E8E4C8 then root+12A9E8
    IPredicatePoolImage? ReadRelatedPool64199C(); // fresh root then root+12A9E0
}
public interface IUidWorldTable { IUidWorldImage AtByteOffset(long offset); }
public interface IUidWorldImage { IUidRegionTable ReadRegions18(); }
public interface IUidRegionTable { IUidRegionImage AtByteOffset(long offset); }
public interface IUidRegionImage
{
    int ReadI32(int offset);
    IUidNodeImage ListAddressAt(int offset); // pure+08 or+38; same native header identity
}
