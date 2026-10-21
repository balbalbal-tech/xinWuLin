using System.Security.Cryptography;
namespace UpgradeProcess.Tests;
internal static class RuntimePins
{
 internal static void Require()
 {
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.BusinessHost.dll")))).ToLowerInvariant()!="99cbc8f9619a2b3888f598c3788d5a020195a5bfaeea68138ed98d5cbe593b87")throw new InvalidDataException("actual_Seed40_Jianxia2.BusinessHost.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.Shared.dll")))).ToLowerInvariant()!="0c9ec08db812720287566a0aab8a37db09a1cff1b0f98f02f72158d06d80861c")throw new InvalidDataException("actual_Seed40_Jianxia2.Shared.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"GsFoundation.WalkStep.dll")))).ToLowerInvariant()!="09a45db98dc1b209036e47e32b3a2e5d3c9528eccf5cb472f33ac56786d0396b")throw new InvalidDataException("actual_Seed40_GsFoundation.WalkStep.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.MobileMetric.dll")))).ToLowerInvariant()!="6d117e41670a920228f0c5ab53471032a4465485514cc16ac5624eb9d39983c0")throw new InvalidDataException("actual_Seed40_Jianxia2.MobileMetric.dll_pin_mismatch");
 }
}
