namespace Jianxia2.SourceComponents;
public interface IBlueAttackNpc
{
    int CurrentSkill56d63c(); int CurrentLevel56d652(); void Synchronize5c115e(int skill,int level);
    int Index4d48bc(); int Range56d66a(); int Flag4d4906(int selector); int Identity4b9eca();
    int Request5aca52(int action,int minusOne,int targetIdentity,int packed,int zero0,int zero1,int zero2,int zero3);
}
public interface IBlueAttackSkill
{
    int Virtual10(int selector); int Virtual18(int selector,int level);
}
public interface IBlueAttackCalls
{
    int Distance4ca0a4(int sourceIndex,int targetIndex);
    IBlueAttackSkill? Lookup6c0140(int skill,int level,int zero,int minusOne);
}
public static class BlueAttackRequest
{
    // Reached e0a0a2 only: selection and the flag4000 override must already have run.
    // Return 1 is the native method result, NOT evidence of cast or enqueue success.
    public static int RunReachedE0a0a2(IBlueAttackNpc source,IBlueAttackNpc target,int skill,int level,IBlueAttackCalls calls)
    {
        if(skill<=0)return 0;
        if(source.CurrentSkill56d63c()!=skill||source.CurrentLevel56d652()!=level)
            source.Synchronize5c115e(skill,level);
        int targetIndex=target.Index4d48bc(),sourceIndex=source.Index4d48bc();
        int distance=calls.Distance4ca0a4(sourceIndex,targetIndex);
        if(distance>=source.Range56d66a())return 0;
        var definition=calls.Lookup6c0140(skill,level,0,-1);
        if(definition is null)return 1;
        int type=definition.Virtual10(4);
        if(type==3||type==25||(type==0&&source.Flag4d4906(7)!=0))return 1;
        bool self=(definition.Virtual18(1,level)&2)!=0;
        int packed=unchecked((level<<16)+skill);
        int identity=(self?source:target).Identity4b9eca();
        _=source.Request5aca52(3,-1,identity,packed,0,0,0,0);
        return 1;
    }
}
