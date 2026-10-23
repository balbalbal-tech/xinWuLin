# Optional fixed authentication fields

Depends on SourceFixedRosterV1 shared identity type. Adds nullable AuthRequest.SourceFixed, ResumeRequest.SourceFixed and AuthResult.SourceFixedAccepted, each omitted from JSON when null. Removing the three declaration lines exactly restores the original Protocol.cs bytes. No old opcode, required field or 2970 schema is changed. These declarations alone do not authorize a fixed roster; Host full-identity verification and per-peer accept/dispatch remain a separate change. Existing clients with no fixed request retain the legacy path.

Static declaration/default checks only; no C# compilation or network execution.
