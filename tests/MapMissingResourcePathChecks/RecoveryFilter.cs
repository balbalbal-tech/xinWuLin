using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
// Exact production recovery predicate only, not the full input loader.
public static class RecoveryFilter
{
    public static bool IsRecoverable(Exception error)=>error is IOException or UnauthorizedAccessException or
        JsonException or InvalidDataException or ArgumentException or InvalidOperationException or
        FormatException or KeyNotFoundException or IndexOutOfRangeException;
}
