namespace GsAiStaticRecovery.Template;
public interface ITemplateMemory {int ReadI32(ulong address);ulong ReadU64(ulong address);}
// Source-backed UNSIGNED-key map, not SkillMapFind's signed-key map.
// Valid-storage, finite-traversal domain only; no default game template supplied.
public sealed class TemplateLookup(ITemplateMemory memory) {
 public ulong Lookup5F816A(ulong manager,int templateId) {
  ulong iterator=0;Zero5FE536(ref iterator);
  iterator=FindWrapper5D7E3C(manager,ref templateId);
  ulong end=EndWrapper5D7E62(manager);
  return Different5D7E7C(ref iterator,ref end)?unchecked(Pair5FE54C(ref iterator)+4UL):unchecked(manager+0x60UL);
 }
 public static void Zero5FE536(ref ulong iterator)=>iterator=0;
 public ulong FindWrapper5D7E3C(ulong map,ref int key)=>Find5D8830(map,ref key);
 public static ulong EndWrapper5D7E62(ulong map)=>End5D88E6(map);
 public static bool Different5D7E7C(ref ulong first,ref ulong second)=>first!=second;
 public static ulong Pair5FE54C(ref ulong iterator)=>unchecked(iterator+0x20UL);
 public ulong Find5D8830(ulong map,ref int key) {
  ulong end=Header5D9382(map);ulong root=Root4D6C00(map);
  ulong found=Lower5D9394(map,root,end,ref key);ulong now=End5D88E6(map);
  if(Equal5D9452(ref found,ref now))return End5D88E6(map);
  ulong nodeKey=Key5D9426(found);
  return KeyLess45D3A8(map,ref key,nodeKey)?End5D88E6(map):found;
 }
 public static ulong End5D88E6(ulong map){ulong value=0;Construct5D9474(ref value,unchecked(map+8UL));return value;}
 public static ulong Header5D9382(ulong map)=>unchecked(map+8UL);
 public ulong Root4D6C00(ulong map)=>memory.ReadU64(unchecked(map+0x10UL));
 public ulong Lower5D9394(ulong map,ulong node,ulong best,ref int key) {
  while(node!=0){ulong nk=Key5DA0B3(node);if(!NodeLess45D3A8(map,nk,ref key)){best=node;node=Left4D7CE6(node);}else node=Right4D7CF8(node);}
  ulong iterator=0;Construct5D9474(ref iterator,best);return iterator;
 }
 public static bool Equal5D9452(ref ulong first,ref ulong second)=>first==second;
 public static ulong Key5D9426(ulong node)=>PairFirst5DA0F2(Pair5DA0DF(node));
 public static void Construct5D9474(ref ulong iterator,ulong node)=>iterator=node;
 public static ulong Key5DA0B3(ulong node)=>PairFirst5DA0F2(Pair5DA56E(node));
 public ulong Left4D7CE6(ulong node)=>memory.ReadU64(unchecked(node+0x10UL));
 public ulong Right4D7CF8(ulong node)=>memory.ReadU64(unchecked(node+0x18UL));
 public static ulong Pair5DA0DF(ulong node)=>unchecked(node+0x20UL);
 public static ulong PairFirst5DA0F2(ulong pair)=>pair;
 public static ulong Pair5DA56E(ulong node)=>unchecked(node+0x20UL);
 // Both projections preserve original first DWORD read before second DWORD read.
 public bool NodeLess45D3A8(ulong receiver,ulong first,ref int second){uint a=unchecked((uint)memory.ReadI32(first));return a<unchecked((uint)second);}
 public bool KeyLess45D3A8(ulong receiver,ref int first,ulong second){uint a=unchecked((uint)first);return a<unchecked((uint)memory.ReadI32(second));}
}
