using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// Closed display contract for the ONE authorized training source in schema16.
// Not a general catalog, item grant, qualification proof or combat-stat contract.
public static class NewCombinedEquipmentSource
{
 public const string Name="水火棍",TrainingName="训练水火棍";
 public const int Genre=0,Detail=5,Particular=29,PhysicalLine=68,NativePosition=2,Generation=1;
 public const string TableSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
 public const string RowSha256="ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624";
 public const string PositionSourceSha256="22bdd3cccf442975c54b964f19de52d6c42774f1ed6007342c076fbd814bb195";
 public static string IdentitySha256=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,Scope="NEW-schema16-confirmed-training-display",Name,Genre,Detail,Particular,PhysicalLine,NativePosition,Generation,TableSha256,RowSha256,PositionSourceSha256,Effects="none",Grant="none-inferred-from-display"}))).ToLowerInvariant();
 public static string SourceLabel=>$"原表：{Name} · {Genre}/{Detail}/{Particular} · 第{PhysicalLine}行";
}
