namespace Jianxia2.SourceComponents;
public interface IBlueLinearEmissionCalls
{
    object? LookupNpc4bb42e(int index);
    int Virtual20(int selector,int level,object? npc);
    int ReadLevelField(int level,int baseOffset);
    int Direction5d787e(int direction,int scale);int Direction5d7854(int direction,int scale);
    int Emit6a4a92(int x,int y,int direction,int level,int npcIndex,int argument7,int argument8,int ordinal);
    int Emit6a5590(int x,int y,int direction,int level,int npcIndex);
}
public static class BlueLinearEmission
{
    // Full6a3ef4 control/arithmetic; leaf emission remains a required implementation.
    // No success result is invented from this routine's unspecified native return register.
    public static void Run6a3ef4(int x,int y,int direction,int level,int npcIndex,int argument7,int argument8,byte special,IBlueLinearEmissionCalls calls)
    {
        object? npc=calls.LookupNpc4bb42e(npcIndex);
        int count=calls.Virtual20(0x3f,level,npc);
        int spacing=special!=0?32:calls.ReadLevelField(level,0x1a0);
        int axis=calls.ReadLevelField(level,0x1a4);
        int transverse=direction;
        if(axis==0){transverse=unchecked(direction+16);if(transverse>63)transverse=unchecked(transverse-64);}
        int offset=unchecked(-(spacing)*(count/2));
        for(int i=0;i<count;i++)
        {
            int px=unchecked(x+(unchecked(calls.Direction5d787e(transverse,64)*offset)>>10));
            int py=unchecked(y+(unchecked(calls.Direction5d7854(transverse,64)*offset)>>10));
            if(px<0||py<0)continue; // ordinal advances, offset does not
            int emitted=special!=0?calls.Emit6a5590(px,py,direction,level,npcIndex):calls.Emit6a4a92(px,py,direction,level,npcIndex,argument7,argument8,i);
            if(emitted<=0)break;
            offset=unchecked(offset+spacing);
        }
    }
}
