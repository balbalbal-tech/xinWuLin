using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Jianxia2.Client.Networking.MobileBootstrap;
internal static class ClientBinaryProof
{
 [ModuleInitializer] internal static void Check()
 {
  string root=Environment.GetCommandLineArgs()[1];var assembly=typeof(MobileBootstrapClient).Assembly;
  string actual=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location)));
  string expected=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll"))));
  if(assembly.GetName().Name!="Jianxia2.Client"||actual!=expected)throw new InvalidDataException("actual_full_client_binary_required");
  Console.WriteLine("PASS actual full Client DLL for original ordinary24 regression SHA256="+actual);
 }
}
