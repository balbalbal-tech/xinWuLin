using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
internal static class Checks
{
    internal static int Count;
    internal static string H(char c) => new(c,64);
    internal static void That(bool value,string name){Count++;if(!value)throw new InvalidDataException("check:"+name);}
    internal static void Reject(Action action,string name){Count++;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException){return;}throw new InvalidDataException("expected_reject:"+name);}
    internal static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
internal sealed class FakeClock:TimeProvider
{
    internal long Milliseconds;
    public override long TimestampFrequency=>1000;
    public override long GetTimestamp()=>Milliseconds;
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(Milliseconds);
}
