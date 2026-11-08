namespace Jianxia2.SourceComponents;
public interface INpcAttackCacheBinding
{
    int ReadTemplateDword(int offset);
    void WriteAttribute(int id,int value,int mode);
    int ReadAttribute(int id);
    void WriteNpcDword(int offset,int value);
}
public static class NpcAttackCacheBinding
{
    // Reached 5ad8b8..5ad9d2 only. Does not invoke native construction or infer admission.
    public static void BindReached5ad8b8(INpcAttackCacheBinding calls)
    {
        calls.WriteAttribute(0x1e,unchecked((ushort)calls.ReadTemplateDword(0x68)),0);
        calls.WriteAttribute(0x1f,calls.ReadTemplateDword(0x68)>>16,0);
        calls.WriteNpcDword(0x1814,calls.ReadAttribute(0x1f));
        calls.WriteNpcDword(0x1810,calls.ReadAttribute(0x1e));
        calls.WriteAttribute(0x20,unchecked((ushort)calls.ReadTemplateDword(0x6c)),0);
        calls.WriteAttribute(0x21,calls.ReadTemplateDword(0x6c)>>16,0);
        calls.WriteNpcDword(0x180c,calls.ReadAttribute(0x21));
        calls.WriteNpcDword(0x1824,calls.ReadAttribute(0x20));
    }
}
