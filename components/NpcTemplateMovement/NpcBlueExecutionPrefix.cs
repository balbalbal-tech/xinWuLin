namespace Jianxia2.SourceComponents;
public interface IBlueExecutionNpc
{
    int ReadField(int offset); void Flag5a9398(int mask,int mode); int Template4d48ce();
    byte ReadD5(); void WriteD5(byte value); IDamageRawSource Attributes { get; }
}
public interface IBlueExecutionCalls
{
    IBlueExecutionNpc? Lookup4bb42e(int index); int Select9060e8(int signedLevel);
    int Count5d78e4(int world,int template); void Count5d79d0(int world,int template,int count);
    Func<ushort> BindSelectedMoveWord(int selected);
}
public enum BlueExecutionStop { NoSelectedRecord, BeforeRemainingAttributes90632a }
public static class NpcBlueExecutionPrefix
{
    // Independent entry, deliberately accepts neither cached admission NPC nor selected row.
    public static BlueExecutionStop Run9061b6(int index,IBlueExecutionCalls calls)
    {
        var npc=calls.Lookup4bb42e(index)??throw new NotSupportedException("NEW safe boundary: original9061b6 dereferences a missing NPC.");
        int selected=calls.Select9060e8(unchecked((short)npc.ReadField(0xd6)));
        if(selected==-1)return BlueExecutionStop.NoSelectedRecord;
        npc.Flag5a9398(0x200000,1);
        int template=npc.Template4d48ce(),world=npc.ReadField(0x74);
        int count=calls.Count5d78e4(world,template);
        calls.Count5d79d0(world,template,unchecked(count+1));
        var word=calls.BindSelectedMoveWord(selected);
        var attributes=npc.Attributes;
        NpcBlueMovement.ApplyReached9062be(npc.ReadD5,word,npc.WriteD5,attributes);
        return BlueExecutionStop.BeforeRemainingAttributes90632a;
    }
}
