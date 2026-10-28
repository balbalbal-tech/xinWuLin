namespace GsAiStaticRecovery.Relations;

// Storage/identity projections, not guessed C++ structs or production adapters.
public interface IRelationActorImage
{
    int ReadI32(int offset);
    IRelationContextImage? ReadContextD8();
}
// Reference identity must equal original native pointer identity, not value equality.
public interface IRelationContextImage { }
public interface IRelationManagerImage { long ReadI64(int offset); }
public interface IRelationEntryImage
{
    long ReadI64(int offset);
    int ReadI32(int offset);
}
public interface IRelationTableImage { int ReadI32(long elementIndex); }

// Required boundaries with NO defaults. Known tiny getter/iterator bodies still
// require compatible storage. Their contracts are not arbitrary side effects.
public interface IOrdinaryRelationNative
{
    IRelationActorImage? PoolLookup4BB42E(int index);
    IRelationManagerImage ReadManager4C8EB3(); // GlobalVariable+1A2FB0 address
    IRelationTableImage ReadDefaultTable4C8EE8(); // relocated g_cNpcToOthersRelation
    int ContextIndex4B9EDC(IRelationContextImage context); // DWORD context+C
    object? Find9704E8(IRelationManagerImage manager,ref int key); // receiver manager+8
    object? End97050E(IRelationManagerImage manager); // receiver manager+8
    byte IteratorEquals970528(ref object? first,ref object? second); // AL equality; known nonmutating leaf
    IRelationEntryImage Dereference97054A(ref object? iterator); // node+20; known nonmutating leaf
    void Erase970560(IRelationManagerImage manager,object? iterator); // value iterator, ignored return
    int Fallback95D242(IRelationContextImage first); // DWORD first+78, not default success
}
