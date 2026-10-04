using System.Reflection;
using System.Reflection.Emit;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.Win32.SafeHandles;
var table=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(o=>unchecked((ushort)o.Value));
void Dump(MethodBase method)
{
 Console.WriteLine("METHOD "+method.DeclaringType!.FullName+" "+method);
 var b=method.GetMethodBody()?.GetILAsByteArray();if(b is null){Console.WriteLine("NO IL");return;}int off=0;
 while(off<b.Length)
 {
  int start=off;ushort value=b[off++];if(value==0xfe)value=(ushort)(0xfe00|b[off++]);var op=table[value];object? v=null;
  int count=op.OperandType switch {OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(b,off),_=>4};
  if(op.OperandType==OperandType.InlineMethod)v=method.Module.ResolveMethod(BitConverter.ToInt32(b,off));
  else if(op.OperandType==OperandType.InlineField)v=method.Module.ResolveField(BitConverter.ToInt32(b,off));
  else if(op.OperandType==OperandType.InlineString)v=method.Module.ResolveString(BitConverter.ToInt32(b,off));
  else if(op.OperandType==OperandType.InlineType)v=method.Module.ResolveType(BitConverter.ToInt32(b,off));
  else if(op.OperandType==OperandType.InlineI)v=BitConverter.ToInt32(b,off);
  else if(count==1)v=b[off];
  Console.WriteLine($"{start:x4} {op.Name} {v}");off+=count;
 }
 foreach(var c in method.GetMethodBody()!.ExceptionHandlingClauses)Console.WriteLine($"EH {c.Flags} try={c.TryOffset:x}+{c.TryLength:x} handler={c.HandlerOffset:x}+{c.HandlerLength:x}");
}
foreach(var a in new[]{typeof(Socket).Assembly,typeof(Marshal).Assembly})Console.WriteLine("ASSEMBLY "+a.Location+" "+a.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion+" SHA256="+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant());
Dump(typeof(SafeSocketHandle).GetConstructor(Type.EmptyTypes)!);
Dump(typeof(SafeHandleMinusOneIsInvalid).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single());
Dump(typeof(SafeHandle).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single());
Dump(typeof(SafeHandleMinusOneIsInvalid).GetProperty("IsInvalid")!.GetMethod!);
Dump(typeof(SafeSocketHandle).GetProperty("IsInvalid")!.GetMethod!);
Dump(typeof(Marshal).GetMethod("InitHandle")!);
Dump(typeof(SafeHandle).GetMethod("SetHandle",BindingFlags.NonPublic|BindingFlags.Instance)!);
Dump(typeof(Socket).GetMethod("LoadSocketTypeFromHandle",BindingFlags.NonPublic|BindingFlags.Static)!);
Dump(typeof(Socket).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single(c=>c.GetParameters().Length==2&&c.GetParameters()[0].ParameterType==typeof(SafeSocketHandle)));

Dump(typeof(SafeSocketHandle).GetMethod("ReleaseHandle",BindingFlags.NonPublic|BindingFlags.Instance)!);
Dump(typeof(SafeSocketHandle).GetMethod("CloseHandle",BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{typeof(bool),typeof(bool)},null)!);
Dump(typeof(SafeSocketHandle).GetMethod("OnHandleClose",BindingFlags.NonPublic|BindingFlags.Instance)!);
Dump(typeof(SafeSocketHandle).GetMethod("DoCloseHandle",BindingFlags.NonPublic|BindingFlags.Instance)!);
