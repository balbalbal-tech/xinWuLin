namespace Jianxia2.SourceComponents;
public interface IIllusionLinkedNpc
{
    int Identity4b9eca(); int Attribute(int id);
}
public interface IDamageIllusionRefreshCalls
{
    int ReadNpcField(int offset);
    int ReadGlobal(int offset);
    IIllusionLinkedNpc? Lookup4bb42e(int index);
    object? Resolve5ffb94();
    int Index4b9edc(object player);
    void EventB101da(int type,int argument,int zero);
}
public static class DamageIllusionRefresh
{
    public static void Run60a824(IDamageRawSource owner,IDamageIllusionRefreshCalls calls)
    {
        int p=owner.ReadAttribute(0x84);
        if((owner.ReadAttribute(0xc1)&2)!=0)p=unchecked(p+owner.ReadAttribute(0x16b));
        int q=owner.ReadAttribute(0x17a),cap=owner.ReadAttribute(0x178),r=owner.ReadAttribute(0x85);
        if((owner.ReadAttribute(0xa8)&1)!=0)r=unchecked(r+owner.ReadAttribute(0x87));
        r=unchecked(r-owner.ReadAttribute(0x86));if(r<0)r=0;
        int a,b;
        int Scale(int basis,bool includeQ)=>unchecked(basis*unchecked(100+p+(includeQ?q:0)-r))/100;
        int Limit(int v){if(q>0&&v>cap)v=cap;return v<=0?1:v;}
        if(calls.ReadNpcField(0x15c)==5)
        {
            a=Limit(Scale(calls.ReadGlobal(0x639f4),true));
            b=Scale(calls.ReadGlobal(0x639f0),false);if(b<=0)b=1;
        }
        else if(calls.ReadNpcField(0x15c)==7&&calls.ReadNpcField(0xe8)>0&&calls.ReadNpcField(0x1348)>0)
        {
            a=0;b=0;
            var linked=calls.Lookup4bb42e(calls.ReadNpcField(0xe8));
            if(linked is not null&&linked.Identity4b9eca()==calls.ReadNpcField(0xec))
            {
                int baseValue=linked.Attribute(0x9a);
                int scale=calls.ReadGlobal(0x639f4);
                b=unchecked(baseValue+unchecked(scale*linked.Attribute(0x18e))/100);
                if(b<=0)b=1;
            }
        }
        else{a=0;b=Limit(Scale(unchecked((sbyte)calls.ReadNpcField(0xd5)),true));}
        owner.Write60abe0(0x9a,a,0);
        owner.Write60abe0(0x99,b,0);
        object? player=calls.Resolve5ffb94();
        if(player is not null)calls.EventB101da(1,calls.Index4b9edc(player),0);
    }
}
