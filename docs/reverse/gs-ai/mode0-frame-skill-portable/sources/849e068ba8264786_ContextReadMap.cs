using GsAiStaticRecovery.Template;
namespace GsAiStaticRecovery.ContextReadMap;
// Exact static instruction-graph equivalence to the unsigned Template map reader is verified.
// No erase/default cache/initializer/allocator is implemented.
public sealed class ContextReadMap(ITemplateMemory memory) {
 readonly TemplateLookup lookup=new(memory);
 public ulong Find9704E8(ulong map,ref int key)=>lookup.FindWrapper5D7E3C(map,ref key);
 public static ulong End97050E(ulong map)=>TemplateLookup.EndWrapper5D7E62(map);
 public static byte Equal970528(ref ulong a,ref ulong b)=>TemplateLookup.Equal5D9452(ref a,ref b)?(byte)1:(byte)0;
 public static ulong Dereference97054A(ref ulong iterator)=>TemplateLookup.Pair5FE54C(ref iterator);
 public int ContextIndex4B9EDC(ulong context)=>memory.ReadI32(unchecked(context+12));
 public int Fallback95D242(ulong context)=>memory.ReadI32(unchecked(context+0x78));
}
