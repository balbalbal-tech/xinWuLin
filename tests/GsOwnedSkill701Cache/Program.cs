using Jianxia2.Server.GS.NativeSkill701;
int checks = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine($"PASS {++checks}: {name}"); }
int Read(NewBorrowedSkill701 v, int at) => v.NewTryReadKnownInt32(at, out int n) ? n : throw new Exception("Borrow read failed.");
using var cache = NewOwnedSkill701Cache.NewCreateUnpublished701Only();
var input = cache.NewInspectInputs();
Check(input.PhysicalRow == 663 && input.OriginalIndex == 662 && input.TableRows == 2896 && input.AcceptedRows == 2895 && input.Type == 0 && input.MaxLevel == 20 && input.MaxExpandLevel == 20 && input.MaxExpandCellStatus == 0,
    "actual original table filtering derives index662 and absent MaxExpandLevel defaults from MaxLevel20");
Check(cache.NewGetOriginal(701, 1, out var wrongLevel) == NewSkill701CacheResult.UnsupportedDomain && wrongLevel is null && cache.NewGetOriginal(702, 2, out var wrongId) == NewSkill701CacheResult.UnsupportedDomain && wrongId is null && cache.NewInspectLifetime() == new NewSkill701CacheLifetime(true, 0, 0, 0),
    "unsupported ID or level cannot allocate or claim a cache success");
var result = cache.NewGetOriginal(701, 2, out var maybeView);
if (maybeView is null) throw new Exception("Real 701 load returned no borrowed view.");
var view = maybeView;
Check(result == NewSkill701CacheResult.Loaded && view.IsAlive && Read(view, 8) == 701 && Read(view, 0x98 + 2 * 0x160) == 1 && Read(view, 0x9c + 2 * 0x160) == 0x721c8 && Read(view, 0xa4 + 2 * 0x160) == 128,
    "held KSkill completes real Lua then source normalization and loaded flag before admission");
var steps = cache.NewCopyLoadSteps();
Check(steps.Select(s => s.SourcePc).SequenceEqual(new ulong[] { 0x6a6c8e, 0x6a712e, 0x69e64b, 0x6a7144, 0x6aa828, 0x6aa82f, 0x6c064d }) && steps.Take(4).All(s => s.LoadedFlag == 0 && !s.CacheContainsSkill) && steps.Skip(4).Take(2).All(s => s.LoadedFlag == 1 && !s.CacheContainsSkill) && steps[6].LoadedFlag == 1 && steps[6].CacheContainsSkill,
    "actual observation order separates level return loaded write virtual return and cache store");
var queries = view.NewCopyLuaQueryObservations();
int record = 0x1dd8 + 2 * 0x5a0;
Check(queries.Length == 7 && queries.Count(q => q.OriginalNumericMinusOne) == 6 && Read(view, 0x1d84 + 8) == 1 && Read(view, record + 0x3c) == 10 && Read(view, record + 0x14 + 7 * 4) == 100 && Read(view, record + 0xc) == 100 && Read(view, record + 0x10) == 100,
    "cache owns actual script-loaded damage record and seven-query transcript");
Check(cache.NewGetOriginal(701, 2, out var same) == NewSkill701CacheResult.Reused && ReferenceEquals(view, same) && view.NewCopyLuaQueryObservations().Length == 7 && Read(view, 0xa4 + 2 * 0x160) == 128 && cache.NewInspectLifetime() == new NewSkill701CacheLifetime(true, 1, 1, 0),
    "cache hit returns the same borrowed identity without replaying Lua or doubling range");
using var second = NewOwnedSkill701Cache.NewCreateUnpublished701Only();
Check(second.NewInspectLifetime() == new NewSkill701CacheLifetime(true, 0, 0, 0) && cache.NewInspectLifetime().CacheEntries == 1,
    "independent cache remains empty and cannot borrow another owner's entry");
cache.Dispose(); cache.Dispose();
bool transcriptRejected = false, loadRejected = false;
try { view.NewCopyLuaQueryObservations(); } catch (ObjectDisposedException) { transcriptRejected = true; }
try { cache.NewGetOriginal(701, 2, out _); } catch (ObjectDisposedException) { loadRejected = true; }
Check(!view.IsAlive && !view.NewTryReadKnownInt32(8, out _) && transcriptRejected && loadRejected && cache.NewInspectLifetime() == new NewSkill701CacheLifetime(false, 1, 0, 1),
    "source-ordered disposal releases once clears cache and invalidates every borrowed observation");
Console.WriteLine($"TOTAL {checks}");
