using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool NegotiateRootMedicine(string account,int maximum,bool requested,out int selected,out string error)
    {
        error="root_medicine_version";selected=0;
        if(maximum is<0 or>2||!requested&&maximum!=0)return false;
        bool migrated=_store.State.Characters.Values.Where(c=>c.Account==account).Any(c=>MobileRootMedicinePolicy.Find(_store.State,c.Id)?.Version==2);
        if(migrated&&(!requested||maximum<2)){error="root_medicine_v2_required";return false;}
        if(requested&&MobileBladeRootCombatEnabled)
        {
            selected=maximum>=2?2:1;
            if(selected==2)
            {
                try{_=MobileMedicineDefinitionRegistry.Active();}
                catch(Exception e)when(e is IOException or InvalidDataException or System.Text.Json.JsonException or InvalidOperationException or ArgumentException)
                {error="root_medicine_execution_configuration";selected=0;return false;}
            }
        }
        error="";return true;
    }
    private static bool RootMedicineV2(Peer peer)=>peer.RootMedicineVersion==2;
    private static void RequireRootMedicineExecution(Peer peer,MobileRootMedicineRequest request)
    {
        if(RootMedicineV2(peer))
        {
            if(request.ExecutionVersion!=2||request.Action=="use"&&!MobileRootMedicineContract.Hash(request.DefinitionSha256)||
                request.Action!="use"&&request.DefinitionSha256 is not null)throw new InvalidOperationException("root_medicine_execution_request");
        }
        else if(request.ExecutionVersion!=0||request.DefinitionSha256 is not null)throw new InvalidOperationException("root_medicine_execution_unnegotiated");
    }
}
