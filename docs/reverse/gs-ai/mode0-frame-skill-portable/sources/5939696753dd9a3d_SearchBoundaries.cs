namespace GsAiStaticRecovery.Search;

// Opaque native storage projections; no containers, validity checks, snapshots,
// default values or live adapters are supplied. Offsets/strides are evidence, not
// claims of recovered C++ types. Implementations must preserve identity/lifetime.
public interface ISearchActorImage { int ReadI32(int offset); }
public interface ISearchWorldTable { ISearchWorldImage AtStrideC70(int index); }
public interface ISearchWorldImage { ISearchRegionTable ReadRegions18(); }
public interface ISearchRegionTable { ISearchRegionImage AtStride1F88(int index); }
public interface ISearchRegionImage
{
    int ReadI32(int offset);
    ISearchListImage ListAddressAt08();
}
public interface ISearchListImage { }
public interface ISearchNodeImage { int ReadI32(int offset); }
public readonly record struct SearchPoint32(int X,int Y);
public readonly record struct ListSearchResult(ISearchActorImage? Actor,int Distance);

// Mandatory native/direct-load boundaries. No default implementation. The tests
// implement only explicitly queued hypothetical calls, never a game environment.
public interface IActiveSearchNative
{
    ISearchWorldTable ReadWorldTable641AD3(); // root at1e8df68, then root+0
    SearchPoint32 Position5FFC8A(ISearchActorImage actor);
    ISearchNodeImage? First4F23A8(ISearchListImage list);
    ISearchNodeImage? Next4F230C(ISearchNodeImage node);
    ISearchActorImage? PoolLookup4BB42E(int index); // fresh global pool backing
    uint Uid4B9ECA(ISearchActorImage actor);
    int Index4D48BC(ISearchActorImage actor);
    int Relation4C8DC8(ISearchActorImage actor,ISearchActorImage candidate);
    int Relation4C8F0A(int actorIndex,int candidateIndex,int zero);
    int CandidateGate5D0B00(ISearchActorImage candidate);
    int ActionEquals4D4906(ISearchActorImage actor,int action);
    int Attribute4D483A(ISearchActorImage actor,int attribute);
    int Flags1448And4D48E2(ISearchActorImage actor,int mask);
}
