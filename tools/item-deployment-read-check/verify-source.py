from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve()
src=root/'server-business/Online/CombatTestItems'
s=(src/'ConfiguredCombatTestItemCatalog.cs').read_text();a=s[s.index('        long selectionLength='):s.index('        if(GsFullItemCatalog.Hash(selection)')]
s=(src/'ConfiguredConsumableCatalog.cs').read_text();b=s[s.index('        using var stream=File.OpenRead(path);'):s.index('    private static bool Hex')].rsplit('    }',1)[0].replace('using var stream=File.OpenRead(path);','')
s=(src/'NewConsumableCooldownPolicy.cs').read_text();c=s[s.index('        long length = stream.Length;'):s.index('        if (GsFullItemCatalog.Hash(bytes)')]
expected='// Exact production read blocks; only stream acquisition is replaced by injected test Stream.\ninternal static class EquipmentReadSlice {internal static byte[] Read(Stream selectionFile) {\n'+a+'return selection;}}\n'+'internal static class ConsumableReadSlice {private static InvalidDataException Bad(string c)=>new("configured_consumable_"+c); internal static byte[] Read(Stream stream,int limit) {\n'+b+'}}\n'+'internal static class CooldownReadSlice {private static InvalidDataException Bad(string c)=>new("new_consumable_cooldown_"+c); internal static byte[] Read(Stream stream) {\n'+c+'return bytes;}}\n'
assert expected==Path(__file__).with_name('ReadSlices.cs').read_text(), 'read slice/source mismatch'
print('PASS exact production read block extraction')
