#!/usr/bin/env python3
"""Static managed source/contract anchors, explicitly not runtime internal observation."""
from pathlib import Path
import argparse,hashlib,json,re
D=Path(__file__).resolve().parent

def main():
 p=argparse.ArgumentParser();p.add_argument('--source',type=Path);a=p.parse_args()
 source=a.source or D.parents[1]/'server/GS/Slot3AttributeCaller/Recovered_Slot3AttributeCaller.cs'
 text=source.read_text();contract=json.loads((D/'source/CONTRACT.json').read_text());pos=0;rows=[]
 assert 'public static void Recovered_Run(' in text
 assert text.index('if (npc is null) return;')<text.index('New_ValidateStorage(cacheAtA8, pendingSlots, ref count);')<text.index('if ((npc.ReadRawFlags138() & 0x200u) != 0)')
 assert '_ = Recovered_ResolveOwner(npc, ownerMemory);' in text
 for i,st in enumerate(contract['stages']):
  cache=int(st['cache_offset'],16);kind='ReadNpcDirect'+str(st['source_bits']) if i<5 else 'ReadAttribute32'
  key=int(st['npc_source_offset'] if i<5 else st['attribute_index'],16)
  read=f'BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0x{cache:x} - CacheWindowBase)..])'
  comparison=read if st['source_bits']==16 else f'unchecked((uint)(int)(short){read})'
  sourceCall=f'npc.{kind}(0x{key:x})';argument=f'unchecked((uint)(int)(short){sourceCall})' if st['source_bits']==16 else sourceCall
  patterns=[f'{"uint " if i==0 else ""}cached = {comparison};',f'if (cached != {sourceCall})',f'uint value = {argument};']
  locs=[]
  for pattern in patterns:
   at=text.index(pattern,pos);locs.append(text[:at].count('\n')+1);pos=at+len(pattern)
  helper=f'0x{int(st["selector"],16):x}, value, cacheAtA8, pendingSlots, ref count)'
  at=text.index(helper,pos);pos=at+len(helper)
  assert text[pos:pos+14].startswith(' == 0) return;' if i<7 else ';')
  assert text.count(sourceCall)==2,(i,'exact repeated source width/address')
  rows.append({'stage':i+1,'cache_source_line':locs[0],'first_read_source_line':locs[1],'second_read_source_line':locs[2],'source_width':st['source_bits'],'original_first_read_va':st['comparison_source_read_or_call_va'],'original_second_read_va':st['value_source_reread_or_call_va'],'helper_call_va':st['helper_call_va'],'second_value_transform':st['value_transform']})
 assert text.count('Recovered_Append53284a(')==8
 assert text.count('BinaryPrimitives.ReadUInt16LittleEndian(')==8
 assert 'ReadUInt32LittleEndian(' not in text
 assert text.count('npc.ReadRawFlags138()')==2
 owner=text[text.index('    private static ulong Recovered_ResolveOwner'):text.index('    private static void New_ValidateStorage')]
 order=['if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;','int index = npc.ReadOwnerIndex13c();','ArgumentNullException.ThrowIfNull(memory);','ulong globalAddress = memory.ReadGlobalAddress1e8e4c8();','ulong poolAddress = memory.ReadPoolPointer12a9e0(globalAddress);','if (index < 0) return 0;','if (index >= memory.ReadPoolCount8(poolAddress)) return 0;','ulong arrayAddress = memory.ReadPoolArray0(poolAddress);','return memory.ReadPoolEntry64(arrayAddress, index);']
 at=0
 for pattern in order:at=owner.index(pattern,at)+len(pattern)
 assert 'if (count ==' not in text and 'if (count >' not in text
 assert 'cache.Overlaps(pairBytes) || cache.Overlaps(countBytes) || pairBytes.Overlaps(countBytes)' in text
 assert 'cache.Length != CacheWindowBytes' in text and 'pairs.Length != PendingCapacity' in text
 assert 'if (count is < 0 or > PendingCapacity)' in text
 assert not re.search(r'\b(observer|diagnostic|OnAppend|OnCache)\b',text,re.I)
 print(json.dumps({'result':'PASS','scope':'Static source anchors only; not actual callback/helper argument/write-order evidence. Compiled IL checks independently enforce second WORD conv.i2.','source_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'stages':rows,'owner_read_chain_steps':len(order),'new_guards':'exact cache/pair lengths, count0..5, pairwise no alias; null NPC returns before guards'},indent=2))
if __name__=='__main__':main()
