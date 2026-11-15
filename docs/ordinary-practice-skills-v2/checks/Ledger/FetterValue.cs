// Exact passive value record; no service or behavior double.
using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal sealed record StoredFetterApplication(
    [property:JsonRequired]string CastId,[property:JsonRequired]long DeadlineMs);
