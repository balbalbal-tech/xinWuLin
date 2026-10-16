using System.Buffers.Binary;
namespace Jianxia2.Server.GS.PlayerTaskSetter;

/// <summary>Mandatory typed destination for the already-reached original native send.
/// Implementations validate the captured sender and recipient against their live owners.</summary>
public interface IExternal_PlayerTaskNotificationSink
{
    void SendRequestedTaskValue(ulong capturedSender,int recipient,int key,int requested);
}

/// <summary>NEW strict boundary decoder; never invokes callbacks, reads post-callback
/// storage, suppresses equal values, retries, or chooses a mobile opcode.</summary>
public sealed class New_PlayerTaskNotificationSender : IExternal_PlayerTaskNativeSender
{
    private readonly IExternal_PlayerTaskNotificationSink sink;
    public New_PlayerTaskNotificationSender(IExternal_PlayerTaskNotificationSink sink)
        =>this.sink=sink??throw new ArgumentNullException(nameof(sink));
    public void Invoke(ulong capturedSender,int recipient,ReadOnlySpan<byte> nativePacket)
    {
        if(nativePacket.Length!=9||nativePacket[0]!=0x50)
            throw new InvalidDataException("task_notification_native_packet");
        int key=BinaryPrimitives.ReadInt32LittleEndian(nativePacket[1..5]);
        if(key<0||key>65535)throw new InvalidDataException("task_notification_native_key");
        sink.SendRequestedTaskValue(capturedSender,recipient,key,
            BinaryPrimitives.ReadInt32LittleEndian(nativePacket[5..9]));
    }
}
