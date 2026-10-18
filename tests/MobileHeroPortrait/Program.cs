using Jianxia2.Client.Business;

int checks = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
Check(MobileHeroPortrait.Observe(true, 1011, "male", "当前侠客", true) is { IconName: "icon_0014", Tooltip: "当前侠客" }, "admitted current male1011 uses existing original row1 portrait and exact name");
Check(MobileHeroPortrait.Observe(false, 1011, "male", "旧侠客", true) is null, "invalid current owner map or creation clears rather than keeping old portrait");
Check(MobileHeroPortrait.Observe(true, null, "male", "侠客", true) is null, "unknown appearance stays hidden");
Check(new uint[] { 0, 1012, 1111 }.All(id => MobileHeroPortrait.Observe(true, id, "male", "侠客", true) is null), "different profiles do not inherit a male image through a matching suffix");
Check(new string?[] { null, "", "female", "Male" }.All(gender => MobileHeroPortrait.Observe(true, 1011, gender, "侠客", true) is null), "unknown or different gender is not replaced by the supported profile");
Check(MobileHeroPortrait.Observe(true, 1011, "male", "侠客", false) is null, "missing original texture suppresses image without placeholder art");
Check(new string?[] { null, "", " " }.All(name => MobileHeroPortrait.Observe(true, 1011, "male", name, true)?.Tooltip == ""), "unknown or empty name has no invented tooltip");
Check(MobileHeroPortrait.Observe(true, 1011, "male", "旧名", true)?.Tooltip == "旧名" && MobileHeroPortrait.Observe(true, 1011, "male", "新名", true)?.Tooltip == "新名", "stateless current name projection cannot retain the preceding creation name");
Console.WriteLine($"FINALPASS {checks} finite portrait projection checks; no rendered UI or live network claim");
