// Exact production read blocks; only stream acquisition is replaced by injected test Stream.
internal static class EquipmentReadSlice {internal static byte[] Read(Stream selectionFile) {
        long selectionLength=selectionFile.Length;
        if(selectionLength is <1 or >1048576)throw new InvalidDataException("configured_equipment_json_budget");
        var selection=new byte[checked((int)selectionLength)];selectionFile.ReadExactly(selection);
        if(selectionFile.ReadByte()!=-1)throw new InvalidDataException("configured_equipment_selection_changed");
return selection;}}
internal static class ConsumableReadSlice {private static InvalidDataException Bad(string c)=>new("configured_consumable_"+c); internal static byte[] Read(Stream stream,int limit) {
        long length=stream.Length;if(length is <1||length>limit)throw Bad("input_budget");
        byte[] bytes=new byte[checked((int)length)];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw Bad("input_changed");return bytes;
}}
internal static class CooldownReadSlice {private static InvalidDataException Bad(string c)=>new("new_consumable_cooldown_"+c); internal static byte[] Read(Stream stream) {
        long length = stream.Length;
        if (length is < 1 or > 4096) throw Bad("deployment_missing_or_size");
        var bytes = new byte[(int)length];
        try { stream.ReadExactly(bytes); }
        catch (EndOfStreamException e) { throw new InvalidDataException("new_consumable_cooldown_deployment_truncated", e); }
        if (stream.ReadByte() != -1) throw Bad("deployment_changed");
return bytes;}}
