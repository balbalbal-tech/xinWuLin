using System.Security.Cryptography;
namespace UpgradeProcess.Tests;
internal static class RuntimePins
{
 internal static void Require()
 {
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.BusinessHost.dll")))).ToLowerInvariant()!="e8a73156e9b2cc67181e11e0f11fd7162b6aa7bf743ff3007015c38ea70d3044")throw new InvalidDataException("actual_Upgrade43_Jianxia2.BusinessHost.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.Shared.dll")))).ToLowerInvariant()!="1f0a23eb9df87c4a9dd177305726058f13211b385014ad58efffa00e633109a7")throw new InvalidDataException("actual_Upgrade43_Jianxia2.Shared.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"GsFoundation.WalkStep.dll")))).ToLowerInvariant()!="2b2daa437813bebe9b51513457e16260cc7d13a47898d0a32fc2d99fcdbc0315")throw new InvalidDataException("actual_Upgrade43_GsFoundation.WalkStep.dll_pin_mismatch");
  if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Jianxia2.MobileMetric.dll")))).ToLowerInvariant()!="9b98082c90b100a515302c7c747021cc99f95473ace11d9a8cfa52135e37ff80")throw new InvalidDataException("actual_Upgrade43_Jianxia2.MobileMetric.dll_pin_mismatch");
 }
}
