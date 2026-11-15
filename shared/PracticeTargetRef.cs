namespace Jianxia2.Shared;

// NEW explicit skill-enabled training life. This is not an OwnedRabbitTargetRef
// and does not authorize the original generation1 quest rabbit domain.
public sealed record PracticeTargetRef(
    uint CharacterId,
    int CharacterGeneration,
    string CreationSha256,
    int RoundGeneration,
    string BeginRequestSha256,
    int LocalId);
