using GsAiStaticRecovery.Relations;

// TEST ONLY: no unknown native result/storage observation is supplied by default.
sealed class ScriptedRelation:IOrdinaryRelationNative
{
    readonly Queue<(string Key,object? Value,Action? Effect)> steps=new();
    public readonly List<string> Trace=new();
    public readonly Dictionary<object,Entry> Entries=new();
    public void E(string key,object? value=null,Action? effect=null)=>steps.Enqueue((key,value,effect));
    public object? Take(string key)
    {
        Trace.Add(key);if(steps.Count==0)throw new InvalidOperationException("UNSCRIPTED: "+key);
        var item=steps.Dequeue();if(item.Key!=key)throw new InvalidOperationException($"ORDER expected {item.Key}, got {key}");
        item.Effect?.Invoke();return item.Value;
    }
    public T Get<T>(string key)=>(T)(Take(key)??throw new InvalidOperationException("Missing fixture result "+key));
    public void Done(){if(steps.Count!=0)throw new InvalidOperationException("Unconsumed: "+steps.Peek().Key);}
    public IRelationActorImage? PoolLookup4BB42E(int index)=>(IRelationActorImage?)Take("Pool:"+index);
    public IRelationManagerImage ReadManager4C8EB3()=>Get<Manager>("ManagerRoot");
    public IRelationTableImage ReadDefaultTable4C8EE8()=>Get<Table>("TableRoot");
    public int ContextIndex4B9EDC(IRelationContextImage c)
    {
        int value=Get<int>("ContextIndex:"+c);
        if(value!=((Context)c).Index)throw new Exception("Fixture contradicts known context+C getter");return value;
    }
    public object? Find9704E8(IRelationManagerImage m,ref int key)=>Take($"Find:{m}:{key}");
    public object? End97050E(IRelationManagerImage m)=>Take("End:"+m);
    public byte IteratorEquals970528(ref object? first,ref object? second)
    {
        byte value=Get<byte>($"Equals:{first}:{second}");
        if(value!=(ReferenceEquals(first,second)?1:0))throw new Exception("Fixture contradicts known pointer-equality AL leaf");
        return value; // deliberately no mutation of either iterator slot
    }
    public IRelationEntryImage Dereference97054A(ref object? iterator)
    {
        var value=Get<Entry>("Deref:"+iterator);
        if(iterator==null||!ReferenceEquals(Entries[iterator],value))throw new Exception("Fixture contradicts node+20 identity");
        return value; // deliberately no mutation of iterator
    }
    public void Erase970560(IRelationManagerImage m,object? iterator)=>Take($"Erase:{m}:{iterator}");
    public int Fallback95D242(IRelationContextImage c)
    {
        int value=Get<int>("Fallback:"+c);
        if(value!=((Context)c).Fallback)throw new Exception("Fixture contradicts known context+78 getter");return value;
    }
}
sealed class Actor(string name,ScriptedRelation n):IRelationActorImage
{
    public override string ToString()=>name;
    public int ReadI32(int offset)=>n.Get<int>($"Actor32:{name}:{offset:x}");
    public IRelationContextImage? ReadContextD8()=>(IRelationContextImage?)n.Take("ContextPtr:"+name);
}
sealed class Context(string name,int index,int fallback):IRelationContextImage
{
    public int Index=index,Fallback=fallback;
    public override string ToString()=>name;
}
sealed class Manager(string name,ScriptedRelation n):IRelationManagerImage
{
    public override string ToString()=>name;
    public long ReadI64(int offset)=>n.Get<long>($"Manager64:{name}:{offset:x}");
}
sealed class Entry(string name,ScriptedRelation n):IRelationEntryImage
{
    public override string ToString()=>name;
    public long ReadI64(int offset)=>n.Get<long>($"Entry64:{name}:{offset:x}");
    public int ReadI32(int offset)=>n.Get<int>($"Entry32:{name}:{offset:x}");
}
sealed class Table(string name,ScriptedRelation n):IRelationTableImage
{
    public override string ToString()=>name;
    public int ReadI32(long index)=>n.Get<int>($"Table32:{name}:{index}");
}
sealed class Token(string name){public override string ToString()=>name;}
