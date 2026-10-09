using System.Text.Json;
long actual=GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
const long expected=1536L*1024*1024;
Console.WriteLine(JsonSerializer.Serialize(new{kind="CoreCLR-managed-budget-probe",runtime=Environment.Version.ToString(),environment=Environment.GetEnvironmentVariable("DOTNET_GCHeapHardLimit"),comPlusEnvironment=Environment.GetEnvironmentVariable("COMPlus_GCHeapHardLimit"),actualTotalAvailableMemoryBytes=actual,expectedBytes=expected,passed=actual==expected}));
if(actual!=expected)throw new InvalidOperationException("managed_heap_budget_not_effective");
