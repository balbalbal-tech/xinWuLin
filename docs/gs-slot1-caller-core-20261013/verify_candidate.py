#!/usr/bin/env python3
"""Verify the explicit bridge and reused helper identity, not JIT store granularity."""
import argparse,hashlib,json,pathlib,re,xml.etree.ElementTree as ET
D=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--tree',required=True,type=pathlib.Path);a=p.parse_args();root=a.tree
for row in json.loads((D/'REUSE_IDENTITY.json').read_text())['dependencies']:
 raw=(root/row['path']).read_bytes();assert len(raw)==row['bytes'] and hashlib.sha256(raw).hexdigest()==row['sha256'],row['path']
s=(root/'server/GS/Slot1AttributeCaller/Recovered_Slot1AttributeCaller.cs').read_text()
assert 'public static void Recovered_Run(' in s
assert s.index('if (npc is null) return;')<s.index('New_ValidateStorage(cacheAtA8')
assert s.count('Recovered_ThreePairAttributeHelper.Recovered_Append(')==1
assert s.count('Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(')==6
assert not re.search(r'Append531ff6\(\s*0x0f',s)
assert 'ref ulong rawCache = ref MemoryMarshal.GetReference(MemoryMarshal.Cast<byte, ulong>(cacheAtA8[..8]));' in s
assert 'ref rawCache, pendingSlots, ref count)' in s
assert 'WriteUInt64' not in s and 'ref cache64' not in s and 'rawCache = value' not in s
assert s.count('npc.ReadRawFlags138()')==2
assert 'if (index < 0) return null;' in s and 'if (index >= pool.ReadSignedCount()) return null;' in s
assert s.index('if (index < 0)')<s.index('pool.ReadSignedCount()')<s.index('return pool.ReadEntry(index);')
assert '=> unchecked((int)(rawValue + 11999u)) / 12000;' in s
assert 'uint value = unchecked((uint)((q4 << 8) + q3));' in s
assert 'unchecked((sbyte)cacheAtA8[0xbc - CacheWindowBase]) != q4 ||' in s
assert 'unchecked((sbyte)cacheAtA8[0xbd - CacheWindowBase]) != q3)' in s
assert s.count('BinaryPrimitives.ReadInt16LittleEndian(')==2
assert 'if (count == 5)' not in s
assert 'if (!BitConverter.IsLittleEndian)' in s
assert 'cache.Overlaps(pairBytes) || cache.Overlaps(countBytes) || pairBytes.Overlaps(countBytes)' in s
for path in [root/'server/GS/Slot1AttributeCaller/GsFoundation.Slot1AttributeCaller.csproj',root/'tests/GsSlot1AttributeCaller/GsSlot1AttributeCaller.csproj']:
 xml=ET.parse(path);assert not xml.findall('.//PackageReference');assert xml.findtext('.//CheckForOverflowUnderflow')=='true';assert xml.findtext('.//TreatWarningsAsErrors')=='true'
fixture=root/'tests/GsSlot1AttributeCaller/source_scenarios.json';assert hashlib.sha256(fixture.read_bytes()).hexdigest()=='c0501047f80db41ccc38fd8ca659814b637a7578f108ded0afbf92ff8fc5478f'
print(json.dumps({'result':'PASS','reuse_files':len(json.loads((D/'REUSE_IDENTITY.json').read_text())['dependencies']),'source_fixture_sha256':hashlib.sha256(fixture.read_bytes()).hexdigest(),'source_scope':'Static exact-ref bridge/helper identities and explicit semantic witnesses; no fabricated runtime cache/store trace'}))
