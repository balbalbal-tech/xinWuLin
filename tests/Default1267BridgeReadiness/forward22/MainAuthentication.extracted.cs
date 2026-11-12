using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 internal void ExerciseActualManualAuthenticationCallSite()
 {
if(ManualContext is{} manualContext){if(trainingEquipmentNegotiated)manualLevel.AuthenticateTrainingEquipment(manualContext,admittedDefault1267,admittedDefault1267 is null?null:lobbyJoining?.Character.CharacterId??throw new InvalidDataException("manual_selected_character_missing"));else if(defaultGenericNegotiated)manualLevel.AuthenticateNormalGeneric(manualContext);else if(options?.KillTaskEnabled==true)manualLevel.AuthenticateKillTask(manualContext);else if(SourceTalkFamilyEnabled)manualLevel.AuthenticateTalkFamily(manualContext);else manualLevel.Authenticate(manualContext,options?.GenericTalkEnabled==true);}
 }
}
