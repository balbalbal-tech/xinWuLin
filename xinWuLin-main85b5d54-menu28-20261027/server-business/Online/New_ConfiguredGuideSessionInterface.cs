using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
public interface INewConfiguredGuideSession:IDisposable{bool IsFaulted{get;} NewConfiguredGuide1203Reply Handle(ReadOnlySpan<byte> payload);void Invalidate();}
