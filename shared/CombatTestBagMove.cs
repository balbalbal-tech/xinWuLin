namespace Jianxia2.Shared;
// NEW protocol adapter for original manual bag-slot movement. No storage/equipment slots.
public sealed record CombatTestBagMoveRequest(int SourceCell,int TargetCell,long TargetInstanceId,int TargetGeneration);
public static class CombatTestBagMove
{
    public const string Action="move-bag";
    public static bool Cells(int source,int target)=>source is >=0 and <64&&target is >=0 and <64&&source!=target;
}
