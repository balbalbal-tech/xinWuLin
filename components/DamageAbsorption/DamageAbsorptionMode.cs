namespace Jianxia2.SourceComponents;
public sealed partial class DamageAbsorption
{
    // Explicitly reached5c93c5. These are locals, not assumed raw attributes.
    public void WriteReachedComparedMode(int local24C,int local244,int local248,int local240)
    {
        int first=unchecked(local24C-local244);
        int second=unchecked(local248-local240);
        Target1250=(byte)(first<second?1:0);
    }

    // Explicitly reached5c9c09. The original draws only for values other than0/1.
    public void WriteReachedSelectedMode(int local314,Func<int,int> probability4d4a00)
    {
        if(local314==0){Target1250=0;return;}
        if(local314==1){Target1250=1;return;}
        if(probability4d4a00(50)!=0)Target1250=1;
        // Zero return preserves the old byte, including values outside0/1.
    }
}
