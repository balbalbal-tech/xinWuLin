namespace Jianxia2.Shared;
// NEW basic-only finite training. It does not grant ordinary skill target authority.
public static class OrdinaryPracticeOp { public const ushort Begin=2165; }
public sealed record OrdinaryPracticeState(int Version,string PolicyId,int Generation,int CompletedLives,
 long NextRoundUnixMs,bool CanBegin,string Code);
