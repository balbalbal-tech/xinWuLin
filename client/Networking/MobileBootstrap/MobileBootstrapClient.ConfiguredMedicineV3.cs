using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
 private ItemInSlot? _rootMedicineConfiguredWire;
 private static bool MedicineExecutionHp(MobileMedicineExecution d)=>d.MechanismSignature is null?MobileRootMedicineV2Contract.IsHp(d):MobileRootMedicineV3Contract.IsHp(d);
 private bool MedicineItemHp(MobileRootMedicineItem item)=>RootMedicineExecution(item) is{} d?MedicineExecutionHp(d):MobileRootMedicineContract.IsHp(item.SourceInstanceId);
 private bool MedicineExecutionMatches(MobileMedicineExecution? d,MobileRootMedicineItem item)=>_rootMedicineVersion==3&&_rootMedicineState?.ExecutionPhase=="configured"
  ?MobileRootMedicineV3Contract.Matches(d,item,_selectingCharacter,_rootMedicineState.ConfiguredGrant):MobileRootMedicineV2Contract.Matches(d,item);
 private int MedicineUseVersion=>_rootMedicineVersion==3&&_rootMedicineState?.ExecutionPhase=="legacy"?2:_rootMedicineVersion;
 public bool CanSupplyConfiguredRootMedicine=>RootMedicineIdle&&_rootMedicineVersion==3&&_rootMedicineState is{ExecutionPhase:"legacy",CanSupplyConfigured:true,Saved:true,Busy:false};
 public bool TrySupplyConfiguredRootMedicine()=>CanSupplyConfiguredRootMedicine&&SubmitRootMedicine("configured-supply",null);
 private static bool ConfiguredMedicineNamespace(uint guid,uint character)=>character is>0 and<=0x00ffffff&&guid==MobileRootMedicineV3Contract.Wire(character);
 private void ReadConfiguredMedicineWire(int storage,ItemInSlot item)
 {
  if(_rootMedicineVersion!=3||storage!=1||item.Slot>=64||item.Item is not{} w||!ConfiguredMedicineNamespace(w.Guid,_selectingCharacter)||w.SerialNumber!=w.Guid||
   w.Count!=1||w.TypeId is<900000 or>999999||w.Owner!=_selectingCharacter||w.Creator!=_selectingCharacter||w.Status!=0||_rootMedicineConfiguredWire is not null||
   _rootMedicineWire.Values.Any(i=>i.Slot==item.Slot))throw new InvalidDataException("configured_medicine_wire_shape");
  _rootMedicineConfiguredWire=item;
 }
 private Dictionary<long,MobileRootMedicineItem> RootMedicineWireFor(MobileRootMedicineState state)
 {
  var wire=new Dictionary<long,MobileRootMedicineItem>(_rootMedicineWire);
  if(_rootMedicineVersion!=3)return wire;
  if(!MobileRootMedicineV3Contract.Monotonic(_rootMedicineState,state))throw new InvalidDataException("configured_medicine_phase_regression");
  if(state.ConfiguredGrant is{} g&&state.ConfiguredUsed==0)
  {
   var item=g.Item;
   if(_rootMedicineConfiguredWire is not{} w||w.Slot!=item.Slot||w.Item.Guid!=item.WireGuid||w.Item.SerialNumber!=item.SerialNumber||w.Item.TypeId!=item.DisplayTypeId||w.Item.Count!=item.Count)
    throw new InvalidDataException("configured_medicine_receipt_wire_binding");
   if(wire.TryGetValue(item.SourceInstanceId,out var prior)&&prior!=item)throw new InvalidDataException("configured_medicine_instance_conflict");
   wire[item.SourceInstanceId]=item;
  }
  else if(_rootMedicineConfiguredWire is not null)throw new InvalidDataException("configured_medicine_unowned_wire");
  return wire;
 }
}
