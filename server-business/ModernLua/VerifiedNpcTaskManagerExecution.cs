using System.Security.Cryptography;

namespace Jianxia2.BusinessScripts;

// Append only missing method definitions to each already-created module VM.
// The common init reader already loads both event callbacks and check_and_clear.
// Do not re-create IsolateTaskManager, tHandleTaskList, or their initialized lists.
internal static class VerifiedNpcTaskManagerExecution
{
    internal static byte[] Read(string directory)
    {
        byte[] task=ReadPinned(directory,"isolate_task_mgr.lua",
            "40f52377f506a642730bdc8ca74f7263274872c60559c8fbc3574f1191aa604e");
        byte[] isolate=ReadPinned(directory,"isolate_base.lua",
            "a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        return [..Lines(task,135,147),..Lines(task,254,259),..Lines(task,267,279),..Lines(isolate,71,73)];
    }

    private static byte[] ReadPinned(string directory,string name,string expected)
    {
        byte[] source=BoundedFile.Read(Path.Combine(directory,name),65536);
        if(!Convert.ToHexString(SHA256.HashData(source)).Equals(expected,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("npc_task_manager_execution_source_identity");
        return source;
    }

    private static byte[] Lines(byte[] source,int first,int last)
    {
        int line=1,start=-1;
        for(int i=0;i<source.Length;i++)
        {
            if(line==first&&start<0)start=i;
            if(source[i]!=10)continue;
            if(line==last&&start>=0)return source.AsSpan(start,i+1-start).ToArray();
            line++;
        }
        throw new InvalidDataException("npc_task_manager_execution_source_lines");
    }
}
