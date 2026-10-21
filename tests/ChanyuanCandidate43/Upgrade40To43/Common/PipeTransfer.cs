using System.Buffers.Binary;
using System.Diagnostics;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Text.Json;

namespace UpgradeProcess.Tests;
// Test-only inherited pipe payload; never record/ToString/log a credential DTO.
internal sealed class SecretInput
{
 public int Version {get;set;}=1;
 public string Role {get;set;}="";
 public string Nonce {get;set;}="";
 public string Username {get;set;}="";
 public string Password {get;set;}="";
 public uint Character {get;set;}
 public override string ToString()=>"[in-memory test secret redacted]";
}
internal sealed record ChildReceipt(int Version,string Role,string Nonce,int Pid,uint Character,bool Success,string Code,int Checks,string WorldSha256);
internal static class PipeTransfer
{
 internal const int MaximumBytes=65536;
 internal static async Task WriteAsync<T>(Stream pipe,T value,CancellationToken ct)
 {
  byte[] raw=JsonSerializer.SerializeToUtf8Bytes(value);
  try { if(raw.Length is <1 or >MaximumBytes)throw new InvalidDataException("pipe_payload_size");byte[] size=new byte[4];BinaryPrimitives.WriteInt32LittleEndian(size,raw.Length);await pipe.WriteAsync(size,ct);await pipe.WriteAsync(raw,ct);await pipe.FlushAsync(ct); }
  finally { CryptographicOperations.ZeroMemory(raw); }
 }
 internal static async Task<T> ReadAsync<T>(Stream pipe,CancellationToken ct)
 {
  byte[] size=new byte[4];await pipe.ReadExactlyAsync(size,ct);int length=BinaryPrimitives.ReadInt32LittleEndian(size);if(length is <1 or >MaximumBytes)throw new InvalidDataException("pipe_payload_size");byte[] raw=new byte[length];
  try {await pipe.ReadExactlyAsync(raw,ct);return JsonSerializer.Deserialize<T>(raw)??throw new InvalidDataException("pipe_payload_null");}
  finally {CryptographicOperations.ZeroMemory(raw);}
 }
 internal static SecretInput ReadSecret(string handle,string role)
 {
  using var input=new AnonymousPipeClientStream(PipeDirection.In,handle);using var ct=new CancellationTokenSource(TimeSpan.FromSeconds(30));
  var value=ReadAsync<SecretInput>(input,ct.Token).GetAwaiter().GetResult();
  if(value.Version!=1||value.Role!=role||value.Nonce.Length!=32||!value.Nonce.All(char.IsAsciiHexDigit)||value.Username.Length is <8 or >32||value.Password.Length!=32||!value.Password.All(char.IsAsciiHexDigit)||role=="upgrade43"&&value.Character==0||role=="seed40"&&value.Character!=0)throw new InvalidDataException("pipe_secret_shape");
  return value;
 }
 internal static void Report(string handle,SecretInput input,uint character,bool success,string code,int checks,string worldSha)
 {
  using var output=new AnonymousPipeClientStream(PipeDirection.Out,handle);using var ct=new CancellationTokenSource(TimeSpan.FromSeconds(15));
  WriteAsync(output,new ChildReceipt(1,input.Role,input.Nonce,Environment.ProcessId,character,success,code,checks,worldSha),ct.Token).GetAwaiter().GetResult();
 }
}
