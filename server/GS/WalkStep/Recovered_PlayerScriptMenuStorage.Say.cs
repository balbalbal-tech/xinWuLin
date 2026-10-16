using System.Buffers.Binary;
namespace Jianxia2.Server.GS.WalkStep;

internal sealed partial class Recovered_PlayerScriptMenuStorage
{
    // Finite string-title/table-options domain of E36398. All input is owned
    // source bytes. Oversized/embedded-NUL input refuses before source mutation;
    // this safe domain is NEW, not a claim to reproduce native unsafe truncation.
    internal (uint ScriptId,byte[] Title,byte[][] Labels) IssueSay(ReadOnlySpan<byte> title,IReadOnlyList<ReadOnlyMemory<byte>> options)
    {
        int count=options.Count;
        if(count<0||title.Length>2047||title.IndexOf((byte)0)>=0||count>50)
            throw new NotSupportedException("player_say_string_domain");
        uint scriptId=ReadCurrentScriptId();
        if(scriptId==0)throw new NotSupportedException("player_say_current_script_required");
        var labels=new byte[count][];var callbacks=new byte[count][];
        int bodyLength=title.Length;
        for(int i=0;i<count;i++)
        {
            ReadOnlySpan<byte> option=options[i].Span;
            if(option.Length>255||option.IndexOf((byte)0)>=0)
                throw new NotSupportedException("player_say_option_domain");
            int slash=option.LastIndexOf((byte)'/');
            var label=slash<0?option:option[..slash];
            var callback=slash<0?"main"u8:option[(slash+1)..];
            if(callback.Length>191||callback.Length>0&&callback[0]=='#')
                throw new NotSupportedException("player_say_named_callback_domain");
            // E36778 first checks the full option including callback suffix.
            if(checked(bodyLength+option.Length)>2046||checked(bodyLength+label.Length)>2046)
                throw new NotSupportedException("player_say_body_domain");
            bodyLength=checked(bodyLength+label.Length+1);
            labels[i]=label.ToArray();callbacks[i]=callback.ToArray();
        }
        // E3664C then sequential strncpy192 callbacks. Unused current slots stay.
        BinaryPrimitives.WriteInt32LittleEndian(records.AsSpan(4,4),count);
        for(int i=0;i<callbacks.Length;i++)
        {var slot=records.AsSpan(8+i*192,192);slot.Clear();callbacks[i].CopyTo(slot);}
        // E369F3: zero-choice Say does not snapshot or invalidate saved records.
        if(count!=0)SaveCurrentAtA6ff74();
        return(scriptId,title.ToArray(),labels);
    }
    private void SaveCurrentAtA6ff74()
    {
        uint id=ReadCurrentScriptId();int slot=0;
        for(;slot<3;slot++)if(BinaryPrimitives.ReadUInt32LittleEndian(records.AsSpan(SavedOffset+slot*RecordBytes,4))==id)break;
        if(slot==3)
        {
            int cursor=BinaryPrimitives.ReadInt32LittleEndian(records.AsSpan(0x9620,4));
            if(cursor<0||cursor>=3)throw new InvalidOperationException("player_say_cursor_invalid");
            slot=cursor+1;if(slot==3)slot=0;
            BinaryPrimitives.WriteInt32LittleEndian(records.AsSpan(0x9620,4),slot);
        }
        records.AsSpan(0,RecordBytes).CopyTo(records.AsSpan(SavedOffset+slot*RecordBytes,RecordBytes));
    }
    internal byte[] ConsumeNamedChoice(uint scriptId,int index)
    {
        if(scriptId==0||index<0)throw new InvalidOperationException("player_say_choice_not_issued");
        for(int slot=0;slot<3;slot++)
        {
            var record=records.AsSpan(SavedOffset+slot*RecordBytes,RecordBytes);
            if(BinaryPrimitives.ReadUInt32LittleEndian(record)!=scriptId)continue;
            int count=BinaryPrimitives.ReadInt32LittleEndian(record[4..]);
            if(count<0||count>50||index>=count)throw new InvalidOperationException("player_say_choice_not_issued");
            var raw=record.Slice(8+index*192,192);int end=raw.IndexOf((byte)0);
            if(end<=0)throw new InvalidOperationException("player_say_callback_empty");
            if(raw[0]=='#')throw new NotSupportedException("player_say_hash_callback_unsupported");
            byte[] callback=raw[..end].ToArray();
            // A70448 occurs before the ordinary named4B170C callback. Preserve
            // this consumed prefix even if that later execution fails.
            BinaryPrimitives.WriteUInt32LittleEndian(record,0);
            return callback;
        }
        throw new InvalidOperationException("player_say_choice_not_issued");
    }
}
