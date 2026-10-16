using System.Buffers.Binary;
namespace Jianxia2.Shared;

/// <summary>Explicit NEW opt-in bridge for GS task notifications, not original mobile80 (mail).</summary>
public readonly record struct TaskValueNotification(uint Key, int RequestedValue);
public static class TaskValueNotificationCodec
{
    public const ushort Opcode = 2800;
    public static Packet Encode(uint key, int requestedValue)
    {
        if (key > ushort.MaxValue) throw new InvalidDataException("task_notification_key_out_of_range");
        byte[] payload = new byte[8];
        BinaryPrimitives.WriteUInt32LittleEndian(payload, key);
        BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(4), requestedValue);
        return new(Opcode, payload);
    }
    public static TaskValueNotification Decode(Packet packet)
    {
        if (packet.Opcode != Opcode || packet.Payload.Length != 8)
            throw new InvalidDataException("task_notification_invalid_packet");
        uint key = BinaryPrimitives.ReadUInt32LittleEndian(packet.Payload);
        if (key > ushort.MaxValue) throw new InvalidDataException("task_notification_key_out_of_range");
        return new(key, BinaryPrimitives.ReadInt32LittleEndian(packet.Payload.AsSpan(4)));
    }
}
