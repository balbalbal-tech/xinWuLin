using Jianxia2.BusinessScripts;
int checks = 0;
void Check(bool condition) { if (!condition) throw new Exception($"check_{checks + 1}"); checks++; }
if (Environment.GetEnvironmentVariable("TZ") != "UTC0") throw new Exception("requires_explicit_test_timezone_UTC0");
Check(LocalCalendarMkTime.FromLuaNumbers([1970, 1, 1]) == 0);
Check(LocalCalendarMkTime.FromLuaNumbers([1970, 1, 1, 0, 0, 1]) == 1);
Check(LocalCalendarMkTime.FromLuaNumbers([1970.9, 1.9, 1.9, 0.9, 0.9, 1.9]) == 1);
Check(LocalCalendarMkTime.FromLuaNumbers([1970, 13, 1]) == 31536000);
Check(LocalCalendarMkTime.FromLuaNumbers([1970, 1, 1, 0, 0, -1]) == -1); // Native value is not replaced.
Check(LocalCalendarMkTime.FromLuaNumbers([2026, 1]) is null);
Check(LocalCalendarMkTime.TruncateOriginalI32(-1.9) == -1);
Check(LocalCalendarMkTime.TruncateOriginalI32(2147483647.9) == int.MaxValue);
Check(LocalCalendarMkTime.TruncateOriginalI32(2147483648d) == int.MinValue);
Check(LocalCalendarMkTime.TruncateOriginalI32(double.NaN) == int.MinValue);
Check(LocalCalendarMkTime.TruncateOriginalI32(double.PositiveInfinity) == int.MinValue);
var now = DateTimeOffset.UtcNow;
var actual = LocalCalendarMkTime.FromLuaNumbers([now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second]);
Check(actual == now.ToUnixTimeSeconds());
Console.WriteLine($"PASS {checks} checks; actual UTC test date={now:O}; Windows CRT not executed");
