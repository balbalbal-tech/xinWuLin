global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
global using System.Threading;
global using System.Threading.Tasks;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
// Test-only access to the actual static helper; no Host instance or services.
public sealed partial class BusinessServer
{
    public static T FitForCheck<T>(T value)where T:Versioned=>FitOptionalRootRanges(value);
}
