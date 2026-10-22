using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// NEW execution version. Grant/instance authority remains the original bounded supply policy.
public sealed record MobileMedicineExecution(int Genre,int Detail,int Particular,string Effect,int Percent,string Formula,
    string SourceKind,string SourceSha256,string RowSha256,int MaxHp,int MaxMp,string DefinitionSha256)
{
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? MechanismSignature{get;init;}
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? AuthorizationSha256{get;init;}
}
public static class MobileRootMedicineV2Contract
{
    public const string PolicyId="NEW-root-medicine-percent-execution-v2";
    public const string Formula="multiply-signed-divide100-clamp-v1";
    public static string Digest(MobileMedicineExecution d)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        FormattableString.Invariant($"medicine-execution-v2|{d.Genre}|{d.Detail}|{d.Particular}|{d.Effect}|{d.Percent}|{d.Formula}|{d.SourceKind}|{d.SourceSha256}|{d.RowSha256}|{d.MaxHp}|{d.MaxMp}")))).ToLowerInvariant();
    public static bool Valid(MobileMedicineExecution? d)=>d is not null&&d.MechanismSignature is null&&d.AuthorizationSha256 is null&&d.Genre==1&&d.Detail==0&&
        (d.Particular==42&&d.Effect=="life_percent"||d.Particular==45&&d.Effect=="mana_percent")&&d.Percent is>=1 and<=100&&
        d.Formula==Formula&&d.SourceKind is "GS" or "NEW"&&d.MaxHp==105&&d.MaxMp==110&&
        MobileRootMedicineContract.Hash(d.SourceSha256)&&MobileRootMedicineContract.Hash(d.RowSha256)&&d.DefinitionSha256==Digest(d);
    public static bool Matches(MobileMedicineExecution? d,MobileRootMedicineItem? item)=>item is not null&&Valid(d)&&d!.Particular==(MobileRootMedicineContract.IsHp(item.SourceInstanceId)?42:45);
    public static bool IsHp(MobileMedicineExecution d)=>Valid(d)?d.Effect=="life_percent":throw new InvalidDataException("root_medicine_execution_descriptor");
    public static (int Hp,int Mp) Apply(MobileMedicineExecution d,int hp,int mp)
    {
        if(!Valid(d)||hp is<1 or>105||mp is<0 or>110)throw new InvalidDataException("root_medicine_execution_domain");
        bool life=IsHp(d);int before=life?hp:mp,max=life?d.MaxHp:d.MaxMp;
        int after=checked(before+Math.Min(checked(max*d.Percent)/100,max-before));
        if(before>=max||after<=before)throw new InvalidOperationException("root_medicine_full_or_no_effect");
        return life?(after,mp):(hp,after);
    }
    public static bool IsUseValid(MobileRootMedicineUseReceipt? r)
    {
        if(r is null||r.PolicyId!=PolicyId||r.PolicyVersion!=2||!Matches(r.Execution,r.ItemBefore))return false;
        try
        {
            var after=Apply(r.Execution!,r.HpBefore,r.MpBefore);
            if(after!=(r.HpAfter,r.MpAfter))return false;
            bool hp=IsHp(r.Execution!);
            // Reuse unchanged v1 scope/count/revision shape, never its treatment result.
            return MobileRootMedicineContract.IsUseValid(r with{PolicyId=MobileRootMedicineContract.PolicyId,PolicyVersion=1,Execution=null,
                HpAfter=hp?Math.Min(105,r.HpBefore+63):r.HpBefore,MpAfter=hp?r.MpBefore:Math.Min(110,r.MpBefore+66)});
        }
        catch(Exception e)when(e is InvalidDataException or InvalidOperationException or OverflowException){return false;}
    }
    public static bool IsStateValid(MobileRootMedicineState? s)=>s is not null&&s.PolicyId==PolicyId&&s.PolicyVersion==2&&
        s.ExecutionDefinitions is{Length:2} ds&&ds.All(Valid)&&ds.Select(d=>d.Particular).Order().SequenceEqual(new[]{42,45})&&
        ds.Select(d=>d.SourceSha256).Distinct().Count()==1&&
        MobileRootMedicineContract.IsStateValid(s with{PolicyId=MobileRootMedicineContract.PolicyId,PolicyVersion=1,ExecutionDefinitions=null});
    public static bool AnyState(MobileRootMedicineState? s)=>s?.PolicyVersion==3?MobileRootMedicineV3Contract.StateValid(s):s?.PolicyVersion==2?IsStateValid(s):MobileRootMedicineContract.IsStateValid(s);
    public static bool AnyUse(MobileRootMedicineUseReceipt? r)=>r?.PolicyVersion==3?MobileRootMedicineV3Contract.IsUseValid(r):r?.PolicyVersion==2?IsUseValid(r):MobileRootMedicineContract.IsUseValid(r);
}
