using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceVisuals;

namespace Jianxia2.Client.Networking.OrdinaryObjects;

// Shared visual ownership only. Origin-specific templates, records and identity
// hashes stay on their separate concrete presentations; no synthetic attempts.
public interface ISourceNpcPresentation
{
    ObjGuid Guid { get; }
    bool Current { get; }
    InstGuid OwnerInstance { get; }
    SourceVisualBinding? Visual { get; }
    // Display assets do not supply source identity or gameplay authority.
    SourceVisualClientDescriptor PresentationDescriptor => Visual?.Client ??
        throw new InvalidDataException("source_presentation_descriptor_missing");
    string OriginKind { get; }
}
