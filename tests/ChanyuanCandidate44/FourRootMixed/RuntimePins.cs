using System.Security.Cryptography;
namespace UpgradeProcess.Tests;
internal static class RuntimePins
{
 internal static void Require()
 {
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.BusinessHost.dll")))).ToLowerInvariant()!="23c75fbb74066f97085a7009913474d37407bf5732a46fb18a26b50ee8e41fde")throw new InvalidDataException("actual44_Jianxia2.BusinessHost.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.Shared.dll")))).ToLowerInvariant()!="eb1d8f547c71c5483e8f3832a6686409395738e63be00dd61e141664439cb46b")throw new InvalidDataException("actual44_Jianxia2.Shared.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"GsFoundation.WalkStep.dll")))).ToLowerInvariant()!="a89c112e2dd2d62fb7f3f3d0f8a9edb0ae00f8b7c77a0eacbc2752e2c0fc07e3")throw new InvalidDataException("actual44_GsFoundation.WalkStep.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.MobileMetric.dll")))).ToLowerInvariant()!="09509cdf3aedb815bc4af2228dde7f5ba46c00a11bca589e38b6333bef81bb33")throw new InvalidDataException("actual44_Jianxia2.MobileMetric.dll_pin_mismatch");
 }
}
