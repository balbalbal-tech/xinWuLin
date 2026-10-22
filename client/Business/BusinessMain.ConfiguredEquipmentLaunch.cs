using Godot;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 // Default off. This requests protocol support only; server-side account/source approval remains mandatory.
 [Export] public bool ConfiguredEquipmentCombatEnabled {get;set;}
 private bool _configuredEquipmentCombatLaunchEnabled;
}
