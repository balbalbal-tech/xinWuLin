using System.Collections.Immutable;
using System.Security.Cryptography;
namespace XinWuLin.NewManualLevel;
public sealed record LevelRow(uint Level,ulong Exp,uint Potential,double Destiny,uint BaseAwardExp,uint BaseAwardMoney,uint BaseAwardSilver,ulong LogExpMax);
public sealed class LevelTable {
 // Historical source/version identity used by existing level receipts, not loaded-byte proof.
 public const string SourceSha256="7966e93cca571e0a9601e0bf4e669813dd67a7eb2e27c0eb5bec4a2eaef415b9";
 public const string PolicyVersion="NEW-explicit-single-level-deduction-v1-20261026";
    [System.Text.Json.Serialization.JsonIgnore]
 public string ActualSourceSha256 {get;}
 private readonly ImmutableArray<LevelRow> rows;
 private LevelTable(ImmutableArray<LevelRow> rows,string actualSourceSha256){this.rows=rows;ActualSourceSha256=actualSourceSha256;}
 public int MaxLevel=>120;
 public LevelRow At(int level)=>level>=1&&level<=MaxLevel?rows[level-1]:throw new InvalidDataException("level_range");
 public long Cost(int level){if(level>=MaxLevel)throw new InvalidOperationException("max_level_no_zero_cost_upgrade");return checked((long)At(level).Exp);}
 public static LevelTable Load(byte[] decodedTable,string policyVersion) {
  ArgumentNullException.ThrowIfNull(decodedTable);
  if(policyVersion!=PolicyVersion)throw new InvalidDataException("level_policy_version");
  if(decodedTable.Length is <1 or >65536)throw new InvalidDataException("level_table_budget");
  using var r=new BinaryReader(new MemoryStream(decodedTable,false));if(r.ReadByte()!=120)throw new InvalidDataException("level_row_count");var rows=ImmutableArray.CreateBuilder<LevelRow>();
  for(uint i=1;i<=120;i++){var row=new LevelRow(r.ReadUInt32(),r.ReadUInt64(),r.ReadUInt32(),r.ReadDouble(),r.ReadUInt32(),r.ReadUInt32(),r.ReadUInt32(),r.ReadUInt64());if(row.Level!=i||(i<120&&row.Exp==0)||(i==120&&row.Exp!=0)||row.Exp>long.MaxValue||!double.IsFinite(row.Destiny))throw new InvalidDataException("level_schema");rows.Add(row);}
  if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("trailing_table_bytes");return new(rows.ToImmutable(),Convert.ToHexString(SHA256.HashData(decodedTable)).ToLowerInvariant());
 }
}
