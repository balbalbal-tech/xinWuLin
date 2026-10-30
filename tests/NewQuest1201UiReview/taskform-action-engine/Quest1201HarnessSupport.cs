// Harness-only source projection: the runtime quest classes are compiled unchanged; unrelated world loading is not in this isolated test.
using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld {
public sealed record NewConfiguredWorldPosition(uint ClientMapId,int RuntimeMapId,long MapEpoch,long Revision,double X,double Z);
}
namespace Jianxia2.Client.Business {
public static class NewConfiguredWorldClientInputs {
    public static bool IsRecoverable(Exception error)=>error is IOException or UnauthorizedAccessException or
        JsonException or InvalidDataException or ArgumentException or InvalidOperationException or
        FormatException or KeyNotFoundException or IndexOutOfRangeException;
}
}
