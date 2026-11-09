namespace Jianxia2.SourceComponents;
public static class BlueCastStyleGate
{
    // Reached6a143c ONLY: prior association/type-specific paths must have returned.
    // true means continue6a1694, not complete admission; no frozen entry calls this helper.
    public static bool ContinuesReached6a143c(Func<int,int> original,Func<int,int>? alternate,
        Func<int,int> attribute,Func<int,byte> predicate5d764a)
    {
        var definition=alternate??original;
        int type=definition(0x18);
        int styleMask=attribute(0xad);
        int style=definition(0x20);
        if(((styleMask>>(style&31))&1)!=0&&type!=7&&type!=6)return false;
        if((attribute(0xac)&1)!=0&&definition(0x48)==0&&type!=7&&type!=6)return false;
        if((attribute(0xac)&4)!=0&&definition(0x48)!=0&&type!=7&&type!=6)return false;
        if((attribute(0xac)&2)!=0&&type==7)return false;
        if(attribute(0xae)>0)
        {
            int observed=attribute(0xae);
            if(predicate5d764a(observed)!=0&&(definition(0x34)&0x400)!=0&&
                type!=7&&type!=6&&type!=0&&type!=3&&type!=25)return false;
        }
        return true;
    }
}
