namespace GsAiStaticRecovery.RegistryParameter;
// Required memory write. No allocator/object construction/lifetime is supplied.
public interface IRegistryParameterImage { void WriteI32(long offset,int value); }
public static class RegistryParameterCore {
 // E0B932..E0B96B: selector must equal0, then DWORD +8=value and return1.
 // Nullable input is not dereferenced on rejected selectors. Managed null/write
 // exceptions are boundary failures, not an emulation of native fault delivery.
 public static int SetE0B932(IRegistryParameterImage? image,int selector,int value) {
  if(selector<0)return 0;
  if(selector>0)return 0;
  image!.WriteI32(8,value);return 1;
 }
}
