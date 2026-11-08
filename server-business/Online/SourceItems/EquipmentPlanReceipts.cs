namespace Jianxia2.BusinessHost.SourceItems;

public enum EquipmentPlanAction { Equip, Unequip }
public sealed record EquipmentPlanCommand(EquipmentPlanAction Action,string Owner,long ExpectedRevision,
    string InstanceId,int Generation,int Cell,string? ExpectedTarget);
public sealed record EquipmentPlanReceipt(int Version,string OperationId,EquipmentPlanCommand Command,
    string BeforeSha256,string AfterSha256);

// Candidate replay only. Hashes are consistency evidence, never signatures or ownership grants.
public static class EquipmentPlanReceipts
{
    public const int Version=1,MaximumReceipts=4096;
    public static EquipmentPlanReceipt Create(EquipmentPlanState before,string operationId,EquipmentPlanCommand command)
    {
        if(!Operation(operationId))throw Bad("operation_id");
        var after=Execute(before,command);
        return new(Version,operationId,command,EquipmentPlanCodec.Digest(before),EquipmentPlanCodec.Digest(after));
    }
    public static EquipmentPlanState Replay(EquipmentPlanState initial,IEnumerable<EquipmentPlanReceipt> receipts)
    {
        ArgumentNullException.ThrowIfNull(receipts);
        _=EquipmentPlanCodec.Encode(initial);
        // Bounded capture prevents subsequent caller list edits from changing this replay.
        var captured=receipts.Take(MaximumReceipts+1).ToArray();
        if(captured.Length>MaximumReceipts)throw Bad("history_budget");
        var operations=new HashSet<string>(StringComparer.Ordinal);var current=initial;
        foreach(var receipt in captured)
        {
            if(receipt is null||receipt.Version!=Version||!Operation(receipt.OperationId)||!operations.Add(receipt.OperationId))throw Bad("receipt_identity");
            if(receipt.BeforeSha256!=EquipmentPlanCodec.Digest(current))throw Bad("before_digest");
            var next=Execute(current,receipt.Command);
            if(receipt.AfterSha256!=EquipmentPlanCodec.Digest(next))throw Bad("after_digest");
            current=next;
        }
        return current; // No partially replayed root escapes on any rejection.
    }
    private static EquipmentPlanState Execute(EquipmentPlanState before,EquipmentPlanCommand command)
    {
        if(command is null)throw Bad("command");
        return command.Action switch
        {
            EquipmentPlanAction.Equip=>EquipmentLocationPlanner.Equip(before,command.Owner,command.ExpectedRevision,command.InstanceId,command.Generation,command.Cell,command.ExpectedTarget).After,
            EquipmentPlanAction.Unequip when command.ExpectedTarget is null=>EquipmentLocationPlanner.Unequip(before,command.Owner,command.ExpectedRevision,command.InstanceId,command.Generation,command.Cell).After,
            _=>throw Bad("action_or_extraneous_target")
        };
    }
    private static bool Operation(string? value)=>value is{Length:32}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static InvalidDataException Bad(string code)=>new("equipment_candidate_replay_"+code);
}
