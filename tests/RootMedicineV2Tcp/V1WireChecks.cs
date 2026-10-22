using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal static class V1WireChecks
{
 internal static void Print(OnlineState state)
 {
  var owner=state.MobileMetricRecords.Single(x=>x.Value.RootMedicine?.Uses.Count==2).Value.RootMedicine!;
  void Hash(string name,byte[] bytes)=>Console.WriteLine("WIRE "+name+" "+Convert.ToHexString(SHA256.HashData(bytes)));
  Hash("request",WireJson.Encode(new MobileRootMedicineRequest{RequestId="compat261",Action="state",CharacterId=1,Generation=1,MovementSession=new string('0',32),MapId=25}));
  Hash("receipt",WireJson.Encode(owner.Uses[0]));Hash("owner",JsonSerializer.SerializeToUtf8Bytes(owner,BusinessStore.Json));Hash("whole",JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));
 }
}
