using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class MemoryProbe
{
 static long Collect(){GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();return GC.GetTotalMemory(true);}
 [MethodImpl(MethodImplOptions.NoInlining)] static void Warm(){using var x=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c().State??throw new Exception("warm failure");}
 [MethodImpl(MethodImplOptions.NoInlining)] static object Measure(int n){long before=Collect();long allocated=GC.GetTotalAllocatedBytes(true);var roots=new Recovered_NpcFreshConstruction[n];for(int i=0;i<n;i++)roots[i]=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c().State??throw new Exception("construction failure");long allocation=GC.GetTotalAllocatedBytes(true)-allocated;long held=Collect();long rss=Process.GetCurrentProcess().WorkingSet64;foreach(var x in roots)x.Dispose();long disposed=Collect();GC.KeepAlive(roots);return new{count=n,retainedBytes=held-before,allocatedBytes=allocation,disposedButReferencedBytes=disposed-before,processWorkingSetBytes=rss,heapSizeBytes=GC.GetGCMemoryInfo().HeapSizeBytes,availableManagedMemoryBytes=GC.GetGCMemoryInfo().TotalAvailableMemoryBytes};}
 internal static void Run(string[] args){Warm();foreach(int n in args.Select(int.Parse)){Console.WriteLine(JsonSerializer.Serialize(Measure(n)));Console.WriteLine(JsonSerializer.Serialize(new{afterUnrootingManagedBytes=Collect()}));}}
}
