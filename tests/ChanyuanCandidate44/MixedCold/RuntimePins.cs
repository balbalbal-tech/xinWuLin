using System.Security.Cryptography;
namespace UpgradeProcess.Tests;
internal static class RuntimePins
{
 internal static void Require()
 {
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.BusinessHost.dll")))).ToLowerInvariant()!="6b2c09a47ac71f07889b6ac0b03a5b2e1c7a0a7f7ba9171d83735216611f5da3")throw new InvalidDataException("actual44_Jianxia2.BusinessHost.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.Shared.dll")))).ToLowerInvariant()!="db0fc18e7b77eb14acdbd27835cc6af7611b8f61042c09f37e9199d695e08bfb")throw new InvalidDataException("actual44_Jianxia2.Shared.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"GsFoundation.WalkStep.dll")))).ToLowerInvariant()!="5191b0680634b22c3f32c584187b55b4ce1f51d2a371a95df122c8d1ee84eb5a")throw new InvalidDataException("actual44_GsFoundation.WalkStep.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.MobileMetric.dll")))).ToLowerInvariant()!="b97c26a313fdeb72d1cb7323e5b9eebb5304c59caaf5eaaf6ab16ee94b2a7a1c")throw new InvalidDataException("actual44_Jianxia2.MobileMetric.dll_pin_mismatch");
 }
}
