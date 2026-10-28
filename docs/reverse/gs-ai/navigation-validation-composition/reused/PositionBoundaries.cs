namespace GsAiStaticRecovery.Position;

// Required real storage/address projections, no defaults or invented map data.
public interface IPositionActorImage { int ReadI32(int offset); }
public interface IPositionRoots
{
    // Load GOT1E8DF68 root, then QWORD root+00, before actor+74 is read.
    IPositionWorldTable ReadWorldTable5FFCCF();
}
public interface IPositionWorldTable
{
    // Pure signed address projection, no range check or new storage read.
    IPositionWorldImage? AtByteOffset(long offset);
}
public interface IPositionWorldImage
{
    int ReadI32(int offset);
    IPositionRegionTable ReadRegions18();
}
public interface IPositionRegionTable
{
    // Pure signed address projection, same base+offset must retain identity.
    IPositionRegionImage AtByteOffset(long offset);
}
public interface IPositionRegionImage { int ReadI32(int offset); }
public interface IPositionI32Output { void WriteI32(int value); }
public readonly record struct Position32(int X,int Y);
