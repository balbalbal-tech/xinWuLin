namespace Jianxia2.SourceComponents;
public interface IMissileInitializationInputs
{
    byte ReadSkillByte(int offset);
    int ReadTemplateDword(int offset);
    int Virtual20(int selector,int level,object? capturedCaster);
}
public sealed partial class MissileCreationSlice
{
    // Reached6a4bb7 after actual allocation and slot resolution. Stops before6a4d55.
    public void InitializeReached6a4bb7(int index,int level,object? capturedCaster,IMissileInitializationInputs inputs)
    {
        RequireLive();if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)
            throw new InvalidOperationException("Active held missile required.");
        faulted=true; // NEW safety: interrupted mutation cannot be replayed through this owner.
        for(int i=0;i<6;i++)
        {
            int value=inputs.ReadSkillByte(0x1d78+i)!=0
                ?inputs.Virtual20(0x4c+i,level,capturedCaster):inputs.ReadTemplateDword(0x24+4*i);
            if(i<3)Write(bodies[index],8+4*i,value);
            else bodies[index][0x14+i-3]=unchecked((byte)value);
        }
        faulted=false;
    }
}
