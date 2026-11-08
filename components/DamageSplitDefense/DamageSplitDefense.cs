namespace Jianxia2.SourceComponents;
public interface IDamageSplitActor
{
    int Attribute(int id);
    int Query4b9eee();
    short LevelD6();
    int Kind15C();
}
public sealed record DamageSplitResult(int Part24C, int Part248, int Defense244, int Defense240, long Local270);
public static class DamageSplitDefense
{
    // Explicitly reached local274/314. Null means original OTHER branch 5c97fc,
    // not zero damage. Every arithmetic operation below uses native DWORD width.
    public static DamageSplitResult? RunReached5c8e24(int basis274, int selector314,
        IDamageSplitActor source, IDamageSplitActor target)
    {
        if (source.Attribute(0x13a) <= 0 || (selector314 != 0 && selector314 != 1)) return null;
        unchecked
        {
            int p = (source.Attribute(0x13a) * basis274) / 100;
            int a = selector314 == 0 ? basis274 - p : p;
            int b = selector314 == 0 ? p : basis274 - p;
            int level = 0, modA = 0, modB = 0;
            if (source.Query4b9eee() != 0 && target.Query4b9eee() != 0 &&
                source.LevelD6() > target.LevelD6() && source.LevelD6() > 79 && target.LevelD6() > 74)
                level = Math.Min(25, 3 * (source.LevelD6() - target.LevelD6()) + 7);
            if (source.Query4b9eee() != 0 && target.Query4b9eee() != 0)
            {
                modA = source.Attribute(0x1d6);
                modB = source.Attribute(0x1d7);
            }
            int da = target.Attribute(0x1b);
            da = (da * (100 - source.Attribute(0xd1) - level - modA)) / 100;
            int db = target.Attribute(0x1a);
            db = (db * (100 - source.Attribute(0xd1) - level - modB)) / 100;
            da += ((target.Attribute(0x9e) * a) * (100 - level - modA)) / 10000;
            db += ((target.Attribute(0x9d) * b) * (100 - level - modB)) / 10000;
            if (target.Kind15C() == 5 && source.Kind15C() == 5)
            {
                da = Math.Max(0, Math.Min(da, (a * 85) / 100));
                db = Math.Max(0, Math.Min(db, (b * 85) / 100));
            }
            else
            {
                db = Math.Min(Math.Max(0, db), b);
                da = Math.Min(Math.Max(0, da), a);
            }
            return new(a, b, da, db, (long)(a - da + b - db));
        }
    }
}
