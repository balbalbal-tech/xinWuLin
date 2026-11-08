namespace Jianxia2.SourceComponents;
public interface IBlueHitObject
{
    int Virtual10(); int Virtual08(); int ReadIndex178();
    int Index4d48bc(); int StateEquals4d4906(int state);
}
public interface IBlueHitRepresentative { IBlueHitObject? Resolve4e3452(); }
public delegate void BlueHitMethod(IBlueHitAi receiver,int eventId,IBlueHitObject source,IBlueHitObject context,ref int output4,ref int output8);
public interface IBlueHitAi { BlueHitMethod ReadVirtual08(); }
public interface IBlueHitHolder
{
    IBlueHitAi? ReadCurrentA8(); IBlueHitObject ReadContextB8();
    void Write2C(int value); ref int Output4 { get; } ref int Output8 { get; }
}
public interface IBlueHitCalls
{
    IBlueHitObject? Lookup4bb42e(int index);
    int Relation4c8f0a(int contextIndex,int representativeIndex,int zero);
    IBlueHitRepresentative? Representative5ce6fc(IBlueHitObject candidate);
}
public static class BlueHitNotification
{
    // Complete normal 58ba7e control flow; candidate notification is not applied HP damage.
    public static void Run58ba7e(IBlueHitHolder holder,IBlueHitObject? source,IBlueHitCalls calls)
    {
        if(source is null)return;
        IBlueHitObject? representative=null;
        if(source.Virtual10()!=0)representative=source;
        else if(source.Virtual08()!=0)representative=calls.Lookup4bb42e(source.ReadIndex178());
        if(representative is null||holder.ReadCurrentA8() is null||
           holder.ReadContextB8().StateEquals4d4906(5)!=0||holder.ReadContextB8().StateEquals4d4906(6)!=0)return;
        int candidateIndex=representative.Index4d48bc();
        int contextIndex=holder.ReadContextB8().Index4d48bc();
        int relation=calls.Relation4c8f0a(contextIndex,candidateIndex,0);
        if((relation&0x62001)!=0)
        {
            var proxy=calls.Representative5ce6fc(representative);if(proxy is null)return;
            representative=proxy.Resolve4e3452();if(representative is null)return;
            candidateIndex=representative.Index4d48bc();
            contextIndex=holder.ReadContextB8().Index4d48bc();
            relation=calls.Relation4c8f0a(contextIndex,candidateIndex,0);
        }
        if(relation!=8)return;
        holder.Write2C(0);
        var method=holder.ReadCurrentA8()!.ReadVirtual08();
        ref int output8=ref holder.Output8;
        ref int output4=ref holder.Output4;
        var context=holder.ReadContextB8();
        var receiver=holder.ReadCurrentA8();
        method(receiver!,0,source,context,ref output4,ref output8);
    }
}
