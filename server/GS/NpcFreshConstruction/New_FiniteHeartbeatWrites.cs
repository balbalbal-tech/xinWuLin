namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    // NEW observation import, NOT the native initializer or a general memory writer.
    internal void NewImportFiniteHeartbeatObservation(object owner,int template14D0,Recovered_NpcFreshConstruction attributeOwner)
    {
        NewAssertAuthority(owner);
        if(!ReferenceEquals(this,attributeOwner))throw new InvalidOperationException("Same held owner required.");
        NewFiniteScalar(owner,0x14d0,4,unchecked((uint)template14D0));
        currentReferences[0xc50]=this;
        for(int i=0;i<8;i++)WriteCurrent(0xc50+i,new(0xc50+i,true,null,"npc",0));
    }
    internal bool NewAttributeOwnerIsSelf(object owner)
    { NewAssertAuthority(owner);return currentReferences.TryGetValue(0xc50,out var value)&&ReferenceEquals(value,this); }
    internal bool NewTryReadPointerAddress(object owner,int offset,ulong rootAddress,out ulong address)
    {
        NewAssertAuthority(owner); address=0;
        var first=ReadCurrent(offset);
        if(first.IsKnown && first.ReferenceTag=="npc" && first.ReferenceOffset is { } relative)
        {
            for(int i=0;i<8;i++) {var b=ReadCurrent(offset+i);if(!b.IsKnown || b.ReferenceTag!="npc" || b.ReferenceOffset!=relative)return false;}
            if(relative>ulong.MaxValue-rootAddress)return false;
            address=rootAddress+relative;return true;
        }
        return NewTryReadScalar(owner,offset,8,out address);
    }
    internal void NewWriteMaintenanceCounter18D4(object owner,int value)=>NewFiniteScalar(owner,0x18d4,4,unchecked((uint)value));
    internal void NewWriteMaintenanceWord18B4(object owner,ushort value)=>NewFiniteScalar(owner,0x18b4,2,value);
    private void NewFiniteScalar(object owner,int offset,int width,ulong bits)
    {
        NewAssertAuthority(owner);
        for(int i=0;i<width;i++)WriteCurrent(offset+i,new(offset+i,true,unchecked((byte)(bits>>(8*i))),null,null));
    }
}
