using Jianxia2.Shared;
try{_=CombatTestEquipmentDisplayFallbacks.Catalog;throw new Exception("missing resource silently accepted");}
catch(InvalidDataException e) when(e.Message=="equipment_fallback_resource_missing")
{Console.WriteLine("PASS actual fallback loader rejects missing embedded resource without defaults");}
